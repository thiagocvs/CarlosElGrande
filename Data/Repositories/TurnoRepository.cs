using Microsoft.EntityFrameworkCore;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Repositories;

/// <summary>
/// Implementación de ITurnoRepository con EF Core.
/// Contiene la consulta LINQ más importante del sistema: la búsqueda de superposiciones.
/// La DECISIÓN de rechazar un turno superpuesto la toma TurnoService, no este repositorio.
/// </summary>
public class TurnoRepository : ITurnoRepository
{
    private readonly TurnoFacilDbContext _context;

    public TurnoRepository(TurnoFacilDbContext context)
    {
        _context = context;
    }

    public async Task<List<Turno>> ObtenerFiltradosAsync(DateOnly? fecha, int? profesionalId, EstadoTurno? estado)
    {
        // Include trae el cliente y el profesional en la misma consulta (JOIN),
        // para poder mostrar sus nombres en la tabla de turnos.
        IQueryable<Turno> consulta = _context.Turnos
            .AsNoTracking()
            .Include(t => t.Cliente)
            .Include(t => t.Profesional);

        // Filtros opcionales: cada uno suma un WHERE solo si llegó un valor.
        if (fecha.HasValue)
        {
            consulta = consulta.Where(t => t.Fecha == fecha.Value);
        }

        if (profesionalId.HasValue)
        {
            consulta = consulta.Where(t => t.ProfesionalId == profesionalId.Value);
        }

        if (estado.HasValue)
        {
            consulta = consulta.Where(t => t.Estado == estado.Value);
        }

        return await consulta
            .OrderBy(t => t.Fecha)
            .ThenBy(t => t.Hora)
            .ToListAsync();
    }

    public async Task<Turno?> ObtenerPorIdAsync(int id)
    {
        // Con seguimiento de cambios (sin AsNoTracking), porque el servicio
        // puede reprogramarlo o cambiarle el estado y luego guardar.
        return await _context.Turnos
            .Include(t => t.Cliente)
            .Include(t => t.Profesional)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Turno?> BuscarSuperpuestoAsync(int profesionalId, DateOnly fecha, TimeOnly hora, int? excluirTurnoId = null)
    {
        // Todos los turnos duran 60 minutos. Dos turnos del mismo profesional y la
        // misma fecha se superponen si sus horas de inicio están a MENOS de 60 minutos.
        //
        //   Nuevo a las 10:00 → choca con cualquier turno que empiece
        //   después de las 09:00 y antes de las 11:00 (sin incluir 09:00 ni 11:00).
        //
        // Los límites se calculan acá, en C#, para que EF traduzca a SQL solo
        // comparaciones simples (Hora > @desde AND Hora < @hasta).
        // Con el horario de atención de 09:00 a 20:00 (decisión D4) estas cuentas
        // nunca cruzan la medianoche.
        TimeOnly desde = hora.AddMinutes(-Turno.DuracionMinutos);
        TimeOnly hasta = hora.AddMinutes(Turno.DuracionMinutos);

        IQueryable<Turno> consulta = _context.Turnos
            .AsNoTracking()
            .Where(t => t.ProfesionalId == profesionalId
                     && t.Fecha == fecha
                     && t.Estado != EstadoTurno.Cancelado    // regla 8: los cancelados no bloquean
                     && t.Hora > desde
                     && t.Hora < hasta);

        // Al reprogramar, el turno no debe chocar consigo mismo.
        if (excluirTurnoId.HasValue)
        {
            consulta = consulta.Where(t => t.Id != excluirTurnoId.Value);
        }

        // Se devuelve el primero que choca (no solo true/false) para que el mensaje
        // de error pueda decir a qué hora está el turno existente.
        return await consulta
            .OrderBy(t => t.Hora)
            .FirstOrDefaultAsync();
    }

    public async Task<int> ContarDelDiaAsync(DateOnly fecha)
    {
        return await _context.Turnos
            .CountAsync(t => t.Fecha == fecha && t.Estado != EstadoTurno.Cancelado);
    }

    public async Task<int> ContarPorEstadoDesdeAsync(EstadoTurno estado, DateOnly desde)
    {
        return await _context.Turnos
            .CountAsync(t => t.Estado == estado && t.Fecha >= desde);
    }

    public async Task<List<Turno>> ObtenerProximosAsync(DateOnly fecha, TimeOnly hora, int cantidad)
    {
        // "Próximo" = días posteriores a hoy, o hoy desde la hora actual en adelante.
        return await _context.Turnos
            .AsNoTracking()
            .Include(t => t.Cliente)
            .Include(t => t.Profesional)
            .Where(t => (t.Estado == EstadoTurno.Pendiente || t.Estado == EstadoTurno.Confirmado)
                     && (t.Fecha > fecha || (t.Fecha == fecha && t.Hora >= hora)))
            .OrderBy(t => t.Fecha)
            .ThenBy(t => t.Hora)
            .Take(cantidad)                                   // TOP(n) en SQL Server
            .ToListAsync();
    }

    public async Task AgregarAsync(Turno turno)
    {
        _context.Turnos.Add(turno);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Turno turno)
    {
        _context.Turnos.Remove(turno);
        await _context.SaveChangesAsync();
    }
}
