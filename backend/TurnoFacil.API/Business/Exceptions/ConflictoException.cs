namespace TurnoFacil.API.Business.Exceptions;

/// <summary>
/// La operación choca con el estado actual de los datos:
/// DNI ya registrado, turno superpuesto, o cliente/profesional con turnos que no se puede borrar.
/// El middleware de errores (Etapa 6) la convierte en HTTP 409 Conflict.
/// </summary>
public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje)
    {
    }
}
