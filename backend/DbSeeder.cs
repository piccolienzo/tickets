using Backend.Models;
using Backend.Repositories;

namespace Backend.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            IRepository<Workspace> workspaceRepo,
            IRepository<Project> projectRepo,
            IRepository<Developer> developerRepo,
            IRepository<FunctionalAnalyst> analystRepo,
            IRepository<Ticket> ticketRepo)
        {
            var workspaces = await workspaceRepo.GetAllAsync();
            if (workspaces.Any()) return; // La base de datos ya contiene datos, omitir

            // 1. Sembrar Espacios de Trabajo (Workspaces)
            var workspaceCobranzas = new Workspace { Nombre = "Cobranzas", Descripcion = "Espacio para la gestión de deudas, cobros, pasarelas de pago y conciliación." };
            var workspaceFacturacion = new Workspace { Nombre = "Facturación", Descripcion = "Espacio para facturación electrónica, notas de crédito e informes de impuestos." };
            var workspaceAdmin = new Workspace { Nombre = "Administración", Descripcion = "Plataforma de soporte administrativo interno e integraciones de backoffice." };

            await workspaceRepo.CreateAsync(workspaceCobranzas);
            await workspaceRepo.CreateAsync(workspaceFacturacion);
            await workspaceRepo.CreateAsync(workspaceAdmin);

            // 2. Sembrar Proyectos / Aplicaciones (Projects)
            var projCobranzasFront = new Project { Nombre = "Cobranzas Frontend", Tipo = "Microservicio Front", WorkspaceId = workspaceCobranzas.Id!, Descripcion = "Portal web de autogestión de pagos de clientes." };
            var projCobranzasBack = new Project { Nombre = "Cobranzas Core API", Tipo = "Microservicio Back", WorkspaceId = workspaceCobranzas.Id!, Descripcion = "Servicio backend REST para cobros masivos y APIs bancarias." };
            var projBillingEngine = new Project { Nombre = "Billing Engine", Tipo = "Monolito", WorkspaceId = workspaceFacturacion.Id!, Descripcion = "Motor de facturación mensual masiva por lotes." };
            var projDbTasks = new Project { Nombre = "DB Facturación Histórica", Tipo = "Base de Datos", WorkspaceId = workspaceFacturacion.Id!, Descripcion = "Tareas de bases de datos relacionales y ejecuciones de scripts SQL." };
            var projAdminPortal = new Project { Nombre = "Admin Portal Web", Tipo = "Monolito", WorkspaceId = workspaceAdmin.Id!, Descripcion = "Consola de administración interna de permisos y logs." };

            await projectRepo.CreateAsync(projCobranzasFront);
            await projectRepo.CreateAsync(projCobranzasBack);
            await projectRepo.CreateAsync(projBillingEngine);
            await projectRepo.CreateAsync(projDbTasks);
            await projectRepo.CreateAsync(projAdminPortal);

            // 3. Sembrar Analistas Funcionales (FunctionalAnalysts)
            var analystAna = new FunctionalAnalyst { Nombre = "Ana Martínez", Email = "ana.martinez@empresa.com" };
            var analystDiego = new FunctionalAnalyst { Nombre = "Diego Fernández", Email = "diego.fernandez@empresa.com" };
            var analystSofia = new FunctionalAnalyst { Nombre = "Sofía Castro", Email = "sofia.castro@empresa.com" };

            await analystRepo.CreateAsync(analystAna);
            await analystRepo.CreateAsync(analystDiego);
            await analystRepo.CreateAsync(analystSofia);

            // 4. Sembrar Desarrolladores (Developers)
            var devJuan = new Developer { Nombre = "Juan Pérez", Email = "juan.perez@empresa.com" };
            var devMaria = new Developer { Nombre = "María Rodríguez", Email = "maria.rodriguez@empresa.com" };
            var devCarlos = new Developer { Nombre = "Carlos Gómez", Email = "carlos.gomez@empresa.com" };
            var devLaura = new Developer { Nombre = "Laura López", Email = "laura.lopez@empresa.com" };

            await developerRepo.CreateAsync(devJuan);
            await developerRepo.CreateAsync(devMaria);
            await developerRepo.CreateAsync(devCarlos);
            await developerRepo.CreateAsync(devLaura);

            // 5. Sembrar Tickets / Requerimientos (Tickets)
            var ticket1 = new Ticket
            {
                Titulo = "Optimización de índices en tabla de pagos",
                Descripcion = "Se requiere analizar y crear índices en la DB de producción para acelerar la consulta de conciliaciones de fin de mes. Ejecutar el script SQL proporcionado.",
                Tipo = "Ejecucion SQL",
                Prioridad = "Alta",
                Estado = "InProgress",
                WorkspaceId = workspaceCobranzas.Id!,
                ProjectId = projCobranzasBack.Id!,
                DeveloperId = devJuan.Id,
                AnalystId = analystAna.Id,
                NotasSql = "-- Script de optimización de índices\nCREATE INDEX IX_Pagos_FechaConciliado ON Pagos(FechaPago, Conciliado);\nSELECT * FROM Pagos WITH (INDEX(IX_Pagos_FechaConciliado)) WHERE Conciliado = 0;",
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddMinutes(-30)
            };

            var ticket2 = new Ticket
            {
                Titulo = "Integración con API Webhook Stripe",
                Descripcion = "Consumir las notificaciones asíncronas de cobro de Stripe para marcar facturas como pagadas automáticamente.",
                Tipo = "Microservicio Back",
                Prioridad = "Critica",
                Estado = "InProgress",
                WorkspaceId = workspaceCobranzas.Id!,
                ProjectId = projCobranzasBack.Id!,
                DeveloperId = devMaria.Id,
                AnalystId = analystDiego.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddHours(-2)
            };

            var ticket3 = new Ticket
            {
                Titulo = "Diseñar pantalla de Factura Manual en Front",
                Descripcion = "Crear la pantalla de emisión rápida de facturas manuales para el callcenter utilizando el nuevo prototipo de Figma.",
                Tipo = "Microservicio Front",
                Prioridad = "Media",
                Estado = "InReview",
                WorkspaceId = workspaceFacturacion.Id!,
                ProjectId = projCobranzasFront.Id!, // front
                DeveloperId = devCarlos.Id,
                AnalystId = analystSofia.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };

            var ticket4 = new Ticket
            {
                Titulo = "Corregir filtrado de logs en portal de administradores",
                Descripcion = "El filtro de fechas de logs no incluye los eventos del último segundo del día fin de la búsqueda.",
                Tipo = "Monolito",
                Prioridad = "Baja",
                Estado = "Done",
                WorkspaceId = workspaceAdmin.Id!,
                ProjectId = projAdminPortal.Id!,
                DeveloperId = devLaura.Id,
                AnalystId = analystAna.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-4)
            };

            var ticket5 = new Ticket
            {
                Titulo = "Ejecutar Script de Cierre Fiscal Anual",
                Descripcion = "Cierre de cuentas e inserción de acumulados para fin de año.",
                Tipo = "Ejecucion SQL",
                Prioridad = "Alta",
                Estado = "ToDo",
                WorkspaceId = workspaceFacturacion.Id!,
                ProjectId = projDbTasks.Id!,
                AnalystId = analystAna.Id,
                NotasSql = "-- Inserción de acumulados anuales\nINSERT INTO CierreFiscal (Anio, TotalFacturado, CreadoEl)\nVALUES (2025, 45293041.50, GETDATE());",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow
            };

            await ticketRepo.CreateAsync(ticket1);
            await ticketRepo.CreateAsync(ticket2);
            await ticketRepo.CreateAsync(ticket3);
            await ticketRepo.CreateAsync(ticket4);
            await ticketRepo.CreateAsync(ticket5);

            // Actualizar la tarea activa del programador en base a los tickets que están en "InProgress" o "InReview"
            devJuan.CurrentTicketId = ticket1.Id;
            devMaria.CurrentTicketId = ticket2.Id;
            devCarlos.CurrentTicketId = ticket3.Id;
            devLaura.CurrentTicketId = null;

            await developerRepo.UpdateAsync(devJuan.Id!, devJuan);
            await developerRepo.UpdateAsync(devMaria.Id!, devMaria);
            await developerRepo.UpdateAsync(devCarlos.Id!, devCarlos);
            await developerRepo.UpdateAsync(devLaura.Id!, devLaura);
        }
    }
}
