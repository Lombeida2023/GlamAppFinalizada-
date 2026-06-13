-- Verificación de 500.000 registros — GlamApp
-- Ejecutar en pgAdmin o psql

SELECT
  (SELECT COUNT(*) FROM "Categorias")   AS categorias,
  (SELECT COUNT(*) FROM "Servicios")    AS servicios,
  (SELECT COUNT(*) FROM "Sucursales")   AS sucursales,
  (SELECT COUNT(*) FROM "Usuarios")     AS usuarios,
  (SELECT COUNT(*) FROM "Empleados")    AS empleados,
  (SELECT COUNT(*) FROM "Clientes")     AS clientes,
  (SELECT COUNT(*) FROM "Citas")        AS citas,
  (SELECT COUNT(*) FROM "DetalleCitas") AS detalle_citas,
  (
    (SELECT COUNT(*) FROM "Categorias")   +
    (SELECT COUNT(*) FROM "Servicios")    +
    (SELECT COUNT(*) FROM "Sucursales")   +
    (SELECT COUNT(*) FROM "Usuarios")     +
    (SELECT COUNT(*) FROM "Empleados")    +
    (SELECT COUNT(*) FROM "Clientes")     +
    (SELECT COUNT(*) FROM "Citas")        +
    (SELECT COUNT(*) FROM "DetalleCitas")
  ) AS total_registros;
