namespace TurnoFacil.API.Business.DTOs.Profesionales;

/// <summary>
/// Datos que llegan en el cuerpo de POST /api/profesionales y PUT /api/profesionales/{id}.
/// Igual que en ClienteGuardarDto, la validación la hace la entidad.
/// </summary>
public class ProfesionalGuardarDto
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Especialidad { get; set; }
}
