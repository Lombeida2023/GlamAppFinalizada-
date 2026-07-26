using GlamApp.Models;

namespace GlamApp.Services.Interfaces;

public class PagoInicioResult
{
    public Pago Pago { get; set; } = null!;
    public string RedirectUrl { get; set; } = string.Empty;
}

public interface IPaymentService
{
    Task<PagoInicioResult> IniciarAsync(int ventaId, string proveedor);
    Task<Pago> ConfirmarPorOrdenIdAsync(string ordenId, string usuarioId, string ip);
    Task<Pago> ConfirmarPorPagoIdAsync(int pagoId, string ordenId, string usuarioId, string ip);
    Task CancelarVentaAsync(int ventaId);
}
