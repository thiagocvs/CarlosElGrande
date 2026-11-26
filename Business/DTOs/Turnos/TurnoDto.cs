using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.DTOs.Turnos;

/// <summary>
/// Turno tal como lo devuelve la API.
/// Incluye los nombres del cliente y del profesional para que el frontend
/// pueda mostrar la tabla sin hacer otras peticiones.
/// </summary>
public class TurnoDto
{
    public int Id { get; }
    public int ClienteId { get; }
    public string ClienteNombre { get; }
    public string ClienteDni { get; }
    public int ProfesionalId { get; }
    public string ProfesionalNombre { get; }
    public string ProfesionalEspecialidad { get; }
    public DateOnly Fecha { get; }        // JSON: "2026-12-03"
    public TimeOnly Hora { get; }         // JSON: "10:00:00"
    public TimeOnly HoraFin { get; }      // JSON: "11:00:00"
    public string Estado { get; }         // "Pendiente", "Confirmado", "Cancelado" o "Finalizado"

    /// <summary>Si es true, el frontend muestra los botones Editar y Cancelar.</summary>
    public bool EsModificable { get; }

    /// <summary>
    /// Arma el DTO a partir de la entidad. El turno debe venir con Cliente y Profesional
    /// cargados (los repositorios usan Include); si no, los nombres quedan vacíos.
    /// </summary>
    public TurnoDto(Turno turno)
    {
        Id = turno.Id;
        ClienteId = turno.ClienteId;
        ClienteNombre = turno.Cliente?.NombreCompleto ?? string.Empty;
        ClienteDni = turno.Cliente?.Dni ?? string.Empty;
        ProfesionalId = turno.ProfesionalId;
        ProfesionalNombre = turno.Profesional?.NombreCompleto ?? string.Empty;
        ProfesionalEspecialidad = turno.Profesional?.Especialidad ?? string.Empty;
        Fecha = turno.Fecha;
        Hora = turno.Hora;
        HoraFin = TimeOnly.FromDateTime(turno.Fin);
        Estado = turno.Estado.ToString();
        EsModificable = turno.EsModificable;
    }
}
