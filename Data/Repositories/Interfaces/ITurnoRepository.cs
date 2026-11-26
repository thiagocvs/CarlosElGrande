using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Repositories.Interfaces;

/// <summary>Contrato de acceso a datos de turnos.</summary>
public interface ITurnoRepository
{
    /// <summary>
    /// Lista turnos con su cliente y profesional, ordenados por fecha y hora.
    /// Cada filtro es opcional: si llega null, no se aplica.
    /// </summary>
    Task<List<Turno>> ObtenerFiltradosAsync(DateOnly? fecha, int? profesionalId, EstadoTurno? estado);

    /// <summary>Busca un turno por Id, con su cliente y profesional. Devuelve null si no existe.</summary>
    Task<Turno?> ObtenerPorIdAsync(int id);

    /// <summary>
    /// Busca un turno activo (no cancelado) del mismo profesional que se superponga
    /// con un turno de 60 minutos que empiece en fecha + hora.
    /// Devuelve el turno que choca, o null si el horario está libre.
    /// Al reprogramar se pasa el Id del propio turno en excluirTurnoId.
    /// </summary>
    Task<Turno?> BuscarSuperpuestoAsync(int profesionalId, DateOnly fecha, TimeOnly hora, int? excluirTurnoId = null);

    /// <summary>Cantidad de turnos no cancelados de una fecha (para el dashboard).</summary>
    Task<int> ContarDelDiaAsync(DateOnly fecha);

    /// <summary>Cantidad de turnos en un estado, desde una fecha en adelante (para el dashboard).</summary>
    Task<int> ContarPorEstadoDesdeAsync(EstadoTurno estado, DateOnly desde);

    /// <summary>
    /// Próximos turnos pendientes o confirmados a partir de un momento,
    /// ordenados por fecha y hora (para el dashboard).
    /// </summary>
    Task<List<Turno>> ObtenerProximosAsync(DateOnly fecha, TimeOnly hora, int cantidad);

    /// <summary>Agrega un turno nuevo y lo guarda.</summary>
    Task AgregarAsync(Turno turno);

    /// <summary>Guarda los cambios hechos a un turno obtenido con ObtenerPorIdAsync.</summary>
    Task GuardarCambiosAsync();

    /// <summary>Elimina el turno y guarda.</summary>
    Task EliminarAsync(Turno turno);
}
