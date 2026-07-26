using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services.Interfaces;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Operador")]
public class VentasController : Controller
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public VentasController(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Productos = new SelectList(
            await _context.Productos
                .AsNoTracking()
                .Where(p => p.Activo && p.Stock > 0)
                .OrderBy(p => p.Nombre)
                .ToListAsync(),
            "Id", "Nombre");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(int[] productoIds, int[] cantidades)
    {
        var productos = await _context.Productos
            .Where(p => productoIds.Contains(p.Id))
            .ToListAsync();

        // Validar stock antes de iniciar la transacción
        for (int i = 0; i < productoIds.Length; i++)
        {
            var producto = productos.FirstOrDefault(p => p.Id == productoIds[i]);
            if (producto == null || cantidades[i] <= 0) continue;

            if (producto.Stock < cantidades[i])
            {
                TempData["Error"] = $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}.";
                return RedirectToAction(nameof(Create));
            }
        }

        var sucursal = await _context.Sucursales.FirstOrDefaultAsync();
        if (sucursal == null)
        {
            TempData["Error"] = "No hay sucursales registradas.";
            return RedirectToAction(nameof(Create));
        }

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var venta = new Venta
            {
                UsuarioId = usuarioId,
                SucursalId = sucursal.Id,
                Estado = "Pendiente",
                FechaVenta = DateTime.UtcNow,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            for (int i = 0; i < productoIds.Length; i++)
            {
                var producto = productos.FirstOrDefault(p => p.Id == productoIds[i]);
                if (producto == null || cantidades[i] <= 0) continue;

                var subtotal = producto.PrecioVenta * cantidades[i];
                venta.DetallesVenta.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = cantidades[i],
                    PrecioUnitario = producto.PrecioVenta,
                    Subtotal = subtotal
                });
                venta.Subtotal += subtotal;
                venta.Total += subtotal;
            }

            if (!venta.DetallesVenta.Any())
            {
                TempData["Error"] = "Debes agregar al menos un producto.";
                return RedirectToAction(nameof(Create));
            }

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _auditService.RegistrarAsync("CrearVenta", "Venta", venta.Id.ToString(),
                usuarioId, ip, null, $"Total={venta.Total}");

            return RedirectToAction(nameof(Details), new { id = venta.Id });
        }
        catch
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Error al registrar la venta. Intenta nuevamente.";
            return RedirectToAction(nameof(Create));
        }
    }

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Ventas
            .AsNoTracking()
            .Include(v => v.Sucursal)
            .Where(v => string.IsNullOrEmpty(buscar) || v.Estado.Contains(buscar))
            .OrderByDescending(v => v.FechaVenta);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Venta>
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

        var venta = await _context.Ventas
            .AsNoTracking()
            .Include(v => v.Sucursal)
            .Include(v => v.DetallesVenta).ThenInclude(d => d.Producto)
            .Include(v => v.Pagos)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null) return NotFound();
        return View(venta);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Supervisor")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var venta = await _context.Ventas.FindAsync(id);
        if (venta == null) return NotFound();

        if (venta.Estado == "Confirmada")
        {
            TempData["Error"] = "No se puede cancelar una venta ya confirmada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var estadoAnterior = venta.Estado;
            venta.Estado = "Cancelada";
            venta.FechaActualizacion = DateTime.UtcNow;

            var pagoPendiente = await _context.Pagos
                .Where(p => p.VentaId == id && p.Estado == "Pendiente")
                .FirstOrDefaultAsync();

            if (pagoPendiente != null)
                pagoPendiente.Estado = "Cancelado";

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _auditService.RegistrarAsync("CancelarVenta", "Venta", id.ToString(),
                usuarioId, ip, estadoAnterior, "Cancelada");
        }
        catch
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Error al cancelar la venta.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
