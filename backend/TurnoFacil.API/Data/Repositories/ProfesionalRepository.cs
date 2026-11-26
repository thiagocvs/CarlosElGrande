using Microsoft.EntityFrameworkCore;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Repositories;

/// <summary>Implementación de IProfesionalRepository con EF Core.</summary>
public class ProfesionalRepository : IProfesionalRepository
{
    private readonly TurnoFacilDbContext _context;

    public ProfesionalRepository(TurnoFacilDbContext context)
    {
        _context = context;
    }

    public async Task<List<Profesional>> ObtenerTodosAsync()
    {
        return await _context.Profesionales
            .AsNoTracking()
            .OrderBy(p => p.Apellido)
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Profesional?> ObtenerPorIdAsync(int id)
    {
        return await _context.Profesionales.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> ExisteAsync(int id)
    {
        return await _context.Profesionales.AnyAsync(p => p.Id == id);
    }

    public async Task<bool> TieneTurnosAsync(int id)
    {
        return await _context.Turnos.AnyAsync(t => t.ProfesionalId == id);
    }

    public async Task<int> ContarAsync()
    {
        return await _context.Profesionales.CountAsync();
    }

    public async Task AgregarAsync(Profesional profesional)
    {
        _context.Profesionales.Add(profesional);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Profesional profesional)
    {
        _context.Profesionales.Remove(profesional);
        await _context.SaveChangesAsync();
    }
}
