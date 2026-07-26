using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor")]
public class ProveedoresController : Controller
{
    private readonly AppDbContext _context;

    public ProveedoresController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Proveedores
            .AsNoTracking()
            .Where(p => p.Activo && (string.IsNullOrEmpty(buscar) || p.Nombre.Contains(buscar) || p.RUC.Contains(buscar)))
            .OrderBy(p => p.Nombre);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Proveedor>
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

        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

        if (proveedor == null) return NotFound();
        return View(proveedor);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,RUC,Email,Telefono,Direccion")] Proveedor proveedor)
    {
        if (ModelState.IsValid)
        {
            proveedor.FechaCreacion = DateTime.UtcNow;
            proveedor.FechaActualizacion = DateTime.UtcNow;
            proveedor.Activo = true;
            _context.Add(proveedor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(proveedor);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor == null || !proveedor.Activo) return NotFound();
        return View(proveedor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,RUC,Email,Telefono,Direccion")] Proveedor proveedor)
    {
        if (id != proveedor.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Proveedores.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (original == null) return NotFound();

            proveedor.FechaCreacion = original.FechaCreacion;
            proveedor.FechaActualizacion = DateTime.UtcNow;
            proveedor.Activo = true;
            _context.Update(proveedor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(proveedor);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

        if (proveedor == null) return NotFound();
        return View(proveedor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor != null)
        {
            proveedor.Activo = false;
            proveedor.FechaEliminacion = DateTime.UtcNow;
            proveedor.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
