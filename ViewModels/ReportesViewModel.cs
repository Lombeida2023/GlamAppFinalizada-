using GlamApp.Models;

namespace GlamApp.ViewModels;

public class ReportesViewModel
{
    // KPIs
    public decimal TotalGeneralCitas { get; set; }
    public double PromedioTotalCita { get; set; }
    public int TotalClientesActivos { get; set; }
    public int TotalClientesInactivos { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal TotalPagosAprobados { get; set; }
    public int TotalProductos { get; set; }
    public int ProductosBajoStockCount { get; set; }
    public DateTime FechaGeneracion { get; set; } = DateTime.Now;

    // Reporte 1 — Citas por mes (últimos 12 meses)
    public List<CitasPorMes> CitasPorMes { get; set; } = new();

    // Reporte 2 — Top 10 servicios más solicitados
    public List<ServicioPopular> TopServicios { get; set; } = new();

    // Reporte 3 — Top 10 clientes con más citas
    public List<ClienteRanking> TopClientes { get; set; } = new();

    // Reporte 4 — Citas por estado
    public List<EstadoConteo> CitasPorEstado { get; set; } = new();

    // Reporte 5 — Top 10 empleados con más citas atendidas
    public List<EmpleadoRanking> TopEmpleados { get; set; } = new();

    // Reporte 6 — Ingresos por sucursal (top 10)
    public List<SucursalIngresos> IngresosPorSucursal { get; set; } = new();

    // Reporte 7 — Ventas por estado
    public List<EstadoVenta> VentasPorEstado { get; set; } = new();

    // Reporte 8 — Pagos por proveedor (PayPal vs PayPhone)
    public List<PagoProveedor> PagosPorProveedor { get; set; } = new();

    // Reporte 9 — Movimientos de inventario por tipo
    public List<MovimientoTipo> MovimientosPorTipo { get; set; } = new();

    // Reporte 10 — Top 10 categorías con más servicios
    public List<CategoriaRanking> TopCategorias { get; set; } = new();

    // Reporte 11 — Productos con bajo stock
    public List<Producto> ProductosBajoStock { get; set; } = new();

    // Reporte 12 — Top 10 proveedores por cantidad de productos
    public List<ProveedorRanking> TopProveedores { get; set; } = new();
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

public class EstadoConteo
{
    public string Estado { get; set; } = string.Empty;
    public int Total { get; set; }
    public double Porcentaje { get; set; }
}

public class EmpleadoRanking
{
    public string NombreCompleto { get; set; } = string.Empty;
    public int TotalCitas { get; set; }
    public decimal TotalIngresos { get; set; }
}

public class SucursalIngresos
{
    public string Nombre { get; set; } = string.Empty;
    public int TotalVentas { get; set; }
    public decimal TotalIngresos { get; set; }
}

public class EstadoVenta
{
    public string Estado { get; set; } = string.Empty;
    public int Total { get; set; }
    public decimal MontoTotal { get; set; }
}

public class PagoProveedor
{
    public string Proveedor { get; set; } = string.Empty;
    public int TotalPagos { get; set; }
    public decimal MontoTotal { get; set; }
}

public class MovimientoTipo
{
    public string Tipo { get; set; } = string.Empty;
    public int TotalMovimientos { get; set; }
    public int TotalCantidad { get; set; }
}

public class CategoriaRanking
{
    public string Nombre { get; set; } = string.Empty;
    public int TotalServicios { get; set; }
}

public class ProveedorRanking
{
    public string Nombre { get; set; } = string.Empty;
    public int TotalProductos { get; set; }
}
