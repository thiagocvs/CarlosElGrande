namespace TurnoFacil.API.Business.Exceptions;

/// <summary>
/// Los datos enviados no cumplen una regla: campo vacío, formato inválido,
/// fecha pasada, transición de estado no permitida, etc.
/// Puede llevar varios errores juntos, para mostrarlos todos de una vez.
/// El middleware de errores (Etapa 6) la convierte en HTTP 400 Bad Request.
/// </summary>
public class ReglaNegocioException : Exception
{
    /// <summary>Lista de mensajes de error (al menos uno).</summary>
    public IReadOnlyList<string> Errores { get; }

    /// <summary>Un solo error.</summary>
    public ReglaNegocioException(string mensaje)
        : base(mensaje)
    {
        Errores = new[] { mensaje };
    }

    /// <summary>Varios errores. El mensaje general los une con espacios.</summary>
    public ReglaNegocioException(IReadOnlyList<string> errores)
        : base(string.Join(" ", errores))
    {
        Errores = errores;
    }
}
