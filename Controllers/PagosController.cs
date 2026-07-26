using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services.Interfaces;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Operador")]
public class PagosController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPaymentService _paymentService;
    private readonly IAuditService _auditService;

    public PagosController(AppDbContext context, IPaymentService paymentService, IAuditService auditService)
    {
        _context = context;
        _paymentService = paymentService;
        _auditService = auditService;
    }

    private string UsuarioId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    private string Ip => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";

    public async Task<IActionResult> CreateLink(int ventaId)
    {
        var venta = await _context.Ventas.FirstOrDefaultAsync(v => v.Id == ventaId);
        if (venta == null) return NotFound();

        if (venta.Total < 1.00m)
        {
            TempData["Error"] = "El total debe ser mayor a $1.00 para generar el link.";
            return RedirectToAction("Details", "Ventas", new { id = ventaId });
        }

        try
        {
            var result = await _paymentService.IniciarAsync(ventaId, "PayPhone");
            await _auditService.RegistrarAsync("IniciarPago", "Pago", result.Pago.Id.ToString(),
                UsuarioId, Ip, null, "PayPhone-Pendiente");
            return RedirectToAction(nameof(Details), new { id = result.Pago.Id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Details", "Ventas", new { id = ventaId });
        }
    }

    public async Task<IActionResult> CreatePayPalOrder(int ventaId)
    {
        var venta = await _context.Ventas.FirstOrDefaultAsync(v => v.Id == ventaId);
        if (venta == null) return NotFound();

        try
        {
            var result = await _paymentService.IniciarAsync(ventaId, "PayPal");
            await _auditService.RegistrarAsync("IniciarPago", "Pago", result.Pago.Id.ToString(),
                UsuarioId, Ip, null, "PayPal-Pendiente");
            return Redirect(result.RedirectUrl);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Details", "Ventas", new { id = ventaId });
        }
    }

    [AllowAnonymous]
    public async Task<IActionResult> Success(string token)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anon";
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            var pago = await _paymentService.ConfirmarPorOrdenIdAsync(token, userId, ip);
            return RedirectToAction(nameof(Details), new { id = pago.Id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Ventas");
        }
    }

    public async Task<IActionResult> PayPalButton(int ventaId)
    {
        var venta = await _context.Ventas.FirstOrDefaultAsync(v => v.Id == ventaId);
        if (venta == null) return NotFound();
        return View(venta);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePayPalButtonOrderJson(int ventaId)
    {
        try
        {
            var result = await _paymentService.IniciarAsync(ventaId, "PayPal");
            return Json(new { paypalOrderId = result.Pago.PayPalOrderId, pagoId = result.Pago.Id });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CapturePayPalButtonOrderJson([FromBody] CaptureRequest body)
    {
        try
        {
            var pago = await _paymentService.ConfirmarPorPagoIdAsync(body.PagoId, body.PaypalOrderId, UsuarioId, Ip);
            return Json(new { success = true, redirectUrl = Url.Action(nameof(Details), new { id = pago.Id }) });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [AllowAnonymous]
    public IActionResult Cancel()
    {
        TempData["Error"] = "El pago con PayPal fue cancelado.";
        return RedirectToAction("Index", "Ventas");
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmarPayPhone(int id)
    {
        var pago = await _context.Pagos.Include(p => p.Venta).FirstOrDefaultAsync(p => p.Id == id);
        if (pago == null) return NotFound();

        if (pago.Estado == "Aprobado")
        {
            TempData["Info"] = "El pago ya estaba aprobado.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var inventoryService = HttpContext.RequestServices.GetRequiredService<IInventoryService>();

            pago.Estado = "Aprobado";
            pago.MensajeRespuesta = "Confirmado manualmente";
            pago.FechaConfirmacion = DateTime.UtcNow;

            if (pago.Venta != null)
                pago.Venta.Estado = "Confirmada";

            await inventoryService.DescontarStockAsync(pago.VentaId, UsuarioId, Ip);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Error al confirmar el pago.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await _auditService.RegistrarAsync("ConfirmarPago", "Pago", pago.Id.ToString(),
            UsuarioId, Ip, "Pendiente", "Aprobado");

        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Index(int pagina = 1, string buscar = "")
    {
        const int tamanoPagina = 20;

        var query = _context.Pagos
            .AsNoTracking()
            .Include(p => p.Venta)
            .Where(p => string.IsNullOrEmpty(buscar) || p.Estado.Contains(buscar) || p.ProveedorPago.Contains(buscar))
            .OrderByDescending(p => p.FechaCreacion);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var vm = new PaginadoViewModel<Pago>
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

        var pago = await _context.Pagos
            .AsNoTracking()
            .Include(p => p.Venta)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pago == null) return NotFound();
        return View(pago);
    }
}

public class CaptureRequest
{
    public string PaypalOrderId { get; set; } = string.Empty;
    public int PagoId { get; set; }
}
