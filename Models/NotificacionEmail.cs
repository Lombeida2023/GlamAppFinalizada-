using System.ComponentModel.DataAnnotations;

namespace GlamApp.Models;

public class NotificacionEmail
{
    public int Id { get; set; }

    [Required]
    [StringLength(250)]
    public string Destinatario { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string Asunto { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string TipoNotificacion { get; set; } = string.Empty;

    public string Cuerpo { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Estado { get; set; } = "Pendiente";

    public int Intentos { get; set; } = 0;

    [StringLength(500)]
    public string MensajeError { get; set; } = string.Empty;

    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEnvio { get; set; }
}
