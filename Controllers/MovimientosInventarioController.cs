using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Auditor")]
public class MovimientosInventarioController : Controller
{
    private readonly AppDbContext _context;

    public MovimientosInventarioController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Producto)
            .Include(m => m.Sucursal)
            .Where(m => string.IsNullOrEmpty(buscar) || m.TipoMovimiento.Contains(buscar) || m.Producto!.Nombre.Contains(buscar))
            .OrderByDescending(m => m.FechaMovimiento);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<MovimientoInventario>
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

        var movimiento = await _context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Producto)
            .Include(m => m.Sucursal)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movimiento == null) return NotFound();
        return View(movimiento);
    }
}
