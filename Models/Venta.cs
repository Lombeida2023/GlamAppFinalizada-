using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class Venta
{
    public int Id { get; set; }

    public int? CitaId { get; set; }
    public Cita? Cita { get; set; }

    [StringLength(450)]
    public string UsuarioId { get; set; } = string.Empty;

    public int SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }

    [Range(0, 999999)]
    public decimal Subtotal { get; set; }

    [Range(0, 999999)]
    public decimal Total { get; set; }

    [Required]
    [StringLength(50)]
    public string Estado { get; set; } = "Pendiente";

    public DateTime FechaVenta { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
