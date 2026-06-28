using Backend.Data;
using Backend.Models;
using Backend.Repositories;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

// Configuración de API Explorer y OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var mongoSettings = builder.Configuration.GetSection("MongoDbSettings");
var connectionString = mongoSettings.GetValue<string>("ConnectionString") ?? "mongodb://localhost:27017";
var databaseName = mongoSettings.GetValue<string>("DatabaseName") ?? "RequirementsControlDb";

bool useMongo = false;
IMongoDatabase? mongoDatabase = null;

try
{
    Console.WriteLine("Intentando conectar a MongoDB...");
    var mongoClient = new MongoClient(new MongoClientSettings
    {
        Server = new MongoServerAddress("localhost", 27017),
        ConnectTimeout = TimeSpan.FromSeconds(2),
        ServerSelectionTimeout = TimeSpan.FromSeconds(2)
    });
    
    // Probar conexión listando bases de datos (lanzará excepción si no está disponible)
    var dbNames = mongoClient.ListDatabaseNames().ToList();
    mongoDatabase = mongoClient.GetDatabase(databaseName);
    useMongo = true;
    Console.WriteLine("✅ Conexión a MongoDB establecida con éxito. Usando MongoDB.");
}
catch (Exception ex)
{
    Console.WriteLine($"⚠️ No se pudo conectar a MongoDB ({ex.Message}).");
    Console.WriteLine("👉 Usando fallback de persistencia en archivos JSON locales (carpeta 'data/').");
}

if (useMongo && mongoDatabase != null)
{
    builder.Services.AddSingleton<IMongoDatabase>(mongoDatabase);
    builder.Services.AddSingleton<IRepository<Workspace>>(sp => new MongoRepository<Workspace>(mongoDatabase, "workspaces"));
    builder.Services.AddSingleton<IRepository<Project>>(sp => new MongoRepository<Project>(mongoDatabase, "projects"));
    builder.Services.AddSingleton<IRepository<Developer>>(sp => new MongoRepository<Developer>(mongoDatabase, "developers"));
    builder.Services.AddSingleton<IRepository<FunctionalAnalyst>>(sp => new MongoRepository<FunctionalAnalyst>(mongoDatabase, "analysts"));
    builder.Services.AddSingleton<IRepository<Ticket>>(sp => new MongoRepository<Ticket>(mongoDatabase, "tickets"));
}
else
{
    var dataPath = Path.Combine(builder.Environment.ContentRootPath, "data");
    builder.Services.AddSingleton<IRepository<Workspace>>(sp => new JsonRepository<Workspace>(dataPath));
    builder.Services.AddSingleton<IRepository<Project>>(sp => new JsonRepository<Project>(dataPath));
    builder.Services.AddSingleton<IRepository<Developer>>(sp => new JsonRepository<Developer>(dataPath));
    builder.Services.AddSingleton<IRepository<FunctionalAnalyst>>(sp => new JsonRepository<FunctionalAnalyst>(dataPath));
    builder.Services.AddSingleton<IRepository<Ticket>>(sp => new JsonRepository<Ticket>(dataPath));
}

var app = builder.Build();

// Ejecutar Semillero de Datos (Seeder) al iniciar
using (var scope = app.Services.CreateScope())
{
    var workspaceRepo = scope.ServiceProvider.GetRequiredService<IRepository<Workspace>>();
    var projectRepo = scope.ServiceProvider.GetRequiredService<IRepository<Project>>();
    var developerRepo = scope.ServiceProvider.GetRequiredService<IRepository<Developer>>();
    var analystRepo = scope.ServiceProvider.GetRequiredService<IRepository<FunctionalAnalyst>>();
    var ticketRepo = scope.ServiceProvider.GetRequiredService<IRepository<Ticket>>();

    try
    {
        await DbSeeder.SeedAsync(workspaceRepo, projectRepo, developerRepo, analystRepo, ticketRepo);
        Console.WriteLine("✅ Semillero de datos inicializado con éxito.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error al ejecutar el semillero de datos: {ex.Message}");
    }
}

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Redireccionar raíz a un estado legible
app.MapGet("/", () => new 
{ 
    Status = "Online", 
    Message = "API de Seguimiento de Requerimientos activa.", 
    StorageMode = useMongo ? "MongoDB" : "JSON Fallback",
    Timestamp = DateTime.UtcNow
});

app.Run();
