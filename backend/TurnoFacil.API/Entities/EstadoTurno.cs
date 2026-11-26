namespace TurnoFacil.API.Entities;

/// <summary>
/// Estados posibles de un turno.
/// En la base de datos se guarda como texto ("Pendiente", "Confirmado", etc.).
/// Las transiciones permitidas entre estados las controla la clase <see cref="Turno"/>.
/// </summary>
public enum EstadoTurno
{
    Pendiente,
    Confirmado,
    Cancelado,
    Finalizado
}
