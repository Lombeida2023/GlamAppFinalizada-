using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class AuditoriaLog
{
    public long Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Accion { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Entidad { get; set; } = string.Empty;

    [StringLength(100)]
    public string IdentificadorEntidad { get; set; } = string.Empty;

    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(50)]
    public string? DireccionIP { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
