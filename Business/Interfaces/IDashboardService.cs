using TurnoFacil.API.Business.DTOs;

namespace TurnoFacil.API.Business.Interfaces;

/// <summary>Contrato del resumen de la pantalla de inicio.</summary>
public interface IDashboardService
{
    /// <summary>Totales, turnos del día, pendientes, confirmados y próximos turnos.</summary>
    Task<DashboardDto> ObtenerResumenAsync();
}
