using GlamApp.Data;
using GlamApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var hoy = DateTime.UtcNow.Date;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var ultimasCitas = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo)
            .OrderByDescending(c => c.FechaCita)
            .Take(8)
            .Select(c => new CitaReciente
            {
                Id = c.Id,
                FechaCita = c.FechaCita,
                Estado = c.Estado,
                Total = c.Total,
                ClienteNombre = _context.Clientes
                    .Where(cl => cl.Id == c.ClienteId)
                    .Select(cl => cl.Nombre + " " + cl.Apellido)
                    .FirstOrDefault() ?? "—",
                EmpleadoNombre = _context.Empleados
                    .Where(e => e.Id == c.EmpleadoId)
                    .Select(e => e.Nombre + " " + e.Apellido)
                    .FirstOrDefault() ?? "—"
            })
            .ToListAsync();

        var citasPorEstado = await _context.Citas
            .AsNoTracking()
            .Where(c => c.Activo)
            .GroupBy(c => c.Estado)
            .Select(g => new EstadoCita { Estado = g.Key, Cantidad = g.Count() })
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            TotalClientesActivos = await _context.Clientes.CountAsync(c => c.Activo),
            TotalEmpleados       = await _context.Empleados.CountAsync(e => e.Activo),
            TotalServiciosActivos= await _context.Servicios.CountAsync(s => s.Activo),
            TotalSucursales      = await _context.Sucursales.CountAsync(s => s.Activo),
            CitasHoy             = await _context.Citas.CountAsync(c => c.Activo && c.FechaCita >= hoy && c.FechaCita < hoy.AddDays(1)),
            CitasMes             = await _context.Citas.CountAsync(c => c.Activo && c.FechaCita >= inicioMes),
            IngresosMes          = await _context.Citas.Where(c => c.Activo && c.Estado == "Completada" && c.FechaCita >= inicioMes).SumAsync(c => (decimal?)c.Total) ?? 0,
            CitasPendientes      = await _context.Citas.CountAsync(c => c.Activo && c.Estado == "Pendiente"),
            UltimasCitas         = ultimasCitas,
            CitasPorEstado       = citasPorEstado
        };

        return View(vm);
    }
}
