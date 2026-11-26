using TurnoFacil.API.Business.Exceptions;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.Services;

/// <summary>
/// Validación común para clientes y profesionales.
///
/// POLIMORFISMO: recibe una referencia de tipo Persona. Al llamar a persona.Validar(),
/// la clase base revisa nombre y apellido y después ejecuta ValidarDatosPropios()
/// del objeto real:
///   - si es un Cliente → valida DNI, teléfono y email;
///   - si es un Profesional → valida la especialidad.
/// No hay ningún "if (persona is Cliente)": el lenguaje resuelve qué versión ejecutar.
///
/// ClienteService y ProfesionalService usan este mismo método, así la conversión
/// "lista de errores → error 400" está escrita una sola vez.
/// </summary>
public static class ValidadorPersona
{
    /// <summary>Lanza ReglaNegocioException con todos los errores si la persona no es válida.</summary>
    public static void Validar(Persona persona)
    {
        IReadOnlyList<string> errores = persona.Validar();

        if (errores.Count > 0)
        {
            throw new ReglaNegocioException(errores);
        }
    }
}
