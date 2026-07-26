using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Operador")]
public class ClientesController : Controller
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Clientes
            .AsNoTracking()
            .Where(c => c.Activo && (string.IsNullOrEmpty(buscar) ||
                c.Nombre.Contains(buscar) || c.Apellido.Contains(buscar) || c.Email.Contains(buscar)))
            .OrderBy(c => c.Apellido).ThenBy(c => c.Nombre);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Cliente>
        {
            Items = items,
            PaginaActual = pagina,
            TamanoPagina = tamanoPagina,
            TotalRegistros = total,
            TotalPaginas = (int)Math.Ceiling((double)total / tamanoPagina),
            Buscar = buscar
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

        if (cliente == null) return NotFound();
        return View(cliente);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Apellido,Telefono,Email")] Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            cliente.FechaCreacion = DateTime.UtcNow;
            cliente.FechaActualizacion = DateTime.UtcNow;
            cliente.Activo = true;
            _context.Add(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null || !cliente.Activo) return NotFound();
        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Telefono,Email")] Cliente cliente)
    {
        if (id != cliente.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (original == null) return NotFound();

            cliente.FechaCreacion = original.FechaCreacion;
            cliente.FechaActualizacion = DateTime.UtcNow;
            cliente.Activo = true;
            _context.Update(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

        if (cliente == null) return NotFound();
        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente != null)
        {
            cliente.Activo = false;
            cliente.FechaEliminacion = DateTime.UtcNow;
            cliente.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

