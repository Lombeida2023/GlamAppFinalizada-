using GlamApp.Data;
using GlamApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Services;

public class SeederService
{
    private readonly AppDbContext _context;

    public SeederService(AppDbContext context) => _context = context;

    public async Task<string> SembrarAsync()
    {
        _context.ChangeTracker.AutoDetectChangesEnabled = false;
        var rng = new Random();

        // ── FASE 1: 500.000 registros (segundo parcial) ─────────────────────────

        if (!await _context.Clientes.IgnoreQueryFilters().AnyAsync())
        {
            // 1. Categorias: 100
            (string Nombre, string Desc)[] catData =
            [
                ("Cortes de Cabello",             "Cortes modernos y clásicos para todo tipo de cabello y ocasión"),
                ("Coloración Profesional",         "Coloración con técnicas de última generación y productos sin daño"),
                ("Tratamientos Capilares",         "Recuperación y nutrición intensiva del cabello dañado o maltratado"),
                ("Peinados y Recogidos",           "Peinados elegantes para bodas, graduaciones y todo tipo de eventos"),
                ("Manicure",                       "Cuidado y embellecimiento profesional de manos y uñas"),
                ("Pedicure",                       "Tratamiento completo de belleza y bienestar para los pies"),
                ("Maquillaje Artístico",           "Maquillaje profesional para resaltar la belleza natural de cada cliente"),
                ("Depilación",                     "Técnicas de depilación suaves, efectivas y duraderas para todo el cuerpo"),
                ("Spa Facial",                     "Tratamientos faciales rejuvenecedores con tecnología avanzada"),
                ("Cejas y Pestañas",               "Diseño, cuidado y embellecimiento especializado de cejas y pestañas"),
                ("Masajes Relajantes",             "Masajes profesionales para aliviar tensión muscular y estrés acumulado"),
                ("Nutrición Capilar",              "Tratamientos nutritivos para restablecer la salud y el brillo del cabello"),
                ("Extensiones de Cabello",         "Extensiones naturales y sintéticas para mayor volumen y longitud"),
                ("Uñas Acrílicas",                 "Aplicación profesional de uñas acrílicas de larga duración y diseño"),
                ("Estética Facial",                "Procedimientos estéticos para mejorar y mantener la salud de la piel"),
                ("Bronceado",                      "Bronceado sin sol con resultados naturales, uniformes y sin manchas"),
                ("Lifting Capilar",                "Técnica de lifting para dar cuerpo, movimiento y vida al cabello"),
                ("Keratina",                       "Tratamiento de keratina para alisar, nutrir y aportar brillo al cabello"),
                ("Alisados Permanentes",           "Alisado permanente con técnicas avanzadas para cabello liso de larga duración"),
                ("Permanentes Rizadas",            "Permanente para crear rizos definidos y naturales de larga duración"),
                ("Tratamientos Anti-edad",         "Tratamientos especializados para reducir visiblemente los signos del envejecimiento"),
                ("Hidratación Profunda",           "Hidratación intensiva para cabello y piel seca, deshidratada o dañada"),
                ("Exfoliación Corporal",           "Exfoliación profesional para eliminar células muertas y suavizar la piel"),
                ("Aromaterapia",                   "Terapia con aceites esenciales para el bienestar físico y mental"),
                ("Reflexología",                   "Masaje de puntos reflejos en pies y manos para equilibrar el organismo"),
                ("Tratamiento Capilar Intensivo",  "Reconstrucción intensiva con activos profesionales para cabello muy dañado"),
                ("Corte Masculino",                "Cortes masculinos modernos: fade, degradado, texturizado y clásico formal"),
                ("Barba y Bigote",                 "Diseño, arreglo y cuidado profesional de barba y bigote con navaja y tijera"),
                ("Diseño de Imagen",               "Consultoría y transformación integral de imagen personal y estilo"),
                ("Maquillaje de Novia",            "Maquillaje nupcial de larga duración para el día más especial de tu vida"),
                ("Spa Capilar",                    "Experiencia de spa completa enfocada en la salud y belleza del cabello"),
                ("Color Fantasía",                 "Coloraciones vibrantes y creativas en tonos fantasía de última tendencia"),
                ("Mechas Californianas",           "Mechas degradadas en tono californiano para un look natural y luminoso"),
                ("Balayage",                       "Técnica de pintura a mano para un efecto de color natural y dimensional"),
                ("Tinte Personalizado",            "Formulación de color personalizada adaptada al tono y necesidad de cada cliente"),
                ("Gloss Capilar",                  "Tratamiento de gloss para aportar brillo intenso, suavidad y vitalidad al cabello"),
                ("Masaje Sueco",                   "Masaje sueco clásico para relajación muscular profunda y bienestar general"),
                ("Masaje Shiatsu",                 "Masaje japonés de presión en puntos energéticos para equilibrar el cuerpo"),
                ("Depilación Láser",               "Depilación con tecnología láser para resultados permanentes y sin dolor"),
                ("Microblading",                   "Técnica de micropigmentación para cejas perfectas de aspecto completamente natural"),
                ("Laminado de Cejas",              "Proceso de laminado para ordenar, fijar y realzar las cejas de forma natural"),
                ("Lifting de Pestañas",            "Lifting para curvar y realzar las pestañas naturales sin necesidad de extensiones"),
                ("Extensiones Pestañas",           "Aplicación de extensiones de pestañas para mayor volumen, largo y curvatura"),
                ("Ondas Naturales",                "Técnicas de ondulación para crear ondas naturales, definidas y con movimiento"),
                ("Botox Capilar",                  "Tratamiento de botox capilar para rellenar la fibra, suavizar y dar brillo"),
                ("Spa de Manos",                   "Tratamiento spa completo para manos: exfoliación, hidratación y manicure"),
                ("Spa de Pies",                    "Tratamiento spa completo para pies: baño, exfoliación, hidratación y pedicure"),
                ("Nail Art Profesional",           "Diseño artístico profesional en uñas con técnicas decorativas de vanguardia"),
                ("Uñas de Gel",                    "Aplicación de uñas de gel para mayor resistencia, brillo y durabilidad"),
                ("Trenzas Africanas",              "Trenzas africanas y box braids realizadas por especialistas en esta técnica"),
            ];

            var categorias = Enumerable.Range(0, 100).Select(i =>
            {
                var cat = catData[i % catData.Length];
                return new Categoria
                {
                    Nombre = cat.Nombre,
                    Descripcion = cat.Desc,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(30, 730)),
                    FechaActualizacion = DateTime.UtcNow
                };
            }).ToList();

            await _context.Categorias.AddRangeAsync(categorias);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            var catIds = await _context.Categorias.IgnoreQueryFilters().Select(c => c.Id).ToListAsync();

            // 2. Servicios: 2000
            string[] baseServicio =
            [
                "Corte Dama Clásico", "Corte Dama Moderno", "Corte Caballero Clásico",
                "Corte Caballero Fade", "Corte Infantil", "Corte Degradado Bajo",
                "Corte Degradado Alto", "Corte Bob Asimétrico", "Corte Pixie Cut",
                "Corte en Capas Largas", "Corte Midi Waves", "Tinte Permanente Full",
                "Tinte Semi-permanente", "Tinte Raíz Solamente", "Balayage Natural",
                "Balayage Californiano", "Mechas Rubias Clásicas", "Mechas Inversas",
                "Decoloración Completa", "Decoloración Parcial", "Rayitos Tradicionales",
                "Ombré Suave", "Color Fantasía Azul", "Color Fantasía Rosa",
                "Color Fantasía Morado", "Tonalizante Sin Amoniaco", "Gloss Color Brillante",
                "Keratina Brasileña", "Keratina Express", "Alisado Permanente",
                "Permanente Rizada Suave", "Permanente Rizada Fuerte", "Botox Capilar",
                "Hidratación Profunda 1h", "Mascarilla Nutritiva", "Tratamiento de Argán",
                "Tratamiento de Caviar", "Mascarilla Proteínica", "Spa Capilar Completo",
                "Manicure Clásico", "Manicure Semipermanente", "Manicure Spa Completo",
                "Uñas Acrílicas Completas", "Uñas de Gel Completas", "Nail Art Básico",
                "Nail Art Detallado", "Pedicure Clásico", "Pedicure Spa Deluxe",
                "Pedicure Semipermanente", "Pedicure Express 30min",
                "Maquillaje Social Día", "Maquillaje Social Noche", "Maquillaje de Novia",
                "Maquillaje Artístico", "Maquillaje Fantasía", "Maquillaje Fotografía",
                "Depilación Piernas Completas", "Depilación Media Pierna",
                "Depilación Axilas", "Depilación Facial Completa",
                "Depilación Labio Superior", "Depilación Bikini Clásico",
                "Depilación Brasileña Completa", "Limpieza Facial Profunda",
                "Hidratación Facial Intensiva", "Peeling Facial Suave",
                "Peeling Facial Químico", "Masaje Relajante 60min",
                "Masaje Relajante 90min", "Masaje Descontracturante",
                "Masaje con Piedras Calientes", "Masaje con Aceites Esenciales",
                "Diseño de Cejas Hilo", "Diseño de Cejas Pinza",
                "Laminado de Cejas", "Tinte de Cejas", "Tinte de Pestañas",
                "Lifting de Pestañas Natural", "Extensiones Pestañas 1a1",
                "Extensiones Pestañas Volumen", "Extensiones Cabello Natural",
                "Extensiones Cabello Sintético", "Trenzas Africanas",
                "Peinado Evento Formal", "Recogido Clásico Elegante",
                "Recogido Moderno Desenfadado", "Semi-recogido con Ondas",
                "Spa Corporal Completo", "Exfoliación Corporal Café",
                "Exfoliación Corporal Sal del Mar", "Bronceado Sin Sol Spray",
                "Tratamiento Anti-celulitis", "Reflexología Podal",
                "Aromaterapia con Masaje", "Microblading Cejas",
                "Lifting Facial Sin Cirugía", "Tratamiento Antiedad Colágeno"
            ];
            string[] nivelServ = ["", "Premium", "Express", "Profesional", "Intensivo", "Deluxe", "VIP", "Especial", "Avanzado", "Básico"];
            string[] descServ =
            [
                "Servicio realizado con productos profesionales de primera calidad.",
                "Técnica especializada aplicada por estilistas certificados con años de experiencia.",
                "Tratamiento exclusivo diseñado para resultados visibles desde la primera sesión.",
                "Procedimiento con insumos importados y tecnología de última generación.",
                "Servicio personalizado adaptado a las necesidades específicas de cada cliente.",
                "Atención individualizada con diagnóstico previo y seguimiento posterior.",
                "Tratamiento premium con ingredientes activos de origen natural y orgánico.",
                "Procedimiento rápido y eficiente sin sacrificar la calidad del resultado."
            ];
            decimal[] precios = [12, 15, 18, 20, 22, 25, 28, 30, 35, 38, 40, 45, 48, 50, 55, 60, 65, 70, 75, 80, 90, 100, 110, 120, 130, 150];
            int[] duraciones = [15, 20, 30, 45, 60, 75, 90, 105, 120, 150, 180];

            await InsertarEnLotes(_context, Enumerable.Range(0, 2000).Select(_ =>
            {
                var base_ = baseServicio[rng.Next(baseServicio.Length)];
                var nivel = nivelServ[rng.Next(nivelServ.Length)];
                return new Servicio
                {
                    Nombre = nivel == "" ? base_ : $"{base_} {nivel}",
                    Descripcion = descServ[rng.Next(descServ.Length)],
                    Precio = precios[rng.Next(precios.Length)],
                    DuracionMinutos = duraciones[rng.Next(duraciones.Length)],
                    CategoriaId = catIds[rng.Next(catIds.Count)],
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(1, 365)),
                    FechaActualizacion = DateTime.UtcNow
                };
            }));

            // 3. Sucursales: 1800
            string[] prefSuc = ["GlamApp", "Salón", "Studio", "Estética", "Beauty", "Centro de Belleza", "Spa"];
            string[] sufSuc = ["Elegancia", "Glamour", "Chic", "Divino", "Sublime", "Esencia", "Exclusivo",
                               "Perfección", "Belleza Total", "Lounge", "VIP", "Prima", "Luxe", "Elite", "Prestige"];
            string[] calles =
            [
                "Av. Amazonas", "Calle Bolívar", "Av. República", "Calle Sucre",
                "Av. 6 de Diciembre", "Calle Colón", "Av. Patria", "Calle García Moreno",
                "Av. Shyris", "Calle Olmedo", "Av. Naciones Unidas", "Calle Espejo",
                "Av. Occidental", "Calle Flores", "Av. América", "Calle Rocafuerte",
                "Av. Gran Colombia", "Calle Montúfar", "Av. 10 de Agosto", "Calle Manabí"
            ];

            await InsertarEnLotes(_context, Enumerable.Range(0, 1800).Select(_ => new Sucursal
            {
                Nombre = $"{prefSuc[rng.Next(prefSuc.Length)]} {sufSuc[rng.Next(sufSuc.Length)]} {ObtenerCiudad(rng)}",
                Direccion = $"{calles[rng.Next(calles.Length)]} {rng.Next(100, 9999)} y {calles[rng.Next(calles.Length)]}",
                Telefono = $"0{rng.Next(2, 8)}{rng.Next(1000000, 9999999)}",
                Ciudad = ObtenerCiudad(rng),
                Activo = true,
                FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(1, 730)),
                FechaActualizacion = DateTime.UtcNow
            }));

            // 4. Usuarios: 100
            string[] nombresU =
            [
                "Valentina García", "Camila Rodríguez", "Isabella Martínez", "Sofía López",
                "Daniela González", "Gabriela Pérez", "Fernanda Sánchez", "Alejandra Torres",
                "Natalia Flores", "Mariana Rivera", "Sebastián Gómez", "Mateo Díaz",
                "Nicolás Morales", "Andrés Jiménez", "Felipe Reyes", "Santiago Cruz",
                "Diego Herrera", "Javier Medina", "Ricardo Vargas", "Eduardo Castillo"
            ];

            await InsertarEnLotes(_context, Enumerable.Range(0, 99).Select(i => new Usuario
            {
                NombreUsuario = $"user{i + 1:D3}",
                Contrasena = "admin123",
                Nombre = nombresU[rng.Next(nombresU.Length)],
                Activo = true,
                FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(1, 365)),
                FechaActualizacion = DateTime.UtcNow
            }).Append(new Usuario
            {
                NombreUsuario = "admin",
                Contrasena = "admin123",
                Nombre = "Administrador General",
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            }));

            // 5. Empleados: 1000
            string[] nombresEmpF =
            [
                "Valentina", "Camila", "Isabella", "Sofía", "Daniela", "Gabriela",
                "Fernanda", "Alejandra", "Natalia", "Mariana", "Andrea", "Carolina",
                "Paola", "Diana", "Mónica", "Patricia", "Sandra", "Verónica",
                "Lucía", "Rosa", "Elena", "Claudia", "Adriana", "Beatriz",
                "Cecilia", "Gloria", "Lorena", "Silvia", "Teresa", "Ximena",
                "Yolanda", "Zulema", "Rebeca", "Viviana", "Karla", "Liliana",
                "Mayra", "Nadia", "Olga", "Priscila"
            ];
            string[] nombresEmpM =
            [
                "Sebastián", "Mateo", "Nicolás", "Andrés", "Felipe", "Santiago",
                "Diego", "Javier", "Ricardo", "Eduardo", "Fernando", "Miguel",
                "Carlos", "Juan", "Luis", "Pedro", "Jorge", "Roberto",
                "Francisco", "Antonio", "Manuel", "David", "Daniel", "Pablo",
                "Sergio", "Raúl", "Ernesto", "Gustavo", "Héctor", "Ignacio"
            ];
            string[] apellidosEmp =
            [
                "García", "Rodríguez", "Martínez", "López", "González", "Pérez",
                "Sánchez", "Torres", "Flores", "Rivera", "Gómez", "Díaz",
                "Morales", "Jiménez", "Reyes", "Cruz", "Herrera", "Medina",
                "Vargas", "Castillo", "Romero", "Ortega", "Guerrero", "Navarro",
                "Ramos", "Ponce", "Vega", "Mendoza", "Espinoza", "Ríos",
                "Cabrera", "Delgado", "Fuentes", "Ibarra", "Lara", "Montes",
                "Núñez", "Ojeda", "Paredes", "Salinas", "Tapia", "Villacís",
                "Arévalo", "Benítez", "Cárdenas", "Durán", "Enríquez", "Figueroa"
            ];

            string[] todosNombresEmp = [.. nombresEmpF, .. nombresEmpM];

            await InsertarEnLotes(_context, Enumerable.Range(0, 1000).Select(i =>
            {
                var nombre = todosNombresEmp[rng.Next(todosNombresEmp.Length)];
                var ap1 = apellidosEmp[rng.Next(apellidosEmp.Length)];
                var ap2 = apellidosEmp[rng.Next(apellidosEmp.Length)];
                var nombreLimpio = Limpiar(nombre);
                return new Empleado
                {
                    Nombre = nombre,
                    Apellido = $"{ap1} {ap2}",
                    Especialidad = ObtenerEspecialidad(rng),
                    Telefono = $"0{rng.Next(9, 10)}{rng.Next(10000000, 99999999)}",
                    Email = $"{nombreLimpio}.{Limpiar(ap1)}{i}@glamapp.com",
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(1, 730)),
                    FechaActualizacion = DateTime.UtcNow
                };
            }));

            var empIds = await _context.Empleados.IgnoreQueryFilters().Select(e => e.Id).ToListAsync();

            // 6. Clientes: 80000
            string[] nombresCliF =
            [
                "Ana", "María", "Carmen", "Laura", "Sofía", "Isabella", "Valentina",
                "Gabriela", "Fernanda", "Alejandra", "Natalia", "Camila", "Daniela",
                "Paola", "Diana", "Mónica", "Patricia", "Sandra", "Verónica", "Lucía",
                "Rosa", "Elena", "Claudia", "Adriana", "Beatriz", "Cecilia", "Gloria",
                "Lorena", "Silvia", "Teresa", "Ximena", "Yolanda", "Zulema", "Rebeca",
                "Viviana", "Karla", "Liliana", "Mayra", "Nadia", "Olga", "Priscila",
                "Fabiola", "Hilda", "Irene", "Jimena", "Karina", "Lourdes", "Marcela",
                "Norma", "Paula", "Raquel", "Susana", "Tatiana", "Úrsula", "Wanda"
            ];
            string[] nombresCliM =
            [
                "Carlos", "Juan", "Luis", "Pedro", "Jorge", "Miguel", "Roberto",
                "Francisco", "Antonio", "Manuel", "Eduardo", "Ricardo", "Fernando",
                "Alejandro", "David", "Daniel", "Pablo", "Sergio", "Javier",
                "Raúl", "Ernesto", "Gustavo", "Héctor", "Ignacio", "Leonardo",
                "Marcos", "Oscar", "Arturo", "Enrique", "Gabriel", "Rodrigo",
                "Víctor", "Walter", "Xavier", "Yuri", "Abel", "Bruno", "César",
                "Diego", "Emilio", "Felipe", "Gerardo", "Hugo", "Iván", "José",
                "Kevin", "Lorenzo", "Mario", "Néstor", "Omar", "Patricio",
                "Renato", "Simón", "Tobías", "Ulises", "Valentín", "William"
            ];
            string[] apellidosCli =
            [
                "García", "Rodríguez", "Martínez", "López", "González", "Pérez",
                "Sánchez", "Torres", "Flores", "Rivera", "Gómez", "Díaz",
                "Morales", "Jiménez", "Reyes", "Cruz", "Herrera", "Medina",
                "Vargas", "Castillo", "Romero", "Ortega", "Guerrero", "Navarro",
                "Ramos", "Ponce", "Vega", "Mendoza", "Espinoza", "Ríos",
                "Cabrera", "Delgado", "Fuentes", "Ibarra", "Lara", "Montes",
                "Núñez", "Ojeda", "Paredes", "Quiñones", "Salinas", "Tapia",
                "Ulloa", "Villacís", "Arévalo", "Benítez", "Cárdenas", "Durán",
                "Enríquez", "Figueroa", "Guerrero", "Hidalgo", "Izquierdo", "Jaramillo",
                "Luzuriaga", "Maldonado", "Naranjo", "Ochoa", "Proaño", "Quilumba",
                "Reinoso", "Serrano", "Tigrero", "Uquillas", "Valarezo", "Yépez",
                "Zambrano", "Andrade", "Bravo", "Córdova", "Dávila", "Escobar",
                "Freire", "Guamán", "Haro", "Intriago", "Játiva", "Lema",
                "Morocho", "Noboa", "Ordóñez", "Pilco", "Riofrío", "Sigcho",
                "Toapanta", "Urgiles", "Vintimilla", "Ávila", "Burbano", "Caisabanda"
            ];
            string[] todosNombresCli = [.. nombresCliF, .. nombresCliM];

            await InsertarEnLotes(_context, Enumerable.Range(0, 80000).Select(i =>
            {
                var nombre = todosNombresCli[rng.Next(todosNombresCli.Length)];
                var ap1 = apellidosCli[rng.Next(apellidosCli.Length)];
                var ap2 = apellidosCli[rng.Next(apellidosCli.Length)];
                return new Cliente
                {
                    Nombre = nombre,
                    Apellido = $"{ap1} {ap2}",
                    Telefono = $"0{rng.Next(9, 10)}{rng.Next(10000000, 99999999)}",
                    Email = $"{Limpiar(nombre)}.{Limpiar(ap1)}{i}@email.com",
                    Activo = rng.Next(10) > 1,
                    FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(0, 1095)),
                    FechaActualizacion = DateTime.UtcNow
                };
            }));

            var cliIds = await _context.Clientes.IgnoreQueryFilters().Select(c => c.Id).ToListAsync();

            // 7. Citas: 150000
            string[] estadosCita = ["Pendiente", "Confirmada", "Completada", "Cancelada"];
            int[] pesosCita = [10, 20, 60, 10];
            string[] observaciones =
            [
                "Cliente frecuente, aplicar descuento del 10%.",
                "Alergia a productos con amoniaco, usar alternativas.",
                "Prefiere atención en cabina privada.",
                "Primera visita, realizar diagnóstico capilar previo.",
                "Solicita exclusivamente productos veganos y sin parabenos.",
                "Cliente VIP, atención prioritaria y personalizada.",
                "Traer productos propios para el tratamiento.",
                "Requiere silla especial por condición física.",
                "Pago anticipado realizado mediante transferencia.",
                "Referida por cliente anterior, aplicar beneficio de bienvenida.",
                "", "", "", "", "", "", ""
            ];

            await InsertarEnLotes(_context, Enumerable.Range(0, 150000).Select(_ => new Cita
            {
                ClienteId = cliIds[rng.Next(cliIds.Count)],
                EmpleadoId = empIds[rng.Next(empIds.Count)],
                FechaCita = DateTime.UtcNow.AddDays(-rng.Next(0, 730))
                                .AddHours(rng.Next(8, 19))
                                .AddMinutes(rng.Next(0, 4) * 15),
                Estado = ObtenerEstadoPonderado(rng, estadosCita, pesosCita),
                Total = Math.Round((decimal)(rng.NextDouble() * 150 + 15), 2),
                Observaciones = observaciones[rng.Next(observaciones.Length)],
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            }));

        }

        // IDs necesarios para DetalleCitas (se cargan siempre, incluso cuando Fase 1 se omite)
        var servIds = await _context.Servicios.IgnoreQueryFilters().Select(s => s.Id).ToListAsync();
        var citaIds = await _context.Citas.IgnoreQueryFilters().Select(c => c.Id).ToListAsync();

        // 8. DetalleCitas: 265000 — guard independiente; borra y rehace si está incompleto
        if (await _context.DetalleCitas.IgnoreQueryFilters().CountAsync() < 265000)
        {
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"DetalleCitas\"");
            _context.ChangeTracker.Clear();

            decimal[] preciosDetalle = [12, 15, 18, 20, 22, 25, 28, 30, 35, 38, 40, 45, 50, 55, 60, 70, 80, 90, 100, 120, 150];
            var detalles = new List<DetalleCita>();
            int totalDetalles = 0;
            for (int i = 0; i < citaIds.Count && totalDetalles < 265000; i++)
            {
                int restantes = 265000 - totalDetalles;
                int citasRestantes = citaIds.Count - i;
                int cantidad = restantes > citasRestantes ? 2 : 1;

                for (int j = 0; j < cantidad && totalDetalles < 265000; j++)
                {
                    detalles.Add(new DetalleCita
                    {
                        CitaId = citaIds[i],
                        ServicioId = servIds[rng.Next(servIds.Count)],
                        PrecioUnitario = preciosDetalle[rng.Next(preciosDetalle.Length)],
                        Activo = true,
                        FechaCreacion = DateTime.UtcNow,
                        FechaActualizacion = DateTime.UtcNow
                    });
                    totalDetalles++;
                }
                if (detalles.Count >= 1000)
                {
                    await _context.DetalleCitas.AddRangeAsync(detalles);
                    await _context.SaveChangesAsync();
                    _context.ChangeTracker.Clear();
                    detalles.Clear();
                }
            }
            if (detalles.Count > 0)
            {
                await _context.DetalleCitas.AddRangeAsync(detalles);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear();
            }
        }

        // ── FASE 2: 500.000 registros adicionales (tercer parcial) ──────────────
        // Cada tabla tiene su propio guard para permitir reanudar si se interrumpe.

        var sucIds = await _context.Sucursales.IgnoreQueryFilters().Select(s => s.Id).ToListAsync();
        var catIds2 = await _context.Categorias.IgnoreQueryFilters().Select(c => c.Id).ToListAsync();

        // 9. Proveedores: 500
        if (!await _context.Proveedores.IgnoreQueryFilters().AnyAsync())
        {
            string[] prefProv = ["Distribuidora", "Importadora", "Comercial", "Suministros", "Inversiones", "Grupo", "Industrias", "Corporación"];
            string[] sufProv = ["Belleza Total", "Glamour Pro", "Estética Profesional", "Beauty Supply", "Cosméticos Elite",
                                "Salón Plus", "Hair World", "Spa Solutions", "Pro Cosméticos", "Dermacenter",
                                "Hairtech", "Nail Supply", "Beauty Line", "Estilo Natural", "Profesional Plus"];
            string[] ciudadesProv = ["Quito", "Guayaquil", "Cuenca", "Ambato", "Loja", "Manta", "Riobamba", "Ibarra"];

            await InsertarEnLotes(_context, Enumerable.Range(0, 500).Select(i => new Proveedor
            {
                Nombre = $"{prefProv[rng.Next(prefProv.Length)]} {sufProv[rng.Next(sufProv.Length)]}",
                RUC = $"{rng.Next(1000000000, 1999999999)}001",
                Email = $"proveedor{i + 1}@suministros.com",
                Telefono = $"0{rng.Next(2, 8)}{rng.Next(1000000, 9999999)}",
                Direccion = $"Calle Principal {rng.Next(100, 999)}, {ciudadesProv[rng.Next(ciudadesProv.Length)]}",
                Activo = true,
                FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(30, 1095)),
                FechaActualizacion = DateTime.UtcNow
            }));
        }

        var provIds = await _context.Proveedores.IgnoreQueryFilters().Select(p => p.Id).ToListAsync();

        // 10. Productos: 5000
        if (!await _context.Productos.IgnoreQueryFilters().AnyAsync())
        {
            string[] baseProducto =
            [
                "Tinte Profesional", "Shampoo Hidratante", "Shampoo Reparador", "Acondicionador Nutritivo",
                "Mascarilla Capilar", "Crema de Peinar", "Keratina Brasileña", "Botox Capilar",
                "Aceite de Argán", "Aceite de Coco", "Gel Fijador Fuerte", "Gel Fijador Suave",
                "Laca para Cabello", "Espuma Voluminizadora", "Sérum Capilar", "Agua Oxigenada Vol 20",
                "Agua Oxigenada Vol 30", "Agua Oxigenada Vol 40", "Polvo Decolorante", "Tóner Capilar",
                "Esmalte de Uñas", "Base para Uñas", "Top Coat", "Quitaesmalte Acetona",
                "Crema Exfoliante Facial", "Crema Hidratante Facial", "Limpiador Facial",
                "Cera Depilatoria Fría", "Cera Depilatoria Caliente", "Tiras Depiladoras",
                "Base de Maquillaje", "Polvo Compacto", "Rubor Rosado", "Rubor Durazno",
                "Sombra de Ojos Ahumada", "Sombra de Ojos Natural", "Máscara de Pestañas",
                "Delineador Líquido", "Labial Mate", "Labial Gloss", "Removedor de Maquillaje",
                "Crema Corporal", "Exfoliante Corporal de Café", "Exfoliante de Sal Marina",
                "Aceite Bronceador", "Bloqueador Solar SPF 50", "Crema Anticelulitis",
                "Gel Aloe Vera", "Mascarilla Facial de Barro", "Sérum Vitamina C"
            ];
            string[] nivelesProd = ["", "Profesional", "Premium", "Intensivo", "Express", "Natural", "Orgánico", "Gold"];
            string[] unidades = ["mL", "g", "L", "kg", "unidad", "par"];
            decimal[] preciosVenta = [5, 8, 10, 12, 15, 18, 20, 25, 28, 30, 35, 40, 45, 50, 55, 60, 70, 80, 90, 100];
            decimal[] preciosCompra = [2.5m, 4, 5, 6, 7.5m, 9, 10, 12.5m, 14, 15, 17.5m, 20, 22.5m, 25, 27.5m, 30, 35, 40, 45, 50];

            await InsertarEnLotes(_context, Enumerable.Range(0, 5000).Select(i =>
            {
                var baseNom = baseProducto[rng.Next(baseProducto.Length)];
                var nivel = nivelesProd[rng.Next(nivelesProd.Length)];
                var idx = rng.Next(preciosVenta.Length);
                return new Producto
                {
                    Nombre = nivel == "" ? baseNom : $"{baseNom} {nivel}",
                    Codigo = $"GLAM-{i + 1:D5}",
                    Descripcion = $"Producto profesional para uso en salón de belleza. Presentación en {unidades[rng.Next(unidades.Length)]}.",
                    PrecioVenta = preciosVenta[idx],
                    PrecioCompra = preciosCompra[idx],
                    Stock = rng.Next(0, 500),
                    StockMinimo = rng.Next(5, 20),
                    CategoriaId = catIds2[rng.Next(catIds2.Count)],
                    ProveedorId = provIds[rng.Next(provIds.Count)],
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(1, 730)),
                    FechaActualizacion = DateTime.UtcNow
                };
            }));
        }

        var prodIds = await _context.Productos.IgnoreQueryFilters().Select(p => p.Id).ToListAsync();

        // 11. Ventas: 150000
        if (!await _context.Ventas.AnyAsync())
        {
            var citaIdsVentas = await _context.Citas.IgnoreQueryFilters()
                .OrderBy(c => c.Id)
                .Select(c => new { c.Id, c.Total, c.FechaCita })
                .ToListAsync();

            string[] estadosVenta = ["Pendiente", "Confirmada", "Anulada", "Cancelada"];
            int[] pesosVenta = [15, 65, 10, 10];

            await InsertarEnLotes(_context, citaIdsVentas.Select(c =>
            {
                var estado = ObtenerEstadoPonderado(rng, estadosVenta, pesosVenta);
                return new Venta
                {
                    CitaId = c.Id,
                    UsuarioId = "seeder",
                    SucursalId = sucIds[rng.Next(sucIds.Count)],
                    Subtotal = c.Total,
                    Total = c.Total,
                    Estado = estado,
                    FechaVenta = c.FechaCita,
                    FechaCreacion = DateTime.UtcNow,
                    FechaActualizacion = DateTime.UtcNow
                };
            }));
        }

        var ventaIds = await _context.Ventas.OrderBy(v => v.Id).Select(v => v.Id).ToListAsync();

        // 12. DetalleVentas: 174200
        if (!await _context.DetallesVenta.AnyAsync())
        {
            decimal[] preciosProd = [5, 8, 10, 12, 15, 18, 20, 25, 28, 30, 35, 40, 45, 50];
            const int ventasConDosDetalles = 24200;
            var listaDetallesVenta = new List<DetalleVenta>(1000);

            for (int i = 0; i < ventaIds.Count; i++)
            {
                int cantidad = i < ventasConDosDetalles ? 2 : 1;
                for (int j = 0; j < cantidad; j++)
                {
                    var precio = preciosProd[rng.Next(preciosProd.Length)];
                    var cant = rng.Next(1, 4);
                    listaDetallesVenta.Add(new DetalleVenta
                    {
                        VentaId = ventaIds[i],
                        ProductoId = prodIds[rng.Next(prodIds.Count)],
                        Cantidad = cant,
                        PrecioUnitario = precio,
                        Subtotal = precio * cant,
                        FechaCreacion = DateTime.UtcNow
                    });
                }

                if (listaDetallesVenta.Count >= 1000)
                {
                    await _context.DetallesVenta.AddRangeAsync(listaDetallesVenta);
                    await _context.SaveChangesAsync();
                    _context.ChangeTracker.Clear();
                    listaDetallesVenta.Clear();
                }
            }
            if (listaDetallesVenta.Count > 0)
            {
                await _context.DetallesVenta.AddRangeAsync(listaDetallesVenta);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear();
            }
        }

        // 13. Pagos: 100000
        if (!await _context.Pagos.AnyAsync())
        {
            string[] proveedoresPago = ["PayPal", "PayPhone"];
            string[] estadosPago = ["Aprobado", "Pendiente", "Cancelado", "Fallido", "Expirado"];
            int[] pesosPago = [70, 10, 10, 7, 3];
            string[] mensajesPago =
            [
                "Transacción aprobada exitosamente.", "Pago procesado correctamente.",
                "Transacción pendiente de confirmación.", "Pago en proceso de verificación.",
                "Transacción cancelada por el usuario.", "Pago cancelado antes de completarse.",
                "Error en la pasarela de pago.", "Fondos insuficientes en la cuenta.",
                "Transacción expirada por tiempo límite.", "Sesión de pago caducada."
            ];

            var ventasPago = ventaIds.Take(100000).ToList();
            await InsertarEnLotes(_context, ventasPago.Select((vid, i) =>
            {
                var estado = ObtenerEstadoPonderado(rng, estadosPago, pesosPago);
                var proveedor = proveedoresPago[i % 2];
                var fechaCreacion = DateTime.UtcNow.AddDays(-rng.Next(0, 730));
                return new Pago
                {
                    VentaId = vid,
                    ProveedorPago = proveedor,
                    IdentificadorExterno = $"{proveedor.ToUpper()}-{Guid.NewGuid().ToString("N")[..16].ToUpper()}",
                    Monto = Math.Round((decimal)(rng.NextDouble() * 150 + 15), 2),
                    Moneda = "USD",
                    Estado = estado,
                    MensajeRespuesta = mensajesPago[rng.Next(mensajesPago.Length)],
                    IntentosVerificacion = rng.Next(1, 4),
                    FechaCreacion = fechaCreacion,
                    FechaConfirmacion = estado == "Aprobado" ? fechaCreacion.AddMinutes(rng.Next(1, 30)) : null
                };
            }));
        }

        // 14. MovimientosInventario: 70300
        if (!await _context.MovimientosInventario.AnyAsync())
        {
            string[] tiposMovimiento = ["Entrada", "Salida", "Ajuste", "Devolucion", "Transferencia"];
            int[] pesosTipo = [30, 40, 15, 10, 5];
            string[] observacionesMov =
            [
                "Recepción de mercadería del proveedor.", "Venta confirmada al cliente.",
                "Ajuste de inventario por conteo físico.", "Devolución aprobada por cliente.",
                "Transferencia entre sucursales.", "Stock corregido por diferencia de inventario.",
                "Entrada por compra directa.", "Salida por uso en servicio de salon.",
                "Movimiento registrado automáticamente.", "Ajuste autorizado por administrador."
            ];

            var movimientos = new List<MovimientoInventario>(1000);
            for (int i = 0; i < 70300; i++)
            {
                var tipo = ObtenerEstadoPonderado(rng, tiposMovimiento, pesosTipo);
                var cantidad = rng.Next(1, 50);
                var stockAnterior = rng.Next(0, 500);
                movimientos.Add(new MovimientoInventario
                {
                    ProductoId = prodIds[rng.Next(prodIds.Count)],
                    SucursalId = sucIds[rng.Next(sucIds.Count)],
                    TipoMovimiento = tipo,
                    Cantidad = cantidad,
                    StockAnterior = stockAnterior,
                    StockPosterior = tipo == "Salida" || tipo == "Transferencia"
                        ? Math.Max(0, stockAnterior - cantidad)
                        : stockAnterior + cantidad,
                    Referencia = tipo == "Salida" ? $"Venta-{rng.Next(1, 150000)}" :
                                 tipo == "Entrada" ? $"Compra-{rng.Next(1, 50000)}" :
                                 $"Manual-{rng.Next(1, 9999)}",
                    UsuarioId = "seeder",
                    Observacion = observacionesMov[rng.Next(observacionesMov.Length)],
                    FechaMovimiento = DateTime.UtcNow.AddDays(-rng.Next(0, 730))
                });

                if (movimientos.Count >= 1000)
                {
                    await _context.MovimientosInventario.AddRangeAsync(movimientos);
                    await _context.SaveChangesAsync();
                    _context.ChangeTracker.Clear();
                    movimientos.Clear();
                }
            }
            if (movimientos.Count > 0)
            {
                await _context.MovimientosInventario.AddRangeAsync(movimientos);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear();
            }
        }

        _context.ChangeTracker.AutoDetectChangesEnabled = true;
        return "1.000.000 registros generados exitosamente.";
    }

    private static string Limpiar(string s) =>
        s.ToLower()
         .Replace("á", "a").Replace("é", "e").Replace("í", "i")
         .Replace("ó", "o").Replace("ú", "u").Replace("ü", "u")
         .Replace("ñ", "n").Replace(" ", ".");

    private static async Task InsertarEnLotes<T>(AppDbContext ctx, IEnumerable<T> items) where T : class
    {
        var lote = new List<T>();
        foreach (var item in items)
        {
            lote.Add(item);
            if (lote.Count >= 1000)
            {
                await ctx.Set<T>().AddRangeAsync(lote);
                await ctx.SaveChangesAsync();
                ctx.ChangeTracker.Clear();
                lote.Clear();
            }
        }
        if (lote.Count > 0)
        {
            await ctx.Set<T>().AddRangeAsync(lote);
            await ctx.SaveChangesAsync();
            ctx.ChangeTracker.Clear();
        }
    }

    private static string ObtenerCiudad(Random rng)
    {
        string[] ciudades =
        [
            "Quito", "Guayaquil", "Cuenca", "Ambato", "Loja", "Manta",
            "Riobamba", "Ibarra", "Latacunga", "Esmeraldas", "Portoviejo",
            "Machala", "Santo Domingo", "Babahoyo", "Milagro", "Salinas"
        ];
        return ciudades[rng.Next(ciudades.Length)];
    }

    private static string ObtenerEspecialidad(Random rng)
    {
        string[] especialidades =
        [
            "Colorimetría Avanzada", "Corte y Estilismo", "Peinados y Recogidos",
            "Maquillaje Profesional", "Manicure y Pedicure", "Tratamientos Capilares",
            "Depilación y Estética", "Estética Facial", "Extensiones Capilares",
            "Cejas y Pestañas", "Masajes Terapéuticos", "Nail Art",
            "Keratina y Alisados", "Coloración Fantasía", "Spa Corporal"
        ];
        return especialidades[rng.Next(especialidades.Length)];
    }

    private static string ObtenerEstadoPonderado(Random rng, string[] estados, int[] pesos)
    {
        int total = pesos.Sum();
        int valor = rng.Next(total);
        int acumulado = 0;
        for (int i = 0; i < estados.Length; i++)
        {
            acumulado += pesos[i];
            if (valor < acumulado) return estados[i];
        }
        return estados[0];
    }
}
