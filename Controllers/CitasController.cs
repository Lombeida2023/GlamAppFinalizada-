using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Operador")]
public class CitasController : Controller
{
    private readonly AppDbContext _context;

    public CitasController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "", string estado = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Citas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Empleado)
            .Where(c => c.Activo
                && (string.IsNullOrEmpty(estado) || c.Estado == estado)
                && (string.IsNullOrEmpty(buscar) ||
                    c.Cliente!.Nombre.Contains(buscar) ||
                    c.Cliente!.Apellido.Contains(buscar) ||
                    c.Empleado!.Nombre.Contains(buscar)))
            .OrderByDescending(c => c.FechaCita);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Cita>
        {
            Items = items,
            PaginaActual = pagina,
            TamanoPagina = tamanoPagina,
            TotalRegistros = total,
            TotalPaginas = (int)Math.Ceiling((double)total / tamanoPagina),
            Buscar = buscar
        };

        ViewBag.Estado = estado;
        ViewBag.Estados = new SelectList(new[] { "Pendiente", "Confirmada", "Completada", "Cancelada" });
        return View(vm);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Empleado)
            .Include(c => c.DetalleCitas)
                .ThenInclude(d => d.Servicio)
            .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

        if (cita == null) return NotFound();
        return View(cita);
    }

    public IActionResult Create()
    {
        ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.Activo).OrderBy(c => c.Apellido).Take(500), "Id", "Apellido");
        ViewData["EmpleadoId"] = new SelectList(_context.Empleados.Where(e => e.Activo).OrderBy(e => e.Apellido), "Id", "Apellido");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ClienteId,EmpleadoId,FechaCita,Estado,Total,Observaciones")] Cita cita)
    {
        if (ModelState.IsValid)
        {
            cita.FechaCreacion = DateTime.UtcNow;
            cita.FechaActualizacion = DateTime.UtcNow;
            cita.Activo = true;
            _context.Add(cita);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.Activo).OrderBy(c => c.Apellido).Take(500), "Id", "Apellido", cita.ClienteId);
        ViewData["EmpleadoId"] = new SelectList(_context.Empleados.Where(e => e.Activo).OrderBy(e => e.Apellido), "Id", "Apellido", cita.EmpleadoId);
        return View(cita);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.Citas.FindAsync(id);
        if (cita == null || !cita.Activo) return NotFound();

        ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.Activo).OrderBy(c => c.Apellido).Take(500), "Id", "Apellido", cita.ClienteId);
        ViewData["EmpleadoId"] = new SelectList(_context.Empleados.Where(e => e.Activo).OrderBy(e => e.Apellido), "Id", "Apellido", cita.EmpleadoId);
        return View(cita);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ClienteId,EmpleadoId,FechaCita,Estado,Total,Observaciones")] Cita cita)
    {
        if (id != cita.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Citas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (original == null) return NotFound();

            cita.FechaCreacion = original.FechaCreacion;
            cita.FechaActualizacion = DateTime.UtcNow;
            cita.Activo = true;
            _context.Update(cita);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["ClienteId"] = new SelectList(_context.Clientes.Where(c => c.Activo).OrderBy(c => c.Apellido).Take(500), "Id", "Apellido", cita.ClienteId);
        ViewData["EmpleadoId"] = new SelectList(_context.Empleados.Where(e => e.Activo).OrderBy(e => e.Apellido), "Id", "Apellido", cita.EmpleadoId);
        return View(cita);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Empleado)
            .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

        if (cita == null) return NotFound();
        return View(cita);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.Citas.FindAsync(id);
        if (cita != null)
        {
            cita.Activo = false;
            cita.FechaEliminacion = DateTime.UtcNow;
            cita.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

