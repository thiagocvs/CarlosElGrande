namespace TurnoFacil.API.Business.DTOs.Turnos;

/// <summary>
/// Cuerpo de PUT /api/turnos/{id}: nuevo profesional, fecha y hora (regla 9).
/// El cliente no se modifica (decisión D13).
/// </summary>
public class TurnoReprogramarDto
{
    public int? ProfesionalId { get; set; }
    public DateOnly? Fecha { get; set; }
    public string? Hora { get; set; }
}
