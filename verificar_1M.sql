-- Consulta de comprobación: 1.000.000 de registros de negocio
-- Las tablas de Identity, migraciones y logs técnicos están excluidas del conteo.

SELECT
    (SELECT COUNT(*) FROM "Categorias")            AS categorias,
    (SELECT COUNT(*) FROM "Servicios")             AS servicios,
    (SELECT COUNT(*) FROM "Sucursales")            AS sucursales,
    (SELECT COUNT(*) FROM "Usuarios")              AS usuarios,
    (SELECT COUNT(*) FROM "Empleados")             AS empleados,
    (SELECT COUNT(*) FROM "Clientes")              AS clientes,
    (SELECT COUNT(*) FROM "Citas")                 AS citas,
    (SELECT COUNT(*) FROM "DetalleCitas")          AS detalle_citas,
    (SELECT COUNT(*) FROM "Proveedores")           AS proveedores,
    (SELECT COUNT(*) FROM "Productos")             AS productos,
    (SELECT COUNT(*) FROM "Ventas")                AS ventas,
    (SELECT COUNT(*) FROM "DetallesVenta")         AS detalles_venta,
    (SELECT COUNT(*) FROM "Pagos")                 AS pagos,
    (SELECT COUNT(*) FROM "MovimientosInventario") AS movimientos_inventario,

    (SELECT COUNT(*) FROM "Categorias") +
    (SELECT COUNT(*) FROM "Servicios") +
    (SELECT COUNT(*) FROM "Sucursales") +
    (SELECT COUNT(*) FROM "Usuarios") +
    (SELECT COUNT(*) FROM "Empleados") +
    (SELECT COUNT(*) FROM "Clientes") +
    (SELECT COUNT(*) FROM "Citas") +
    (SELECT COUNT(*) FROM "DetalleCitas") +
    (SELECT COUNT(*) FROM "Proveedores") +
    (SELECT COUNT(*) FROM "Productos") +
    (SELECT COUNT(*) FROM "Ventas") +
    (SELECT COUNT(*) FROM "DetallesVenta") +
    (SELECT COUNT(*) FROM "Pagos") +
    (SELECT COUNT(*) FROM "MovimientosInventario") AS total_registros;

-- Resultado esperado en total_registros: 1000000
--
-- Distribución:
--   Categorias              100
--   Servicios             2.000
--   Sucursales            1.800
--   Usuarios                100
--   Empleados             1.000
--   Clientes             80.000
--   Citas               150.000
--   DetalleCitas        265.000
--   Proveedores             500
--   Productos             5.000
--   Ventas              150.000
--   DetallesVenta       174.200
--   Pagos               100.000
--   MovimientosInventario 70.300
--   ─────────────────────────────
--   TOTAL             1.000.000
