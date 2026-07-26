using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [StringLength(300)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 99999)]
    public decimal PrecioVenta { get; set; }

    [Range(0.01, 99999)]
    public decimal PrecioCompra { get; set; }

    public int Stock { get; set; }
    public int StockMinimo { get; set; }

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public int ProveedorId { get; set; }
    public Proveedor? Proveedor { get; set; }

    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEliminacion { get; set; }
    public string? EliminadoPor { get; set; }

    public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}
