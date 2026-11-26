using Microsoft.AspNetCore.Mvc;
using TurnoFacil.API.Business.DTOs.Clientes;
using TurnoFacil.API.Business.Interfaces;

namespace TurnoFacil.API.Controllers;

/// <summary>
/// Endpoints REST de clientes. Solo recibe la petición, llama al servicio
/// y devuelve el código HTTP. No contiene reglas de negocio.
/// Los errores (400, 404, 409) los lanza el servicio como excepciones y
/// los traduce ManejoErroresMiddleware.
/// </summary>
[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _servicio;

    public ClientesController(IClienteService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>GET /api/clientes?busqueda=texto → 200 con la lista (filtrada si hay texto).</summary>
    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> ObtenerTodos([FromQuery] string? busqueda)
    {
        return Ok(await _servicio.ObtenerTodosAsync(busqueda));
    }

    /// <summary>GET /api/clientes/5 → 200, o 404 si no existe.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> ObtenerPorId(int id)
    {
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    /// <summary>POST /api/clientes → 201 con el cliente y el header Location; 400 o 409.</summary>
    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Crear([FromBody] ClienteGuardarDto datos)
    {
        ClienteDto creado = await _servicio.CrearAsync(datos);

        // CreatedAtAction arma el header Location: /api/clientes/{id}
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>PUT /api/clientes/5 → 200 con el cliente actualizado; 400, 404 o 409.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClienteDto>> Actualizar(int id, [FromBody] ClienteGuardarDto datos)
    {
        return Ok(await _servicio.ActualizarAsync(id, datos));
    }

    /// <summary>DELETE /api/clientes/5 → 204 sin contenido; 404 o 409 si tiene turnos.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }
}
