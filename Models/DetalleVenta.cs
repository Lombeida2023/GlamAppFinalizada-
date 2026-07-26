using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class DetalleVenta
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public int Cantidad { get; set; }

    [Range(0.01, 99999)]
    public decimal PrecioUnitario { get; set; }

    [Range(0.01, 999999)]
    public decimal Subtotal { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
