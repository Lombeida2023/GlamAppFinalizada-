using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor")]
public class EmpleadosController : Controller
{
    private readonly AppDbContext _context;

    public EmpleadosController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Empleados
            .AsNoTracking()
            .Where(e => e.Activo && (string.IsNullOrEmpty(buscar) ||
                e.Nombre.Contains(buscar) || e.Apellido.Contains(buscar) || e.Especialidad.Contains(buscar)))
            .OrderBy(e => e.Apellido).ThenBy(e => e.Nombre);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Empleado>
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

        var empleado = await _context.Empleados
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.Activo);

        if (empleado == null) return NotFound();
        return View(empleado);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Apellido,Especialidad,Telefono,Email")] Empleado empleado)
    {
        if (ModelState.IsValid)
        {
            empleado.FechaCreacion = DateTime.UtcNow;
            empleado.FechaActualizacion = DateTime.UtcNow;
            empleado.Activo = true;
            _context.Add(empleado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(empleado);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null || !empleado.Activo) return NotFound();
        return View(empleado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Especialidad,Telefono,Email")] Empleado empleado)
    {
        if (id != empleado.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Empleados.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (original == null) return NotFound();

            empleado.FechaCreacion = original.FechaCreacion;
            empleado.FechaActualizacion = DateTime.UtcNow;
            empleado.Activo = true;
            _context.Update(empleado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(empleado);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var empleado = await _context.Empleados
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.Activo);

        if (empleado == null) return NotFound();
        return View(empleado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado != null)
        {
            empleado.Activo = false;
            empleado.FechaEliminacion = DateTime.UtcNow;
            empleado.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

