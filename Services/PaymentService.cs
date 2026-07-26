using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;
    private readonly IEnumerable<IPaymentGateway> _gateways;
    private readonly IInventoryService _inventoryService;
    private readonly IAuditService _auditService;
    private readonly IEmailService _emailService;

    public PaymentService(
        AppDbContext context,
        IEnumerable<IPaymentGateway> gateways,
        IInventoryService inventoryService,
        IAuditService auditService,
        IEmailService emailService)
    {
        _context = context;
        _gateways = gateways;
        _inventoryService = inventoryService;
        _auditService = auditService;
        _emailService = emailService;
    }

    public async Task<PagoInicioResult> IniciarAsync(int ventaId, string proveedor)
    {
        var venta = await _context.Ventas.FindAsync(ventaId)
            ?? throw new InvalidOperationException("Venta no encontrada.");

        var gateway = _gateways.FirstOrDefault(g => g.ProviderName == proveedor)
            ?? throw new InvalidOperationException($"Pasarela '{proveedor}' no registrada.");

        var request = new PaymentRequest
        {
            Amount = venta.Total,
            Currency = "USD",
            Reference = $"Venta GlamApp #{venta.Id}",
            VentaId = venta.Id,
            ClientTransactionId = DateTime.UtcNow.ToString("yyMMddHHmmssfff")[..15]
        };

        var result = await gateway.CreatePaymentAsync(request);

        if (!result.Success)
            throw new InvalidOperationException(result.ErrorMessage ?? "Error al crear el pago.");

        var pago = new Pago
        {
            VentaId = venta.Id,
            ProveedorPago = proveedor,
            IdentificadorExterno = result.ExternalId,
            Monto = venta.Total,
            Moneda = "USD",
            Estado = "Pendiente",
            GatewayResponse = result.RawResponse,
            FechaCreacion = DateTime.UtcNow
        };

        if (proveedor == "PayPal")
        {
            pago.PayPalOrderId = result.ExternalId;
            pago.PayPalApprovalUrl = result.PaymentUrl;
        }
        else if (proveedor == "PayPhone")
        {
            pago.PayphonePaymentUrl = result.PaymentUrl;
        }

        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync();

        return new PagoInicioResult { Pago = pago, RedirectUrl = result.PaymentUrl };
    }

    public async Task<Pago> ConfirmarPorOrdenIdAsync(string ordenId, string usuarioId, string ip)
    {
        var pago = await _context.Pagos
            .Include(p => p.Venta)
            .FirstOrDefaultAsync(p => p.PayPalOrderId == ordenId || p.IdentificadorExterno == ordenId)
            ?? throw new InvalidOperationException("Pago no encontrado.");

        // Idempotencia
        if (pago.Estado == "Aprobado") return pago;

        var gateway = _gateways.FirstOrDefault(g => g.ProviderName == pago.ProveedorPago)
            ?? throw new InvalidOperationException("Pasarela no encontrada.");

        var verResult = await gateway.VerifyPaymentAsync(ordenId);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            pago.Estado = "Aprobado";
            pago.MensajeRespuesta = "Pago aprobado";
            pago.FechaConfirmacion = DateTime.UtcNow;
            pago.GatewayResponse = verResult.RawResponse;

            if (!string.IsNullOrEmpty(verResult.CaptureId))
                pago.PayPalCaptureId = verResult.CaptureId;

            if (pago.Venta != null)
                pago.Venta.Estado = "Confirmada";

            await _inventoryService.DescontarStockAsync(pago.VentaId, usuarioId, ip);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        await _auditService.RegistrarAsync("ConfirmarPago", "Pago", pago.Id.ToString(),
            usuarioId, ip, "Pendiente", "Aprobado");

        await _emailService.EnqueueAsync(
            usuarioId,
            $"Pago confirmado - GlamApp #{pago.VentaId}",
            $"<h2>Tu pago fue aprobado</h2><p>Venta #{pago.VentaId} por <strong>${pago.Monto:F2}</strong> ha sido confirmada.</p>",
            "VentaAprobada");

        return pago;
    }

    public async Task<Pago> ConfirmarPorPagoIdAsync(int pagoId, string ordenId, string usuarioId, string ip)
    {
        var pago = await _context.Pagos
            .Include(p => p.Venta)
            .FirstOrDefaultAsync(p => p.Id == pagoId)
            ?? throw new InvalidOperationException("Pago no encontrado.");

        // Idempotencia
        if (pago.Estado == "Aprobado") return pago;

        var gateway = _gateways.FirstOrDefault(g => g.ProviderName == pago.ProveedorPago)
            ?? throw new InvalidOperationException("Pasarela no encontrada.");

        var verResult = await gateway.VerifyPaymentAsync(ordenId);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            pago.Estado = "Aprobado";
            pago.MensajeRespuesta = "Pago aprobado";
            pago.FechaConfirmacion = DateTime.UtcNow;
            pago.GatewayResponse = verResult.RawResponse;

            if (!string.IsNullOrEmpty(verResult.CaptureId))
                pago.PayPalCaptureId = verResult.CaptureId;

            if (pago.Venta != null)
                pago.Venta.Estado = "Confirmada";

            await _inventoryService.DescontarStockAsync(pago.VentaId, usuarioId, ip);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        await _auditService.RegistrarAsync("ConfirmarPago", "Pago", pago.Id.ToString(),
            usuarioId, ip, "Pendiente", "Aprobado");

        await _emailService.EnqueueAsync(
            usuarioId,
            $"Pago confirmado - GlamApp #{pago.VentaId}",
            $"<h2>Tu pago fue aprobado</h2><p>Venta #{pago.VentaId} por <strong>${pago.Monto:F2}</strong> ha sido confirmada.</p>",
            "VentaAprobada");

        return pago;
    }

    public async Task CancelarVentaAsync(int ventaId)
    {
        var venta = await _context.Ventas.FindAsync(ventaId);
        if (venta == null) return;

        var pagoPendiente = await _context.Pagos
            .Where(p => p.VentaId == ventaId && p.Estado == "Pendiente")
            .FirstOrDefaultAsync();

        if (pagoPendiente != null)
            pagoPendiente.Estado = "Cancelado";

        if (venta.Estado == "Pendiente")
            venta.Estado = "Cancelada";

        await _context.SaveChangesAsync();
    }
}
