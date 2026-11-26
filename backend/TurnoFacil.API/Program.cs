// Punto de entrada de la API: configura los servicios (inyección de dependencias)
// y el orden en que se procesa cada petición HTTP.

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using TurnoFacil.API.Business.Interfaces;
using TurnoFacil.API.Business.Services;
using TurnoFacil.API.Data;
using TurnoFacil.API.Data.Repositories;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ===================== Servicios =====================

// ----- Base de datos -----
// La cadena se lee de appsettings.json → "ConnectionStrings:TurnoFacil".
var cadenaConexion = builder.Configuration.GetConnectionString("TurnoFacil")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión 'TurnoFacil' en appsettings.json.");

// AddDbContext registra el contexto con ciclo de vida Scoped:
// se crea una instancia por cada petición HTTP y se descarta al terminar.
builder.Services.AddDbContext<TurnoFacilDbContext>(options =>
    options.UseSqlServer(cadenaConexion));

// ----- Capa Data: repositorios -----
// "Cuando alguien pida IClienteRepository, entregale un ClienteRepository."
// Scoped: comparten el mismo DbContext durante la petición.
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProfesionalRepository, ProfesionalRepository>();
builder.Services.AddScoped<ITurnoRepository, TurnoRepository>();

// ----- Capa Business: servicios -----
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProfesionalService, ProfesionalService>();
builder.Services.AddScoped<IGestorTurnos, TurnoService>();     // interfaz propia del TP
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Reloj del sistema (TimeProvider viene incluido en .NET 8). Los servicios lo reciben
// por constructor para saber la fecha y hora actuales.
builder.Services.AddSingleton(TimeProvider.System);

// ----- Capa Controllers -----
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        // Errores de formato (JSON mal escrito, tipos incorrectos) en español
        // y con el mismo formato que el resto de los errores.
        opciones.InvalidModelStateResponseFactory = RespuestaModeloInvalido.Crear;
    });

// Swagger: documentación interactiva para probar la API en /swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ===================== Pipeline HTTP =====================
// El orden importa: cada petición pasa por estos pasos de arriba hacia abajo.

// 1. Manejo de errores: va primero para atrapar las excepciones de todo lo que sigue.
app.UseMiddleware<ManejoErroresMiddleware>();

// 2. Swagger, solo en desarrollo.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 3. Frontend: la API sirve los archivos de la carpeta /frontend del repositorio
//    (al lado de /backend). Así el frontend y la API comparten la misma dirección
//    (http://localhost:5298) y fetch("/api/...") funciona sin configurar CORS (decisión D10).
//    La ruta se lee de appsettings.json ("Frontend:Carpeta"), relativa a este proyecto.
//    UseDefaultFiles hace que "/" muestre index.html (el dashboard).
string carpetaFrontend = Path.GetFullPath(Path.Combine(
    app.Environment.ContentRootPath,
    app.Configuration["Frontend:Carpeta"] ?? "../../frontend"));

if (Directory.Exists(carpetaFrontend))
{
    var archivosFrontend = new PhysicalFileProvider(carpetaFrontend);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = archivosFrontend });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = archivosFrontend });
}
else
{
    app.Logger.LogWarning("No se encontró la carpeta del frontend en {Carpeta}. Solo funcionará la API.", carpetaFrontend);
}

// 4. Endpoints de la API (/api/...).
app.MapControllers();

app.Run();
