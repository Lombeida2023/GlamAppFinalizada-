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
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Venta> Ventas { get; set; }
    public DbSet<DetalleVenta> DetallesVenta { get; set; }
    public DbSet<Pago> Pagos { get; set; }
    public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
    public DbSet<NotificacionEmail> NotificacionesEmail { get; set; }
    public DbSet<AuditoriaLog> AuditoriaLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Filtros globales de eliminación lógica
        modelBuilder.Entity<Categoria>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Servicio>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Cliente>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Empleado>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Sucursal>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Proveedor>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Producto>().HasQueryFilter(e => e.Activo);
        modelBuilder.Entity<Cita>().HasQueryFilter(e => e.Activo);

        // Índices — Clientes
        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Email).HasDatabaseName("IX_Clientes_Email");
        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Activo).HasDatabaseName("IX_Clientes_Activo");

        // Índices — Citas
        modelBuilder.Entity<Cita>()
            .HasIndex(c => c.ClienteId).HasDatabaseName("IX_Citas_ClienteId");
        modelBuilder.Entity<Cita>()
            .HasIndex(c => c.EmpleadoId).HasDatabaseName("IX_Citas_EmpleadoId");
        modelBuilder.Entity<Cita>()
            .HasIndex(c => c.SucursalId).HasDatabaseName("IX_Citas_SucursalId");
        modelBuilder.Entity<Cita>()
            .HasIndex(c => c.FechaCita).HasDatabaseName("IX_Citas_FechaCita");
        modelBuilder.Entity<Cita>()
            .HasIndex(c => c.Estado).HasDatabaseName("IX_Citas_Estado");

        // Índices — Ventas
        modelBuilder.Entity<Venta>()
            .HasIndex(v => v.CitaId).HasDatabaseName("IX_Ventas_CitaId");
        modelBuilder.Entity<Venta>()
            .HasIndex(v => v.SucursalId).HasDatabaseName("IX_Ventas_SucursalId");
        modelBuilder.Entity<Venta>()
            .HasIndex(v => v.Estado).HasDatabaseName("IX_Ventas_Estado");
        modelBuilder.Entity<Venta>()
            .HasIndex(v => v.FechaVenta).HasDatabaseName("IX_Ventas_FechaVenta");

        // Índices — Pagos
        modelBuilder.Entity<Pago>()
            .HasIndex(p => p.VentaId).HasDatabaseName("IX_Pagos_VentaId");
        modelBuilder.Entity<Pago>()
            .HasIndex(p => p.Estado).HasDatabaseName("IX_Pagos_Estado");
        modelBuilder.Entity<Pago>()
            .HasIndex(p => p.ProveedorPago).HasDatabaseName("IX_Pagos_ProveedorPago");
        modelBuilder.Entity<Pago>()
            .HasIndex(p => p.IdentificadorExterno).HasDatabaseName("IX_Pagos_IdentificadorExterno");

        // Índices — Productos
        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.CategoriaId).HasDatabaseName("IX_Productos_CategoriaId");
        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.ProveedorId).HasDatabaseName("IX_Productos_ProveedorId");
        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.Codigo).HasDatabaseName("IX_Productos_Codigo");
        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.Activo).HasDatabaseName("IX_Productos_Activo");

        // Índices — MovimientosInventario
        modelBuilder.Entity<MovimientoInventario>()
            .HasIndex(m => m.ProductoId).HasDatabaseName("IX_MovInventario_ProductoId");
        modelBuilder.Entity<MovimientoInventario>()
            .HasIndex(m => m.SucursalId).HasDatabaseName("IX_MovInventario_SucursalId");
        modelBuilder.Entity<MovimientoInventario>()
            .HasIndex(m => m.FechaMovimiento).HasDatabaseName("IX_MovInventario_FechaMovimiento");
        modelBuilder.Entity<MovimientoInventario>()
            .HasIndex(m => m.TipoMovimiento).HasDatabaseName("IX_MovInventario_TipoMovimiento");

        // Índices — AuditoriaLogs
        modelBuilder.Entity<AuditoriaLog>()
            .HasIndex(a => a.Accion).HasDatabaseName("IX_AuditoriaLogs_Accion");
        modelBuilder.Entity<AuditoriaLog>()
            .HasIndex(a => a.Entidad).HasDatabaseName("IX_AuditoriaLogs_Entidad");
        modelBuilder.Entity<AuditoriaLog>()
            .HasIndex(a => a.FechaCreacion).HasDatabaseName("IX_AuditoriaLogs_FechaCreacion");

        // Índices — NotificacionesEmail
        modelBuilder.Entity<NotificacionEmail>()
            .HasIndex(n => n.Estado).HasDatabaseName("IX_NotificacionesEmail_Estado");
        modelBuilder.Entity<NotificacionEmail>()
            .HasIndex(n => n.TipoNotificacion).HasDatabaseName("IX_NotificacionesEmail_Tipo");

        // Índices — Servicios
        modelBuilder.Entity<Servicio>()
            .HasIndex(s => s.CategoriaId).HasDatabaseName("IX_Servicios_CategoriaId");
        modelBuilder.Entity<Servicio>()
            .HasIndex(s => s.Activo).HasDatabaseName("IX_Servicios_Activo");

        // Índices — Empleados
        modelBuilder.Entity<Empleado>()
            .HasIndex(e => e.SucursalId).HasDatabaseName("IX_Empleados_SucursalId");
        modelBuilder.Entity<Empleado>()
            .HasIndex(e => e.Activo).HasDatabaseName("IX_Empleados_Activo");
    }
}
