# GlamApp — Sistema de Gestión para Salón de Belleza

Aplicación web multiplataforma desarrollada con **ASP.NET Core MVC**, **Entity Framework Core** y **PostgreSQL**, diseñada para gestionar las operaciones de un salón de belleza con soporte para 500.000 registros.

## Tecnologías

| Componente | Tecnología |
|-----------|-----------|
| Backend | ASP.NET Core MVC (.NET 10) |
| ORM | Entity Framework Core |
| Base de datos | PostgreSQL |
| Interfaz | Razor Views + Bootstrap 5 |
| Autenticación | ASP.NET Core Identity |
| Iconos | Font Awesome 6 |

## Arquitectura del proyecto

```
GlamApp/
├── Models/          → Entidades del dominio
├── Data/            → AppDbContext (IdentityDbContext)
├── Controllers/     → Controladores MVC
├── Views/           → Interfaces Razor
├── Services/        → SeederService (carga masiva)
├── ViewModels/      → Datos preparados para vistas
├── Migrations/      → Historial de cambios de BD
├── Areas/Identity/  → Páginas de autenticación
├── Program.cs       → Configuración y arranque
└── appsettings.json → Cadena de conexión
```

## Tablas de la base de datos

| Tabla | Registros |
|-------|-----------|
| Categorias | 100 |
| Servicios | 2.000 |
| Sucursales | 1.800 |
| Usuarios | 100 |
| Empleados | 1.000 |
| Clientes | 80.000 |
| Citas | 150.000 |
| DetalleCitas | 265.000 |
| **Total** | **500.000** |

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/)

## Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/Lombeida2023/GlamApp.git
cd GlamApp
```

### 2. Configurar la base de datos

Copiar el archivo de ejemplo y editar la cadena de conexión:

```bash
cp appsettings.example.json appsettings.json
```

Editar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=glamapp;Username=postgres;Password=TU_PASSWORD"
  }
}
```

### 3. Aplicar migraciones

```bash
dotnet ef database update
```

### 4. Ejecutar la aplicación

```bash
dotnet run
```

La aplicación estará disponible en `http://localhost:5055`.

### 5. Registrar usuario y cargar datos

1. Abrir `http://localhost:5055`
2. Hacer clic en **Registrarse** y crear una cuenta
3. Iniciar sesión
4. Hacer clic en **Resetear y regenerar datos** (botón rojo)
5. Esperar varios minutos mientras se generan los 500.000 registros

## Verificación de 500.000 registros

Ejecutar en pgAdmin o psql:

```sql
SELECT
  (SELECT COUNT(*) FROM "Categorias")   AS categorias,
  (SELECT COUNT(*) FROM "Servicios")    AS servicios,
  (SELECT COUNT(*) FROM "Sucursales")   AS sucursales,
  (SELECT COUNT(*) FROM "Usuarios")     AS usuarios,
  (SELECT COUNT(*) FROM "Empleados")    AS empleados,
  (SELECT COUNT(*) FROM "Clientes")     AS clientes,
  (SELECT COUNT(*) FROM "Citas")        AS citas,
  (SELECT COUNT(*) FROM "DetalleCitas") AS detalle_citas,
  (SELECT COUNT(*) FROM "Categorias") +
  (SELECT COUNT(*) FROM "Servicios")  +
  (SELECT COUNT(*) FROM "Sucursales") +
  (SELECT COUNT(*) FROM "Usuarios")   +
  (SELECT COUNT(*) FROM "Empleados")  +
  (SELECT COUNT(*) FROM "Clientes")   +
  (SELECT COUNT(*) FROM "Citas")      +
  (SELECT COUNT(*) FROM "DetalleCitas") AS total_registros;
```

**Resultado esperado:** `500000`

## Módulos CRUD

| Módulo | Filtro | Paginación | Eliminación lógica |
|--------|--------|------------|-------------------|
| Categorías | Nombre | ✅ 20/pág | ✅ |
| Servicios | Nombre / Categoría | ✅ 20/pág | ✅ |
| Clientes | Nombre / Apellido / Email | ✅ 20/pág | ✅ |
| Empleados | Nombre / Especialidad | ✅ 20/pág | ✅ |
| Citas | Estado / Fecha | ✅ 20/pág | ✅ |
| Sucursales | Nombre / Ciudad | ✅ 20/pág | ✅ |

## Ejemplo de paginación desde base de datos

```csharp
var query = _context.Clientes
    .AsNoTracking()
    .Where(c => c.Activo && c.Nombre.Contains(buscar))
    .OrderBy(c => c.Apellido);

var total = await query.CountAsync();
var items = await query
    .Skip((pagina - 1) * 20)
    .Take(20)
    .ToListAsync();
```

## Ejemplo de eliminación lógica

```csharp
cliente.Activo = false;
cliente.FechaEliminacion = DateTime.UtcNow;
await _context.SaveChangesAsync();
```

## Panel de administrador

El primer usuario registrado recibe automáticamente el rol **Admin** y tiene acceso al panel de administración (`/Dashboard`) con estadísticas en tiempo real.

## Autor

**aelombeida** — [github.com/Lombeida2023/GlamApp](https://github.com/Lombeida2023/GlamApp)
