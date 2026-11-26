using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TurnoFacil.API.Middleware;

/// <summary>
/// Respuesta 400 en español cuando ASP.NET no puede leer los datos de la petición,
/// antes de llegar al controller: JSON mal escrito, texto donde va un número,
/// una fecha inválida en la URL, cuerpo vacío, etc.
///
/// Sin esto, [ApiController] respondería con mensajes en inglés y en otro formato.
/// Así todas las respuestas 400 tienen la misma forma que las del middleware:
/// { status, title, detail, errores: [...] }.
/// Se registra en Program.cs con ConfigureApiBehaviorOptions.
/// </summary>
public static class RespuestaModeloInvalido
{
    public static IActionResult Crear(ActionContext contexto)
    {
        // Nombres de los parámetros que vienen en el cuerpo (por ejemplo "datos").
        HashSet<string> parametrosDelCuerpo = contexto.ActionDescriptor.Parameters
            .Where(p => p.BindingInfo?.BindingSource == BindingSource.Body)
            .Select(p => p.Name)
            .ToHashSet();

        var errores = new List<string>();
        bool cuerpoInvalido = false;

        foreach (var (clave, estado) in contexto.ModelState)
        {
            if (estado.Errors.Count == 0)
            {
                continue;
            }

            if (clave.StartsWith("$."))
            {
                // Error dentro del JSON: la clave es la ruta del campo, por ejemplo "$.fecha".
                errores.Add($"El campo '{clave[2..]}' tiene un valor con formato inválido.");
            }
            else if (clave.Length == 0 || clave == "$" || parametrosDelCuerpo.Contains(clave))
            {
                // El cuerpo no se pudo leer (vacío o JSON mal escrito).
                cuerpoInvalido = true;
            }
            else
            {
                // Parámetro de la URL, por ejemplo ?fecha=abc.
                errores.Add($"El parámetro '{clave}' tiene un valor con formato inválido.");
            }
        }

        // El mensaje general solo se muestra si no hay un error más concreto que informar.
        if (cuerpoInvalido && errores.Count == 0)
        {
            errores.Add("El cuerpo de la petición falta o no es un JSON válido.");
        }

        var problema = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Datos inválidos",
            Detail = string.Join(" ", errores),
            Instance = contexto.HttpContext.Request.Path
        };
        problema.Extensions["errores"] = errores;

        return new BadRequestObjectResult(problema)
        {
            ContentTypes = { "application/problem+json" }
        };
    }
}
