namespace TurnoFacil.API.Entities;

/// <summary>
/// Turno reservado por un cliente con un profesional. Dura siempre 60 minutos.
///
/// ENCAPSULAMIENTO: todas las propiedades tienen setter privado.
/// - Un turno nuevo siempre nace en estado Pendiente (lo fija el constructor).
/// - El estado solo cambia con Confirmar(), Cancelar() y Finalizar(),
///   que verifican que la transición sea válida:
///
///     Pendiente ──Confirmar()──► Confirmado ──Finalizar()──► Finalizado
///         │                          │
///         └──────Cancelar()──────────┴──────────────────────► Cancelado
///
///   Cancelado y Finalizado son estados finales.
///
/// Si se intenta una operación no permitida se lanza InvalidOperationException
/// ("operación no válida para el estado actual del objeto"). La capa Business la
/// convierte en un error 400 con el mismo mensaje.
///
/// Esta clase NO verifica la disponibilidad del profesional: para eso hay que
/// consultar los demás turnos en la base, y eso le corresponde a TurnoService.
/// </summary>
public class Turno
{
    /// <summary>Duración fija de todos los turnos, en minutos.</summary>
    public const int DuracionMinutos = 60;

    public int Id { get; private set; }

    // Clave foránea + navegación hacia el cliente (N turnos → 1 cliente).
    public int ClienteId { get; private set; }
    public Cliente? Cliente { get; private set; }

    // Clave foránea + navegación hacia el profesional (N turnos → 1 profesional).
    public int ProfesionalId { get; private set; }
    public Profesional? Profesional { get; private set; }

    public DateOnly Fecha { get; private set; }
    public TimeOnly Hora { get; private set; }
    public EstadoTurno Estado { get; private set; }

    /// <summary>Constructor privado sin parámetros: lo usa EF Core al leer de la base.</summary>
    private Turno() { }

    /// <summary>Crea un turno nuevo. Siempre empieza en estado Pendiente.</summary>
    public Turno(int clienteId, int profesionalId, DateOnly fecha, TimeOnly hora)
    {
        ClienteId = clienteId;
        ProfesionalId = profesionalId;
        Fecha = fecha;
        Hora = hora;
        Estado = EstadoTurno.Pendiente;
    }

    // ----- Propiedades calculadas (no se guardan en la base) -----

    /// <summary>Fecha y hora de inicio juntas.</summary>
    public DateTime Inicio => Fecha.ToDateTime(Hora);

    /// <summary>Fecha y hora de finalización (inicio + 60 minutos).</summary>
    public DateTime Fin => Inicio.AddMinutes(DuracionMinutos);

    /// <summary>Un turno cancelado no ocupa el horario del profesional (regla 8).</summary>
    public bool BloqueaDisponibilidad => Estado != EstadoTurno.Cancelado;

    /// <summary>Solo los turnos Pendientes o Confirmados se pueden reprogramar o cancelar.</summary>
    public bool EsModificable => Estado is EstadoTurno.Pendiente or EstadoTurno.Confirmado;

    // ----- Comportamiento: transiciones de estado -----

    /// <summary>Pendiente → Confirmado.</summary>
    public void Confirmar()
    {
        if (Estado != EstadoTurno.Pendiente)
        {
            throw new InvalidOperationException(
                $"Solo se puede confirmar un turno pendiente. El turno está {EstadoEnTexto()}.");
        }

        Estado = EstadoTurno.Confirmado;
    }

    /// <summary>Pendiente o Confirmado → Cancelado.</summary>
    public void Cancelar()
    {
        if (!EsModificable)
        {
            throw new InvalidOperationException(
                $"No se puede cancelar un turno {EstadoEnTexto()}.");
        }

        Estado = EstadoTurno.Cancelado;
    }

    /// <summary>Confirmado → Finalizado.</summary>
    public void Finalizar()
    {
        if (Estado != EstadoTurno.Confirmado)
        {
            throw new InvalidOperationException(
                $"Solo se puede finalizar un turno confirmado. El turno está {EstadoEnTexto()}.");
        }

        Estado = EstadoTurno.Finalizado;
    }

    /// <summary>
    /// Aplica el estado pedido llamando al método que corresponde.
    /// Lo usa el endpoint PUT /api/turnos/{id}/estado.
    /// No se puede volver a Pendiente: es solo el estado inicial.
    /// </summary>
    public void CambiarEstado(EstadoTurno nuevoEstado)
    {
        switch (nuevoEstado)
        {
            case EstadoTurno.Confirmado:
                Confirmar();
                break;
            case EstadoTurno.Cancelado:
                Cancelar();
                break;
            case EstadoTurno.Finalizado:
                Finalizar();
                break;
            default:
                throw new InvalidOperationException(
                    "Un turno no puede volver al estado pendiente.");
        }
    }

    /// <summary>
    /// Cambia profesional, fecha y hora (regla 9).
    /// Antes de llamarlo, TurnoService verifica que el nuevo horario esté libre.
    /// </summary>
    public void Reprogramar(int profesionalId, DateOnly fecha, TimeOnly hora)
    {
        if (!EsModificable)
        {
            throw new InvalidOperationException(
                $"No se puede reprogramar un turno {EstadoEnTexto()}.");
        }

        ProfesionalId = profesionalId;
        Fecha = fecha;
        Hora = hora;
    }

    /// <summary>Estado en minúsculas para armar mensajes ("cancelado", "finalizado").</summary>
    private string EstadoEnTexto() => Estado.ToString().ToLowerInvariant();
}
