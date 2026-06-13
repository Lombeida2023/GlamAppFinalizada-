using GlamApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Servicio> Servicios { get; set; }
    public DbSet<Empleado> Empleados { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<DetalleCita> DetalleCitas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Sucursal> Sucursales { get; set; }
}
