using TurnoFacil.API.Business.DTOs;
using TurnoFacil.API.Business.DTOs.Turnos;
using TurnoFacil.API.Business.Interfaces;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.Services;

/// <summary>Arma el resumen de la pantalla de inicio con consultas de conteo.</summary>
public class DashboardService : IDashboardService
{
    /// <summary>Cantidad de turnos que se muestran en "Próximos turnos".</summary>
    public const int CantidadProximos = 5;

    private readonly IClienteRepository _clientes;
    private readonly IProfesionalRepository _profesionales;
    private readonly ITurnoRepository _turnos;
    private readonly TimeProvider _reloj;

    public DashboardService(
        IClienteRepository clientes,
        IProfesionalRepository profesionales,
        ITurnoRepository turnos,
        TimeProvider reloj)
    {
        _clientes = clientes;
        _profesionales = profesionales;
        _turnos = turnos;
        _reloj = reloj;
    }

    public async Task<DashboardDto> ObtenerResumenAsync()
    {
        DateTime ahora = _reloj.GetLocalNow().DateTime;
        DateOnly hoy = DateOnly.FromDateTime(ahora);
        TimeOnly horaActual = TimeOnly.FromDateTime(ahora);

        // Las consultas se ejecutan una después de otra (await por await):
        // un DbContext de EF Core no admite dos consultas al mismo tiempo.
        int totalClientes = await _clientes.ContarAsync();
        int totalProfesionales = await _profesionales.ContarAsync();
        int turnosHoy = await _turnos.ContarDelDiaAsync(hoy);
        int pendientes = await _turnos.ContarPorEstadoDesdeAsync(EstadoTurno.Pendiente, hoy);
        int confirmados = await _turnos.ContarPorEstadoDesdeAsync(EstadoTurno.Confirmado, hoy);
        var proximos = await _turnos.ObtenerProximosAsync(hoy, horaActual, CantidadProximos);

        return new DashboardDto
        {
            TotalClientes = totalClientes,
            TotalProfesionales = totalProfesionales,
            TurnosHoy = turnosHoy,
            TurnosPendientes = pendientes,
            TurnosConfirmados = confirmados,
            ProximosTurnos = proximos.Select(t => new TurnoDto(t)).ToList()
        };
    }
}
