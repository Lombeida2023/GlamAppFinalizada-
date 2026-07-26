using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor")]
public class SucursalesController : Controller
{
    private readonly AppDbContext _context;

    public SucursalesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Sucursales
            .AsNoTracking()
            .Where(s => s.Activo && (string.IsNullOrEmpty(buscar) ||
                s.Nombre.Contains(buscar) || s.Ciudad.Contains(buscar)))
            .OrderBy(s => s.Nombre);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Sucursal>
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

        var sucursal = await _context.Sucursales
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.Activo);

        if (sucursal == null) return NotFound();
        return View(sucursal);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Direccion,Telefono,Ciudad")] Sucursal sucursal)
    {
        if (ModelState.IsValid)
        {
            sucursal.FechaCreacion = DateTime.UtcNow;
            sucursal.FechaActualizacion = DateTime.UtcNow;
            sucursal.Activo = true;
            _context.Add(sucursal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(sucursal);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var sucursal = await _context.Sucursales.FindAsync(id);
        if (sucursal == null || !sucursal.Activo) return NotFound();
        return View(sucursal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Direccion,Telefono,Ciudad")] Sucursal sucursal)
    {
        if (id != sucursal.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Sucursales.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (original == null) return NotFound();

            sucursal.FechaCreacion = original.FechaCreacion;
            sucursal.FechaActualizacion = DateTime.UtcNow;
            sucursal.Activo = true;
            _context.Update(sucursal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(sucursal);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var sucursal = await _context.Sucursales
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.Activo);

        if (sucursal == null) return NotFound();
        return View(sucursal);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sucursal = await _context.Sucursales.FindAsync(id);
        if (sucursal != null)
        {
            sucursal.Activo = false;
            sucursal.FechaEliminacion = DateTime.UtcNow;
            sucursal.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

