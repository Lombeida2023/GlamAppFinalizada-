using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class Pago
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    [Required]
    [StringLength(50)]
    public string ProveedorPago { get; set; } = string.Empty;

    [StringLength(250)]
    public string IdentificadorExterno { get; set; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Monto { get; set; }

    [StringLength(10)]
    public string Moneda { get; set; } = "USD";

    [Required]
    [StringLength(50)]
    public string Estado { get; set; } = "Pendiente";

    [StringLength(500)]
    public string MensajeRespuesta { get; set; } = string.Empty;

    public int IntentosVerificacion { get; set; } = 0;

    [StringLength(500)]
    public string? PayphonePaymentUrl { get; set; }

    [StringLength(100)]
    public string? PayPalOrderId { get; set; }

    [StringLength(100)]
    public string? PayPalCaptureId { get; set; }

    [StringLength(500)]
    public string? PayPalApprovalUrl { get; set; }

    public string? GatewayResponse { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaConfirmacion { get; set; }
}
