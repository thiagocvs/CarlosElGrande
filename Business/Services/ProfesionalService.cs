using TurnoFacil.API.Business.DTOs.Profesionales;
using TurnoFacil.API.Business.Exceptions;
using TurnoFacil.API.Business.Interfaces;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.Services;

/// <summary>
/// Reglas de negocio de profesionales:
///   - datos obligatorios (validados por la entidad mediante ValidadorPersona);
///   - no se elimina un profesional con turnos (regla 10).
/// </summary>
public class ProfesionalService : IProfesionalService
{
    private readonly IProfesionalRepository _profesionales;

    public ProfesionalService(IProfesionalRepository profesionales)
    {
        _profesionales = profesionales;
    }

    public async Task<List<ProfesionalDto>> ObtenerTodosAsync()
    {
        List<Profesional> lista = await _profesionales.ObtenerTodosAsync();
        return lista.Select(p => new ProfesionalDto(p)).ToList();
    }

    public async Task<ProfesionalDto> ObtenerPorIdAsync(int id)
    {
        Profesional profesional = await BuscarExistenteAsync(id);
        return new ProfesionalDto(profesional);
    }

    public async Task<ProfesionalDto> CrearAsync(ProfesionalGuardarDto datos)
    {
        var profesional = new Profesional(
            datos.Nombre ?? string.Empty,
            datos.Apellido ?? string.Empty,
            datos.Especialidad ?? string.Empty);

        // Mismo método que usa ClienteService: aplica las reglas de Profesional por polimorfismo.
        ValidadorPersona.Validar(profesional);

        await _profesionales.AgregarAsync(profesional);

        return new ProfesionalDto(profesional);
    }

    public async Task<ProfesionalDto> ActualizarAsync(int id, ProfesionalGuardarDto datos)
    {
        Profesional profesional = await BuscarExistenteAsync(id);

        profesional.Actualizar(
            datos.Nombre ?? string.Empty,
            datos.Apellido ?? string.Empty,
            datos.Especialidad ?? string.Empty);

        ValidadorPersona.Validar(profesional);

        await _profesionales.GuardarCambiosAsync();

        return new ProfesionalDto(profesional);
    }

    public async Task EliminarAsync(int id)
    {
        Profesional profesional = await BuscarExistenteAsync(id);

        if (await _profesionales.TieneTurnosAsync(id))
        {
            throw new ConflictoException(
                $"No se puede eliminar al profesional {profesional.NombreCompleto} porque tiene turnos registrados.");
        }

        await _profesionales.EliminarAsync(profesional);
    }

    private async Task<Profesional> BuscarExistenteAsync(int id)
    {
        return await _profesionales.ObtenerPorIdAsync(id)
            ?? throw new NotFoundException($"No existe un profesional con Id {id}.");
    }
}
