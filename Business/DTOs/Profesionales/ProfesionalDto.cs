using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.DTOs.Profesionales;

/// <summary>Profesional tal como lo devuelve la API (salida).</summary>
public class ProfesionalDto : PersonaDto
{
    public string Especialidad { get; }

    public ProfesionalDto(Profesional profesional) : base(profesional)
    {
        Especialidad = profesional.Especialidad;
    }
}
