using System.Diagnostics;
using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Controllers;

public class HomeController : Controller
{
    private readonly IWebHostEnvironment _env;
    private readonly SeederService _seeder;
    private readonly AppDbContext _context;

    public HomeController(IWebHostEnvironment env, SeederService seeder, AppDbContext context)
    {
        _env = env;
        _seeder = seeder;
        _context = context;
    }

    public IActionResult Index() => View();

    public IActionResult Privacy() => View();

    public async Task<IActionResult> SembrarDatos()
    {
        if (!_env.IsDevelopment()) return NotFound();

        var mensaje = await _seeder.SembrarAsync();
        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ResetearYSembrar()
    {
        if (!_env.IsDevelopment()) return NotFound();

        // Eliminar datos en orden correcto por FK
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"MovimientosInventario\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"DetallesVenta\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Pagos\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Ventas\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Productos\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Proveedores\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"DetalleCitas\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Citas\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Clientes\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Empleados\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Servicios\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Categorias\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Sucursales\"");
        await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Usuarios\"");

        var mensaje = await _seeder.SembrarAsync();
        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
