using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context) => _context = context;

    public async Task DescontarStockAsync(int ventaId, string usuarioId, string? ip = null)
    {
        var detalles = await _context.DetallesVenta
            .Where(d => d.VentaId == ventaId)
            .Include(d => d.Producto)
            .ToListAsync();

        var venta = await _context.Ventas.FindAsync(ventaId);

        foreach (var detalle in detalles)
        {
            var producto = detalle.Producto!;

            if (producto.Stock < detalle.Cantidad)
                throw new InvalidOperationException(
                    $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, requerido: {detalle.Cantidad}.");

            var stockAnterior = producto.Stock;
            producto.Stock -= detalle.Cantidad;

            _context.MovimientosInventario.Add(new MovimientoInventario
            {
                ProductoId = producto.Id,
                SucursalId = venta?.SucursalId ?? 1,
                TipoMovimiento = "SalidaVenta",
                Cantidad = detalle.Cantidad,
                StockAnterior = stockAnterior,
                StockPosterior = producto.Stock,
                Referencia = $"Venta #{ventaId}",
                UsuarioId = usuarioId,
                Observacion = string.Empty,
                FechaMovimiento = DateTime.UtcNow
            });
        }
    }

    public async Task RevertirStockAsync(int ventaId, string usuarioId, string? ip = null)
    {
        var detalles = await _context.DetallesVenta
            .Where(d => d.VentaId == ventaId)
            .Include(d => d.Producto)
            .ToListAsync();

        var venta = await _context.Ventas.FindAsync(ventaId);

        foreach (var detalle in detalles)
        {
            var producto = detalle.Producto!;
            var stockAnterior = producto.Stock;
            producto.Stock += detalle.Cantidad;

            _context.MovimientosInventario.Add(new MovimientoInventario
            {
                ProductoId = producto.Id,
                SucursalId = venta?.SucursalId ?? 1,
                TipoMovimiento = "DevolucionVenta",
                Cantidad = detalle.Cantidad,
                StockAnterior = stockAnterior,
                StockPosterior = producto.Stock,
                Referencia = $"Cancelación venta #{ventaId}",
                UsuarioId = usuarioId,
                Observacion = string.Empty,
                FechaMovimiento = DateTime.UtcNow
            });
        }
    }
}
