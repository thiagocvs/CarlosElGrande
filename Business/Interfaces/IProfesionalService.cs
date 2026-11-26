using TurnoFacil.API.Business.DTOs.Profesionales;

namespace TurnoFacil.API.Business.Interfaces;

/// <summary>
/// Contrato de la lógica de negocio de profesionales.
/// El ProfesionalesController (Etapa 6) depende de esta interfaz.
/// </summary>
public interface IProfesionalService
{
    /// <summary>Lista los profesionales ordenados por apellido y nombre.</summary>
    Task<List<ProfesionalDto>> ObtenerTodosAsync();

    /// <summary>Devuelve un profesional. Si no existe: NotFoundException.</summary>
    Task<ProfesionalDto> ObtenerPorIdAsync(int id);

    /// <summary>Crea un profesional. Datos inválidos: ReglaNegocioException.</summary>
    Task<ProfesionalDto> CrearAsync(ProfesionalGuardarDto datos);

    /// <summary>Modifica un profesional. Datos inválidos o inexistente: 400 / 404.</summary>
    Task<ProfesionalDto> ActualizarAsync(int id, ProfesionalGuardarDto datos);

    /// <summary>Elimina un profesional. Si tiene turnos: ConflictoException.</summary>
    Task EliminarAsync(int id);
}
