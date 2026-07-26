  using System.ComponentModel.DataAnnotations;                                                                      
   
  namespace GlamApp.Models;                                                                                         
                                                                                                                  
  public class Cita
  {
      public int Id { get; set; }

      public int ClienteId { get; set; }
      public Cliente? Cliente { get; set; }

      public int EmpleadoId { get; set; }
      public Empleado? Empleado { get; set; }

      public int? SucursalId { get; set; }
      public Sucursal? Sucursal { get; set; }

      public DateTime FechaCita { get; set; }

      [Required]
      [StringLength(50)]
      public string Estado { get; set; } = "Pendiente";

      [Range(0, 99999)]
      public decimal Total { get; set; }

      [StringLength(500)]
      public string Observaciones { get; set; } = string.Empty;

      public bool Activo { get; set; } = true;
      public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
      public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
      public DateTime? FechaEliminacion { get; set; }

      public ICollection<DetalleCita> DetalleCitas { get; set; } = new List<DetalleCita>();
  }
