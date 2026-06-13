namespace GlamApp.ViewModels;

public class ReportesViewModel
{
    public decimal TotalGeneralCitas { get; set; }
    public double PromedioTotalCita { get; set; }
    public int TotalClientesActivos { get; set; }
    public int TotalClientesInactivos { get; set; }
    public List<CitasPorMes> CitasPorMes { get; set; } = new();
    public List<ServicioPopular> TopServicios { get; set; } = new();
    public List<ClienteRanking> TopClientes { get; set; } = new();
}

public class CitasPorMes
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int TotalCitas { get; set; }
    public decimal TotalIngresos { get; set; }
}

public class ServicioPopular
{
    public string Nombre { get; set; } = string.Empty;
    public int TotalSolicitudes { get; set; }
    public decimal TotalIngresos { get; set; }
}

public class ClienteRanking
{
    public string NombreCompleto { get; set; } = string.Empty;
    public int TotalCitas { get; set; }
    public decimal TotalGastado { get; set; }
}
