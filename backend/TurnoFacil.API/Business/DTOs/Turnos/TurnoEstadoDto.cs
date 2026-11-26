namespace TurnoFacil.API.Business.DTOs.Turnos;

/// <summary>
/// Cuerpo de PUT /api/turnos/{id}/estado.
/// Ejemplo: { "estado": "Cancelado" }
/// Se recibe como texto y TurnoService lo compara con los estados permitidos,
/// así un valor inválido devuelve un mensaje claro con las opciones válidas.
/// </summary>
public class TurnoEstadoDto
{
    public string? Estado { get; set; }
}
