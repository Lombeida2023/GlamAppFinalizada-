using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor")]
public class ServiciosController : Controller
{
    private readonly AppDbContext _context;

    public ServiciosController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Servicios
            .AsNoTracking()
            .Include(s => s.Categoria)
            .Where(s => s.Activo && (string.IsNullOrEmpty(buscar) || s.Nombre.Contains(buscar)))
            .OrderBy(s => s.Nombre);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Servicio>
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

        var servicio = await _context.Servicios
            .AsNoTracking()
            .Include(s => s.Categoria)
            .FirstOrDefaultAsync(s => s.Id == id && s.Activo);

        if (servicio == null) return NotFound();
        return View(servicio);
    }

    public IActionResult Create()
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Precio,DuracionMinutos,CategoriaId")] Servicio servicio)
    {
        if (ModelState.IsValid)
        {
            servicio.FechaCreacion = DateTime.UtcNow;
            servicio.FechaActualizacion = DateTime.UtcNow;
            servicio.Activo = true;
            _context.Add(servicio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre", servicio.CategoriaId);
        return View(servicio);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var servicio = await _context.Servicios.FindAsync(id);
        if (servicio == null || !servicio.Activo) return NotFound();

        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre", servicio.CategoriaId);
        return View(servicio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Precio,DuracionMinutos,CategoriaId")] Servicio servicio)
    {
        if (id != servicio.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var original = await _context.Servicios.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (original == null) return NotFound();

            servicio.FechaCreacion = original.FechaCreacion;
            servicio.FechaActualizacion = DateTime.UtcNow;
            servicio.Activo = true;
            _context.Update(servicio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CategoriaId"] = new SelectList(_context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre), "Id", "Nombre", servicio.CategoriaId);
        return View(servicio);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var servicio = await _context.Servicios
            .AsNoTracking()
            .Include(s => s.Categoria)
            .FirstOrDefaultAsync(s => s.Id == id && s.Activo);

        if (servicio == null) return NotFound();
        return View(servicio);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var servicio = await _context.Servicios.FindAsync(id);
        if (servicio != null)
        {
            servicio.Activo = false;
            servicio.FechaEliminacion = DateTime.UtcNow;
            servicio.FechaActualizacion = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

