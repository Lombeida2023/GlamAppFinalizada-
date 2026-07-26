namespace GlamApp.Services.Interfaces;

public interface IInventoryService
{
    /// <summary>
    /// Descuenta stock de los productos de una venta y registra movimientos.
    /// NO llama SaveChanges — el llamador lo hace dentro de la transacción.
    /// </summary>
    Task DescontarStockAsync(int ventaId, string usuarioId, string? ip = null);

    /// <summary>
    /// Revierte el stock de los productos de una venta cancelada y registra movimientos.
    /// NO llama SaveChanges — el llamador lo hace dentro de la transacción.
    /// </summary>
    Task RevertirStockAsync(int ventaId, string usuarioId, string? ip = null);
}
