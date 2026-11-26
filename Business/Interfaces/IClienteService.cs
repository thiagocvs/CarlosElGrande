using TurnoFacil.API.Business.DTOs.Clientes;

namespace TurnoFacil.API.Business.Interfaces;

/// <summary>
/// Contrato de la lógica de negocio de clientes.
/// El ClientesController (Etapa 6) depende de esta interfaz.
/// Los métodos lanzan NotFoundException (404), ReglaNegocioException (400)
/// o ConflictoException (409) cuando corresponde.
/// </summary>
public interface IClienteService
{
    /// <summary>Lista los clientes; si hay texto, filtra por nombre, apellido o DNI.</summary>
    Task<List<ClienteDto>> ObtenerTodosAsync(string? busqueda);

    /// <summary>Devuelve un cliente. Si no existe: NotFoundException.</summary>
    Task<ClienteDto> ObtenerPorIdAsync(int id);

    /// <summary>Crea un cliente. Datos inválidos: ReglaNegocioException. DNI repetido: ConflictoException.</summary>
    Task<ClienteDto> CrearAsync(ClienteGuardarDto datos);

    /// <summary>Modifica un cliente. Mismas reglas que al crear, más NotFoundException.</summary>
    Task<ClienteDto> ActualizarAsync(int id, ClienteGuardarDto datos);

    /// <summary>Elimina un cliente. Si tiene turnos: ConflictoException.</summary>
    Task EliminarAsync(int id);
}
