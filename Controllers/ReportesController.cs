using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin,Supervisor,Auditor")]
public class ReportesController : Controller
{
    private readonly AppDbContext _context;

    public ReportesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var vm = await BuildViewModelAsync();
        return View(vm);
    }

    public async Task<IActionResult> Pdf()
    {
        var vm = await BuildViewModelAsync();
        return new ViewAsPdf("Pdf", vm)
        {
            FileName = $"Reportes_GlamApp_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
            PageSize = Size.A4,
            PageOrientation = Orientation.Portrait,
            PageMargins = new Margins(10, 10, 10, 10),
            CustomSwitches = "--disable-smart-shrinking"
        };
    }

    private async Task<ReportesViewModel> BuildViewModelAsync()
    {
        // ── KPIs ────────────────────────────────────────────────────────────────

        var totalCitas   = await _context.Citas.Where(c => c.Activo).SumAsync(c => c.Total);
        var hayCitas     = await _context.Citas.Where(c => c.Activo).AnyAsync();
        var promedio     = hayCitas ? await _context.Citas.Where(c => c.Activo).AverageAsync(c => (double)c.Total) : 0;
        var totalVentas  = await _context.Ventas.SumAsync(v => v.Total);
        var pagosAprobados = await _context.Pagos.Where(p => p.Estado == "Aprobado").SumAsync(p => p.Monto);
        var totalProductos = await _context.Productos.CountAsync(p => p.Activo);
        var bajosStockCount = await _context.Productos.CountAsync(p => p.Activo && p.Stock <= p.StockMinimo);

        // ── Reporte 1: Citas por mes (últimos 12 meses) ─────────────────────────

        var citasPorMes = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo && c.FechaCita >= DateTime.UtcNow.AddMonths(-12))
            .GroupBy(c => new { c.FechaCita.Year, c.FechaCita.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new CitasPorMes
            {
                Anio          = g.Key.Year,
                Mes           = g.Key.Month,
                TotalCitas    = g.Count(),
                TotalIngresos = g.Sum(c => c.Total)
            })
            .ToListAsync();

        // ── Reporte 2: Top 10 servicios más solicitados ──────────────────────────

        var topServData = await _context.DetalleCitas
            .AsNoTracking()
            .GroupBy(d => d.ServicioId)
            .Select(g => new { ServicioId = g.Key, Count = g.Count(), Total = g.Sum(d => d.PrecioUnitario) })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        var servIds  = topServData.Select(x => x.ServicioId).ToList();
        var servicios = await _context.Servicios.AsNoTracking()
            .Where(s => servIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        var topServicios = topServData.Select(x => new ServicioPopular
        {
            Nombre           = servicios.GetValueOrDefault(x.ServicioId)?.Nombre ?? "—",
            TotalSolicitudes = x.Count,
            TotalIngresos    = x.Total
        }).ToList();

        // ── Reporte 3: Top 10 clientes con más citas ────────────────────────────

        var topCliData = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo)
            .GroupBy(c => c.ClienteId)
            .Select(g => new { ClienteId = g.Key, Count = g.Count(), Total = g.Sum(c => c.Total) })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        var cliIds  = topCliData.Select(x => x.ClienteId).ToList();
        var clientes = await _context.Clientes.AsNoTracking()
            .Where(c => cliIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id);

        var topClientes = topCliData.Select(x => new ClienteRanking
        {
            NombreCompleto = clientes.TryGetValue(x.ClienteId, out var cl)
                ? $"{cl.Nombre} {cl.Apellido}" : "—",
            TotalCitas  = x.Count,
            TotalGastado = x.Total
        }).ToList();

        // ── Reporte 4: Citas por estado ──────────────────────────────────────────

        var totalTodasCitas = await _context.Citas.IgnoreQueryFilters().CountAsync();
        var citasPorEstado = await _context.Citas
            .IgnoreQueryFilters()
            .GroupBy(c => c.Estado)
            .Select(g => new { Estado = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        var citasEstado = citasPorEstado.Select(x => new EstadoConteo
        {
            Estado     = x.Estado,
            Total      = x.Total,
            Porcentaje = totalTodasCitas > 0 ? Math.Round(x.Total * 100.0 / totalTodasCitas, 1) : 0
        }).ToList();

        // ── Reporte 5: Top 10 empleados con más citas atendidas ─────────────────

        var topEmpData = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo)
            .GroupBy(c => c.EmpleadoId)
            .Select(g => new { EmpId = g.Key, Count = g.Count(), Total = g.Sum(c => c.Total) })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        var empIds    = topEmpData.Select(x => x.EmpId).ToList();
        var empleados = await _context.Empleados.AsNoTracking()
            .IgnoreQueryFilters()
            .Where(e => empIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id);

        var topEmpleados = topEmpData.Select(x => new EmpleadoRanking
        {
            NombreCompleto = empleados.TryGetValue(x.EmpId, out var emp)
                ? $"{emp.Nombre} {emp.Apellido}" : "—",
            TotalCitas    = x.Count,
            TotalIngresos = x.Total
        }).ToList();

        // ── Reporte 6: Ingresos por sucursal (top 10) ───────────────────────────

        var ingresosSucursal = await _context.Ventas
            .AsNoTracking()
            .Include(v => v.Sucursal)
            .GroupBy(v => new { v.SucursalId, v.Sucursal!.Nombre })
            .Select(g => new SucursalIngresos
            {
                Nombre        = g.Key.Nombre,
                TotalVentas   = g.Count(),
                TotalIngresos = g.Sum(v => v.Total)
            })
            .OrderByDescending(x => x.TotalIngresos)
            .Take(10)
            .ToListAsync();

        // ── Reporte 7: Ventas por estado ─────────────────────────────────────────

        var ventasPorEstado = await _context.Ventas
            .AsNoTracking()
            .GroupBy(v => v.Estado)
            .Select(g => new EstadoVenta
            {
                Estado    = g.Key,
                Total     = g.Count(),
                MontoTotal = g.Sum(v => v.Total)
            })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        // ── Reporte 8: Pagos por proveedor ───────────────────────────────────────

        var pagosPorProv = await _context.Pagos
            .AsNoTracking()
            .GroupBy(p => p.ProveedorPago)
            .Select(g => new PagoProveedor
            {
                Proveedor   = g.Key,
                TotalPagos  = g.Count(),
                MontoTotal  = g.Sum(p => p.Monto)
            })
            .OrderByDescending(x => x.TotalPagos)
            .ToListAsync();

        // ── Reporte 9: Movimientos de inventario por tipo ────────────────────────

        var movPorTipo = await _context.MovimientosInventario
            .AsNoTracking()
            .GroupBy(m => m.TipoMovimiento)
            .Select(g => new MovimientoTipo
            {
                Tipo              = g.Key,
                TotalMovimientos  = g.Count(),
                TotalCantidad     = g.Sum(m => m.Cantidad)
            })
            .OrderByDescending(x => x.TotalMovimientos)
            .ToListAsync();

        // ── Reporte 10: Top 10 categorías con más servicios ─────────────────────

        var topCategorias = await _context.Servicios
            .AsNoTracking()
            .Include(s => s.Categoria)
            .Where(s => s.Activo)
            .GroupBy(s => new { s.CategoriaId, s.Categoria!.Nombre })
            .Select(g => new CategoriaRanking
            {
                Nombre         = g.Key.Nombre,
                TotalServicios = g.Count()
            })
            .OrderByDescending(x => x.TotalServicios)
            .Take(10)
            .ToListAsync();

        // ── Reporte 11: Productos con bajo stock ────────────────────────────────

        var productosBajoStock = await _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Where(p => p.Activo && p.Stock <= p.StockMinimo)
            .OrderBy(p => p.Stock)
            .Take(20)
            .ToListAsync();

        // ── Reporte 12: Top 10 proveedores por cantidad de productos ────────────

        var topProveedores = await _context.Productos
            .AsNoTracking()
            .Include(p => p.Proveedor)
            .Where(p => p.Activo)
            .GroupBy(p => new { p.ProveedorId, p.Proveedor!.Nombre })
            .Select(g => new ProveedorRanking
            {
                Nombre        = g.Key.Nombre,
                TotalProductos = g.Count()
            })
            .OrderByDescending(x => x.TotalProductos)
            .Take(10)
            .ToListAsync();

        // ── Armar ViewModel ─────────────────────────────────────────────────────

        return new ReportesViewModel
        {
            TotalGeneralCitas      = totalCitas,
            PromedioTotalCita      = promedio,
            TotalClientesActivos   = await _context.Clientes.CountAsync(c => c.Activo),
            TotalClientesInactivos = await _context.Clientes.CountAsync(c => !c.Activo),
            TotalVentas            = totalVentas,
            TotalPagosAprobados    = pagosAprobados,
            TotalProductos         = totalProductos,
            ProductosBajoStockCount = bajosStockCount,
            FechaGeneracion        = DateTime.Now,
            CitasPorMes            = citasPorMes,
            TopServicios           = topServicios,
            TopClientes            = topClientes,
            CitasPorEstado         = citasEstado,
            TopEmpleados           = topEmpleados,
            IngresosPorSucursal    = ingresosSucursal,
            VentasPorEstado        = ventasPorEstado,
            PagosPorProveedor      = pagosPorProv,
            MovimientosPorTipo     = movPorTipo,
            TopCategorias          = topCategorias,
            ProductosBajoStock     = productosBajoStock,
            TopProveedores         = topProveedores
        };
    }
}
