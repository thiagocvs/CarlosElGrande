using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Data.Repositories.Interfaces;

/// <summary>
/// Contrato de acceso a datos de clientes.
/// La capa Business depende de esta interfaz y no de la clase concreta,
/// así no sabe (ni le importa) que por detrás hay EF Core y SQL Server.
/// </summary>
public interface IClienteRepository
{
    /// <summary>
    /// Lista los clientes ordenados por apellido y nombre.
    /// Si se pasa un texto, filtra por nombre, apellido, nombre completo o DNI que lo contengan.
    /// </summary>
    Task<List<Cliente>> ObtenerTodosAsync(string? busqueda = null);

    /// <summary>Busca un cliente por Id. Devuelve null si no existe.</summary>
    Task<Cliente?> ObtenerPorIdAsync(int id);

    /// <summary>Indica si existe un cliente con ese Id.</summary>
    Task<bool> ExisteAsync(int id);

    /// <summary>
    /// Indica si el DNI ya está registrado.
    /// Al modificar un cliente se pasa su propio Id en excluirId, para no compararlo consigo mismo.
    /// </summary>
    Task<bool> ExisteDniAsync(string dni, int? excluirId = null);

    /// <summary>Indica si el cliente tiene turnos (en ese caso no se puede eliminar).</summary>
    Task<bool> TieneTurnosAsync(int id);

    /// <summary>Cantidad total de clientes (para el dashboard).</summary>
    Task<int> ContarAsync();

    /// <summary>Agrega un cliente nuevo y lo guarda. EF Core completa el Id generado.</summary>
    Task AgregarAsync(Cliente cliente);

    /// <summary>
    /// Guarda los cambios hechos a un cliente obtenido con ObtenerPorIdAsync.
    /// EF Core detecta qué propiedades cambiaron y genera el UPDATE solo con esas columnas.
    /// </summary>
    Task GuardarCambiosAsync();

    /// <summary>Elimina el cliente y guarda.</summary>
    Task EliminarAsync(Cliente cliente);
}
