using TurnoFacil.API.Business.DTOs.Turnos;

namespace TurnoFacil.API.Business.Interfaces;

/// <summary>
/// INTERFAZ PROPIA del sistema: el contrato de todas las operaciones de gestión de turnos.
///
/// El TurnosController depende de IGestorTurnos y no de TurnoService.
/// Program.cs decide qué clase la implementa (inyección de dependencias). Así el
/// controller no conoce cómo se verifica la disponibilidad ni cómo se guardan los datos:
/// solo pide la operación. Si mañana cambia la implementación, el controller no se toca.
///
/// Las operaciones lanzan NotFoundException (404), ReglaNegocioException (400)
/// o ConflictoException (409) cuando corresponde.
/// </summary>
public interface IGestorTurnos
{
    /// <summary>Lista turnos con filtros opcionales de fecha, profesional y estado.</summary>
    Task<List<TurnoDto>> ObtenerTurnosAsync(DateOnly? fecha, int? profesionalId, string? estado);

    /// <summary>Devuelve un turno. Si no existe: NotFoundException.</summary>
    Task<TurnoDto> ObtenerPorIdAsync(int id);

    /// <summary>
    /// Registra un turno nuevo en estado Pendiente.
    /// Verifica cliente, profesional, fecha futura, horario de atención y disponibilidad.
    /// </summary>
    Task<TurnoDto> RegistrarAsync(TurnoCrearDto datos);

    /// <summary>Cambia profesional, fecha y hora, y vuelve a verificar la disponibilidad.</summary>
    Task<TurnoDto> ReprogramarAsync(int id, TurnoReprogramarDto datos);

    /// <summary>Confirma, cancela o finaliza un turno, según las transiciones permitidas.</summary>
    Task<TurnoDto> CambiarEstadoAsync(int id, TurnoEstadoDto datos);

    /// <summary>Elimina un turno.</summary>
    Task EliminarAsync(int id);

    /// <summary>
    /// Indica si el profesional está libre para un turno de 60 minutos en esa fecha y hora.
    /// Al reprogramar se pasa el Id del propio turno para que no choque consigo mismo.
    /// </summary>
    Task<bool> EstaDisponibleAsync(int profesionalId, DateOnly fecha, TimeOnly hora, int? excluirTurnoId = null);
}
