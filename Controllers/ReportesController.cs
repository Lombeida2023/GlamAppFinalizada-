using Microsoft.AspNetCore.Authorization;
using GlamApp.Data;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize]
public class ReportesController : Controller
{
    private readonly AppDbContext _context;

    public ReportesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var totalCitas = await _context.Citas.Where(c => c.Activo).SumAsync(c => c.Total);

        var promedio = await _context.Citas.Where(c => c.Activo).AnyAsync()
            ? await _context.Citas.Where(c => c.Activo).AverageAsync(c => (double)c.Total)
            : 0;

        var citasPorMes = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo && c.FechaCita >= DateTime.UtcNow.AddMonths(-12))
            .GroupBy(c => new { c.FechaCita.Year, c.FechaCita.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new CitasPorMes
            {
                Anio = g.Key.Year,
                Mes = g.Key.Month,
                TotalCitas = g.Count(),
                TotalIngresos = g.Sum(c => c.Total)
            })
            .ToListAsync();

        var topServiciosData = await _context.DetalleCitas
            .AsNoTracking()
            .GroupBy(d => d.ServicioId)
            .Select(g => new { ServicioId = g.Key, Count = g.Count(), Total = g.Sum(d => d.PrecioUnitario) })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        var servicioIds = topServiciosData.Select(x => x.ServicioId).ToList();
        var servicios = await _context.Servicios
            .AsNoTracking()
            .Where(s => servicioIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        var topServicios = topServiciosData.Select(x => new ServicioPopular
        {
            Nombre = servicios.GetValueOrDefault(x.ServicioId)?.Nombre ?? "Desconocido",
            TotalSolicitudes = x.Count,
            TotalIngresos = x.Total
        }).ToList();

        var topClientesData = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo)
            .GroupBy(c => c.ClienteId)
            .Select(g => new { ClienteId = g.Key, Count = g.Count(), Total = g.Sum(c => c.Total) })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        var clienteIds = topClientesData.Select(x => x.ClienteId).ToList();
        var clientes = await _context.Clientes
            .AsNoTracking()
            .Where(c => clienteIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id);

        var topClientes = topClientesData.Select(x => new ClienteRanking
        {
            NombreCompleto = clientes.ContainsKey(x.ClienteId)
                ? $"{clientes[x.ClienteId].Nombre} {clientes[x.ClienteId].Apellido}"
                : "Desconocido",
            TotalCitas = x.Count,
            TotalGastado = x.Total
        }).ToList();

        var vm = new ReportesViewModel
        {
            TotalGeneralCitas = totalCitas,
            PromedioTotalCita = promedio,
            TotalClientesActivos = await _context.Clientes.CountAsync(c => c.Activo),
            TotalClientesInactivos = await _context.Clientes.CountAsync(c => !c.Activo),
            CitasPorMes = citasPorMes,
            TopServicios = topServicios,
            TopClientes = topClientes
        };

        return View(vm);
    }
}

