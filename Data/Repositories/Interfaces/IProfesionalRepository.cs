using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Repositories.Interfaces;

/// <summary>Contrato de acceso a datos de profesionales.</summary>
public interface IProfesionalRepository
{
    /// <summary>Lista los profesionales ordenados por apellido y nombre.</summary>
    Task<List<Profesional>> ObtenerTodosAsync();

    /// <summary>Busca un profesional por Id. Devuelve null si no existe.</summary>
    Task<Profesional?> ObtenerPorIdAsync(int id);

    /// <summary>Indica si existe un profesional con ese Id.</summary>
    Task<bool> ExisteAsync(int id);

    /// <summary>Indica si el profesional tiene turnos (en ese caso no se puede eliminar).</summary>
    Task<bool> TieneTurnosAsync(int id);

    /// <summary>Cantidad total de profesionales (para el dashboard).</summary>
    Task<int> ContarAsync();

    /// <summary>Agrega un profesional nuevo y lo guarda.</summary>
    Task AgregarAsync(Profesional profesional);

    /// <summary>Guarda los cambios hechos a un profesional obtenido con ObtenerPorIdAsync.</summary>
    Task GuardarCambiosAsync();

    /// <summary>Elimina el profesional y guarda.</summary>
    Task EliminarAsync(Profesional profesional);
}
