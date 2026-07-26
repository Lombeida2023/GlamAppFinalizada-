using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class MovimientoInventario
{
    public int Id { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public int SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }

    [Required]
    [StringLength(50)]
    public string TipoMovimiento { get; set; } = string.Empty;

    public int Cantidad { get; set; }
    public int StockAnterior { get; set; }
    public int StockPosterior { get; set; }

    [StringLength(250)]
    public string Referencia { get; set; } = string.Empty;

    [StringLength(450)]
    public string UsuarioId { get; set; } = string.Empty;

    [StringLength(500)]
    public string Observacion { get; set; } = string.Empty;

    public DateTime FechaMovimiento { get; set; } = DateTime.UtcNow;
}
