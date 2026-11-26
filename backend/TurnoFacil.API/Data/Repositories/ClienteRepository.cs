using Microsoft.EntityFrameworkCore;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Repositories;

/// <summary>
/// Implementación de IClienteRepository con EF Core.
/// Solo accede a datos: no decide reglas de negocio (eso lo hace ClienteService).
/// </summary>
public class ClienteRepository : IClienteRepository
{
    private readonly TurnoFacilDbContext _context;

    public ClienteRepository(TurnoFacilDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ObtenerTodosAsync(string? busqueda = null)
    {
        // AsNoTracking: los datos son solo para mostrar, así que EF no necesita
        // seguir sus cambios. La consulta es más liviana.
        IQueryable<Cliente> consulta = _context.Clientes.AsNoTracking();

        // El filtro se agrega solo si hay texto. Hasta el ToListAsync() del final
        // la consulta no se ejecuta: EF arma un único SELECT con todo lo que se fue sumando.
        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            string texto = busqueda.Trim();

            // Contains se traduce a LIKE '%texto%'. También se busca en el nombre completo,
            // así "Juan Pérez" encuentra al cliente aunque nombre y apellido estén en columnas separadas.
            consulta = consulta.Where(c =>
                c.Nombre.Contains(texto) ||
                c.Apellido.Contains(texto) ||
                (c.Nombre + " " + c.Apellido).Contains(texto) ||
                c.Dni.Contains(texto));
        }

        return await consulta
            .OrderBy(c => c.Apellido)
            .ThenBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        // Sin AsNoTracking: el servicio puede modificar el cliente y después
        // llamar a GuardarCambiosAsync().
        return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExisteAsync(int id)
    {
        // AnyAsync genera un SELECT con EXISTS: responde sí/no sin traer el registro.
        return await _context.Clientes.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> ExisteDniAsync(string dni, int? excluirId = null)
    {
        string dniBuscado = dni.Trim();
        IQueryable<Cliente> consulta = _context.Clientes.Where(c => c.Dni == dniBuscado);

        if (excluirId.HasValue)
        {
            consulta = consulta.Where(c => c.Id != excluirId.Value);
        }

        return await consulta.AnyAsync();
    }

    public async Task<bool> TieneTurnosAsync(int id)
    {
        return await _context.Turnos.AnyAsync(t => t.ClienteId == id);
    }

    public async Task<int> ContarAsync()
    {
        return await _context.Clientes.CountAsync();
    }

    public async Task AgregarAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }
}
