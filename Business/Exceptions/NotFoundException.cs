namespace TurnoFacil.API.Business.Exceptions;

/// <summary>
/// El recurso pedido no existe (por ejemplo, GET /api/clientes/999).
/// El middleware de errores (Etapa 6) la convierte en HTTP 404 Not Found.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string mensaje) : base(mensaje)
    {
    }
}
