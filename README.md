 # GlamApp — Sistema de Gestión para Salón de Belleza
                                          
  Aplicación web multiplataforma desarrollada con ASP.NET Core MVC, Entity Framework Core y PostgreSQL, diseñada para gestionar 
  las operaciones completas de un salón de belleza con soporte para 1.000.000 de registros, autenticación avanzada, pasarelas de
   pago, inteligencia artificial local y despliegue con Docker Swarm.                                                           
                                                                                                                                
  ## Tecnologías                                                                                                              

  | Componente | Tecnología |
  |---|---|
  | Backend | ASP.NET Core MVC (.NET 10) |
  | ORM | Entity Framework Core |
  | Base de datos | PostgreSQL 16 |
  | Interfaz | Razor Views + Bootstrap 5 |
  | Autenticación | ASP.NET Core Identity + Google OAuth + MFA |
  | Iconos | Font Awesome 6 |
  | Reportes | Rotativa (PDF) |
  | Pagos | PayPhone API + PayPal Sandbox |
  | IA local | Ollama (qwen2.5:0.5b) |
  | Contenedores | Docker + Docker Swarm |

  ## Arquitectura del proyecto

  
  GlamApp/
  ├── Models/                → Entidades del dominio
  │   └── Ia/                → Modelos para integración con Ollama
  ├── Data/                  → AppDbContext (IdentityDbContext)
  ├── Controllers/           → Controladores MVC y API
  ├── Views/                 → Interfaces Razor
  ├── Services/              → Servicios de negocio
  │   ├── Interfaces/        → 7 interfaces de servicio
  │   └── Payments/          → Pasarelas PayPhone y PayPal
  ├── Settings/              → Clases de configuración
  ├── ViewModels/            → Datos preparados para vistas
  ├── Migrations/            → Historial de cambios de BD
  ├── Areas/Identity/        → Páginas de autenticación
  ├── Program.cs             → Configuración y arranque
  ├── Dockerfile             → Imagen Docker
  └── appsettings.json       → Configuración general

  ## Tablas de la base de datos

  | Tabla | Registros |
  |---|---|
  | Categorias | 10 |
  | Servicios | 50 |
  | Sucursales | 10 |
  | Empleados | 100 |
  | Clientes | 1.000 |
  | Citas | 5.000 |
  | DetalleCitas | 10.000 |
  | Proveedores | 50 |
  | Productos | 200 |
  | Ventas | 500.000 |
  | DetallesVenta | 500.000 |
  | Pagos | 500.000 |
  | MovimientosInventario | 500.000 |
  | **Total** | **~1.000.000** |

  ## Requisitos previos

  - .NET 10 SDK
  - PostgreSQL 16+
  - Git
  - Docker (opcional, para despliegue con Swarm)
  - Ollama (opcional, para el Asistente IA)

  ## Instalación y ejecución local

  ### 1. Clonar el repositorio

  ```bash
  git clone https://github.com/Lombeida2023/GlamAppFinalizada-.git
  cd GlamAppFinalizada-

  2. Configurar la base de datos

  Editar appsettings.json:

  {
    "ConnectionStrings": {
      "DefaultConnection": "Host=localhost;Database=glamapp;Username=postgres;Password=TU_PASSWORD"
    }
  }

  3. Aplicar migraciones

  dotnet ef database update

  4. Ejecutar la aplicación

  dotnet run

  5. Registrar usuario y cargar datos

  1. Abrir https://localhost:7056
  2. Registrarse y crear una cuenta
  3. Iniciar sesión
  4. Ir a Resetear y regenerar datos
  5. Esperar mientras se generan los registros

  Despliegue con Docker Swarm

  1. Construir la imagen

  docker build -t glamapp:latest .

  2. Inicializar el Swarm

  docker swarm init

  3. Descargar el modelo de IA

  docker run --rm -v ollama_data:/root/.ollama ollama/ollama pull qwen2.5:0.5b

  4. Desplegar el stack

  docker stack deploy -c docker-stack.yml glamapp

  5. Verificar los servicios

  docker service ls

  La aplicación estará disponible en http://localhost:8081.

  Módulos CRUD

  ┌─────────────┬───────────────────────────┬────────────┬────────────────────┐
  │   Módulo    │          Filtro           │ Paginación │ Eliminación lógica │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Categorías  │ Nombre                    │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Servicios   │ Nombre / Categoría        │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Clientes    │ Nombre / Apellido / Email │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Empleados   │ Nombre / Especialidad     │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Citas       │ Estado / Fecha            │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Sucursales  │ Nombre / Ciudad           │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Proveedores │ Nombre / RUC              │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Productos   │ Nombre / Categoría        │ ✅ 20/pág  │ ✅                 │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Ventas      │ Fecha / Estado            │ ✅ 20/pág  │ —                  │
  ├─────────────┼───────────────────────────┼────────────┼────────────────────┤
  │ Pagos       │ Método / Estado           │ ✅ 20/pág  │ —                  │
  └─────────────┴───────────────────────────┴────────────┴────────────────────┘

  Autenticación y seguridad

  - Registro y login con ASP.NET Core Identity
  - Google OAuth — inicio de sesión con cuenta Google
  - Confirmación de email — vía Gmail SMTP
  - Recuperación de contraseña — enlace por correo
  - MFA — autenticación de dos factores con Google Authenticator (TOTP)
  - Lockout — bloqueo tras 5 intentos fallidos por 5 minutos
  - Roles — Admin, Supervisor, Operador, Auditor, Consulta, Cliente
  - Auditoría — registro de cada login (éxito, fallo, bloqueo)

  Pasarelas de pago

  - PayPhone — pago mediante API Link
  - PayPal — pago Sandbox con redirección

  Asistente de Belleza (IA local)

  Integración con Ollama mediante el modelo qwen2.5:0.5b. Permite al usuario autenticado hacer preguntas en lenguaje natural
  sobre servicios, citas y recomendaciones del salón, y recibir respuestas generadas localmente sin depender de servicios
  externos.

  Endpoint: POST /api/ia/generar

  Servicios implementados

  ┌───────────────────┬──────────────────────────────────────────────┐
  │     Interfaz      │                Implementación                │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IAIService        │ AIService                                    │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IEmailService     │ EmailQueueService                            │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IInventoryService │ InventoryService                             │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IPaymentService   │ PaymentService                               │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IPaymentGateway   │ PayPhonePaymentGateway, PayPalPaymentGateway │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IAuditService     │ AuditService                                 │
  ├───────────────────┼──────────────────────────────────────────────┤
  │ IAccountService   │ AccountService                               │
  └───────────────────┴──────────────────────────────────────────────┘

  Autor

  aelombeida — https://github.com/Lombeida2023/GlamAppFinalizada-

  ---
