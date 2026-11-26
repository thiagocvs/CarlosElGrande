using Microsoft.AspNetCore.Mvc;
using TurnoFacil.API.Business.DTOs.Turnos;
using TurnoFacil.API.Business.Interfaces;

namespace TurnoFacil.API.Controllers;

/// <summary>
/// Endpoints REST de turnos.
/// Depende de la INTERFAZ IGestorTurnos, no de la clase TurnoService:
/// la verificación de disponibilidad ocurre en la capa Business, nunca acá.
/// </summary>
[ApiController]
[Route("api/turnos")]
public class TurnosController : ControllerBase
{
    private readonly IGestorTurnos _gestorTurnos;

    public TurnosController(IGestorTurnos gestorTurnos)
    {
        _gestorTurnos = gestorTurnos;
    }

    /// <summary>
    /// GET /api/turnos?fecha=2026-12-03&amp;profesionalId=2&amp;estado=Pendiente → 200.
    /// Los tres filtros son opcionales y se pueden combinar.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TurnoDto>>> ObtenerTodos(
        [FromQuery] DateOnly? fecha,
        [FromQuery] int? profesionalId,
        [FromQuery] string? estado)
    {
        return Ok(await _gestorTurnos.ObtenerTurnosAsync(fecha, profesionalId, estado));
    }

    /// <summary>GET /api/turnos/5 → 200 o 404.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TurnoDto>> ObtenerPorId(int id)
    {
        return Ok(await _gestorTurnos.ObtenerPorIdAsync(id));
    }

    /// <summary>POST /api/turnos → 201; 400 datos inválidos; 409 horario ocupado.</summary>
    [HttpPost]
    public async Task<ActionResult<TurnoDto>> Registrar([FromBody] TurnoCrearDto datos)
    {
        TurnoDto creado = await _gestorTurnos.RegistrarAsync(datos);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>PUT /api/turnos/5 → reprograma (profesional, fecha, hora). 200, 400, 404 o 409.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TurnoDto>> Reprogramar(int id, [FromBody] TurnoReprogramarDto datos)
    {
        return Ok(await _gestorTurnos.ReprogramarAsync(id, datos));
    }

    /// <summary>PUT /api/turnos/5/estado → confirma, cancela o finaliza. 200, 400 o 404.</summary>
    [HttpPut("{id:int}/estado")]
    public async Task<ActionResult<TurnoDto>> CambiarEstado(int id, [FromBody] TurnoEstadoDto datos)
    {
        return Ok(await _gestorTurnos.CambiarEstadoAsync(id, datos));
    }

    /// <summary>DELETE /api/turnos/5 → 204 o 404.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _gestorTurnos.EliminarAsync(id);
        return NoContent();
    }
}
