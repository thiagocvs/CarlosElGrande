using TurnoFacil.API.Business.DTOs.Turnos;

namespace TurnoFacil.API.Business.DTOs;

/// <summary>Resumen que muestra la pantalla de inicio (GET /api/dashboard).</summary>
public class DashboardDto
{
    public int TotalClientes { get; init; }
    public int TotalProfesionales { get; init; }

    /// <summary>Turnos de hoy que no están cancelados.</summary>
    public int TurnosHoy { get; init; }

    /// <summary>Turnos pendientes desde hoy en adelante.</summary>
    public int TurnosPendientes { get; init; }

    /// <summary>Turnos confirmados desde hoy en adelante.</summary>
    public int TurnosConfirmados { get; init; }

    /// <summary>Los próximos turnos pendientes o confirmados, del más cercano al más lejano.</summary>
    public List<TurnoDto> ProximosTurnos { get; init; } = new();
}
