namespace GlamApp.ViewModels;

public class DashboardViewModel
{
    public int TotalClientesActivos { get; set; }
    public int TotalEmpleados { get; set; }
    public int CitasHoy { get; set; }
    public decimal IngresosMes { get; set; }
    public int CitasMes { get; set; }
    public int TotalServiciosActivos { get; set; }
    public int TotalSucursales { get; set; }
    public int CitasPendientes { get; set; }
    public List<CitaReciente> UltimasCitas { get; set; } = new();
    public List<EstadoCita> CitasPorEstado { get; set; } = new();
}

public class CitaReciente
{
    public int Id { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string EmpleadoNombre { get; set; } = string.Empty;
    public DateTime FechaCita { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class EstadoCita
{
    public string Estado { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}
