namespace TurnoFacil.API.Business.DTOs.Turnos;

/// <summary>
/// Cuerpo de POST /api/turnos.
/// Ejemplo: { "clienteId": 1, "profesionalId": 2, "fecha": "2026-12-03", "hora": "10:00" }
///
/// Todos los campos aceptan null para que TurnoService informe en español
/// qué falta (regla 1), en lugar del mensaje genérico de ASP.NET.
/// </summary>
public class TurnoCrearDto
{
    public int? ClienteId { get; set; }
    public int? ProfesionalId { get; set; }

    /// <summary>Formato "aaaa-mm-dd" (el que envía un input type="date").</summary>
    public DateOnly? Fecha { get; set; }

    /// <summary>
    /// Formato "HH:mm" o "HH:mm:ss". Es texto porque los input type="time" envían "10:00"
    /// y el convertidor JSON de .NET 8 para TimeOnly solo acepta "10:00:00".
    /// </summary>
    public string? Hora { get; set; }
}
