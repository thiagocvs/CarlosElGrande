using Microsoft.AspNetCore.Mvc;
using TurnoFacil.API.Business.DTOs;
using TurnoFacil.API.Business.Interfaces;

namespace TurnoFacil.API.Controllers;

/// <summary>Resumen para la pantalla de inicio.</summary>
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _servicio;

    public DashboardController(IDashboardService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>GET /api/dashboard → 200 con totales, turnos del día y próximos turnos.</summary>
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> ObtenerResumen()
    {
        return Ok(await _servicio.ObtenerResumenAsync());
    }
}
