using TurnoFacil.API.Business.DTOs.Clientes;
using TurnoFacil.API.Business.Exceptions;
using TurnoFacil.API.Business.Interfaces;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.Services;

/// <summary>
/// Reglas de negocio de clientes:
///   - datos obligatorios y formatos válidos (los valida la entidad mediante ValidadorPersona);
///   - DNI único;
///   - no se elimina un cliente con turnos (regla 10).
/// No conoce HTTP: informa los problemas con excepciones y el middleware elige el código.
/// </summary>
public class ClienteService : IClienteService
{
    // ENCAPSULAMIENTO: la dependencia se recibe por constructor y no se puede reemplazar.
    private readonly IClienteRepository _clientes;

    public ClienteService(IClienteRepository clientes)
    {
        _clientes = clientes;
    }

    public async Task<List<ClienteDto>> ObtenerTodosAsync(string? busqueda)
    {
        List<Cliente> lista = await _clientes.ObtenerTodosAsync(busqueda);

        // Select convierte cada entidad en su DTO (LINQ sobre la lista ya traída).
        return lista.Select(c => new ClienteDto(c)).ToList();
    }

    public async Task<ClienteDto> ObtenerPorIdAsync(int id)
    {
        Cliente cliente = await BuscarExistenteAsync(id);
        return new ClienteDto(cliente);
    }

    public async Task<ClienteDto> CrearAsync(ClienteGuardarDto datos)
    {
        // 1. Crear el objeto: el constructor limpia los espacios.
        var cliente = new Cliente(
            datos.Nombre ?? string.Empty,
            datos.Apellido ?? string.Empty,
            datos.Dni ?? string.Empty,
            datos.Telefono ?? string.Empty,
            datos.Email);

        // 2. Validar formatos (polimorfismo a través de Persona).
        ValidadorPersona.Validar(cliente);

        // 3. Validar contra la base: DNI único.
        await VerificarDniDisponibleAsync(cliente.Dni, excluirId: null);

        // 4. Guardar. Después de AgregarAsync, cliente.Id ya tiene el valor generado.
        await _clientes.AgregarAsync(cliente);

        return new ClienteDto(cliente);
    }

    public async Task<ClienteDto> ActualizarAsync(int id, ClienteGuardarDto datos)
    {
        Cliente cliente = await BuscarExistenteAsync(id);

        cliente.Actualizar(
            datos.Nombre ?? string.Empty,
            datos.Apellido ?? string.Empty,
            datos.Dni ?? string.Empty,
            datos.Telefono ?? string.Empty,
            datos.Email);

        ValidadorPersona.Validar(cliente);

        // Se excluye el propio Id: conservar su mismo DNI no es un conflicto.
        await VerificarDniDisponibleAsync(cliente.Dni, excluirId: id);

        // Si alguna validación falló, se lanzó una excepción y no se llega acá:
        // los cambios en memoria se descartan al terminar la petición.
        await _clientes.GuardarCambiosAsync();

        return new ClienteDto(cliente);
    }

    public async Task EliminarAsync(int id)
    {
        Cliente cliente = await BuscarExistenteAsync(id);

        // Regla 10. La base también lo impediría (DeleteBehavior.Restrict),
        // pero así se responde con un mensaje claro en lugar de un error de SQL Server.
        if (await _clientes.TieneTurnosAsync(id))
        {
            throw new ConflictoException(
                $"No se puede eliminar al cliente {cliente.NombreCompleto} porque tiene turnos registrados.");
        }

        await _clientes.EliminarAsync(cliente);
    }

    // ----- Métodos privados reutilizados -----

    private async Task<Cliente> BuscarExistenteAsync(int id)
    {
        return await _clientes.ObtenerPorIdAsync(id)
            ?? throw new NotFoundException($"No existe un cliente con Id {id}.");
    }

    private async Task VerificarDniDisponibleAsync(string dni, int? excluirId)
    {
        if (await _clientes.ExisteDniAsync(dni, excluirId))
        {
            throw new ConflictoException($"Ya existe un cliente registrado con el DNI {dni}.");
        }
    }
}
