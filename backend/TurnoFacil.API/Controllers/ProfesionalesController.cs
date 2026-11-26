using Microsoft.AspNetCore.Mvc;
using TurnoFacil.API.Business.DTOs.Profesionales;
using TurnoFacil.API.Business.Interfaces;

namespace TurnoFacil.API.Controllers;

/// <summary>Endpoints REST de profesionales.</summary>
[ApiController]
[Route("api/profesionales")]
public class ProfesionalesController : ControllerBase
{
    private readonly IProfesionalService _servicio;

    public ProfesionalesController(IProfesionalService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>GET /api/profesionales → 200.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ProfesionalDto>>> ObtenerTodos()
    {
        return Ok(await _servicio.ObtenerTodosAsync());
    }

    /// <summary>GET /api/profesionales/5 → 200 o 404.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProfesionalDto>> ObtenerPorId(int id)
    {
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    /// <summary>POST /api/profesionales → 201 o 400.</summary>
    [HttpPost]
    public async Task<ActionResult<ProfesionalDto>> Crear([FromBody] ProfesionalGuardarDto datos)
    {
        ProfesionalDto creado = await _servicio.CrearAsync(datos);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>PUT /api/profesionales/5 → 200, 400 o 404.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProfesionalDto>> Actualizar(int id, [FromBody] ProfesionalGuardarDto datos)
    {
        return Ok(await _servicio.ActualizarAsync(id, datos));
    }

    /// <summary>DELETE /api/profesionales/5 → 204, 404 o 409 si tiene turnos.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }
}
