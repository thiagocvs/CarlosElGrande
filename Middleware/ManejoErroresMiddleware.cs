using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnoFacil.API.Business.Exceptions;

namespace TurnoFacil.API.Middleware;

/// <summary>
/// Middleware de manejo de errores (decisión D8).
///
/// Envuelve toda la petición en un try/catch. Si un servicio lanza una excepción,
/// la convierte en una respuesta HTTP con el código correcto y un JSON uniforme
/// en formato ProblemDetails (estándar RFC 7807):
///
///   ReglaNegocioException → 400 Bad Request   (incluye la lista "errores")
///   NotFoundException     → 404 Not Found
///   ConflictoException    → 409 Conflict
///   DbUpdateException     → 409 Conflict      (la base rechazó el cambio: DNI único, FK)
///   cualquier otra        → 500 Internal Server Error (sin detalles internos)
///
/// Gracias a esto los controllers no necesitan try/catch.
/// </summary>
public class ManejoErroresMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<ManejoErroresMiddleware> _logger;

    public ManejoErroresMiddleware(RequestDelegate siguiente, ILogger<ManejoErroresMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            // Continúa con el resto de la cadena: controllers, archivos estáticos, etc.
            await _siguiente(contexto);
        }
        catch (Exception ex)
        {
            await ResponderErrorAsync(contexto, ex);
        }
    }

    private async Task ResponderErrorAsync(HttpContext contexto, Exception ex)
    {
        (int Estado, string Titulo, string Detalle, IReadOnlyList<string>? Errores) respuesta = ex switch
        {
            ReglaNegocioException regla => (StatusCodes.Status400BadRequest, "Datos inválidos", regla.Message, regla.Errores),
            NotFoundException => (StatusCodes.Status404NotFound, "No encontrado", ex.Message, null),
            ConflictoException => (StatusCodes.Status409Conflict, "Conflicto", ex.Message, null),
            DbUpdateException => (StatusCodes.Status409Conflict, "Conflicto",
                "No se pudo guardar porque los datos chocan con información ya registrada. Actualizá la pantalla e intentá de nuevo.", null),
            _ => (StatusCodes.Status500InternalServerError, "Error interno",
                "Ocurrió un error inesperado. Intentá de nuevo en unos minutos.", null)
        };

        // Los errores previstos (400, 404, 409 de negocio) son parte del funcionamiento normal.
        // Los imprevistos se registran en la consola con todo el detalle para poder corregirlos.
        if (respuesta.Estado == StatusCodes.Status500InternalServerError || ex is DbUpdateException)
        {
            _logger.LogError(ex, "Error al procesar {Metodo} {Ruta}", contexto.Request.Method, contexto.Request.Path);
        }

        // Si ya se empezó a enviar la respuesta no se puede cambiar el código de estado.
        if (contexto.Response.HasStarted)
        {
            return;
        }

        var problema = new ProblemDetails
        {
            Status = respuesta.Estado,
            Title = respuesta.Titulo,
            Detail = respuesta.Detalle,
            Instance = contexto.Request.Path
        };

        if (respuesta.Errores is not null)
        {
            problema.Extensions["errores"] = respuesta.Errores;
        }

        contexto.Response.Clear();
        contexto.Response.StatusCode = respuesta.Estado;
        await contexto.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }
}
