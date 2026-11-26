namespace TurnoFacil.API.Business.DTOs.Clientes;

/// <summary>
/// Datos que llegan en el cuerpo de POST /api/clientes y PUT /api/clientes/{id} (entrada).
/// No incluye el Id: al crear lo genera SQL Server y al modificar viene en la URL.
///
/// Las propiedades aceptan null a propósito: si falta un campo, la entidad Cliente
/// lo detecta en Validar() y responde con el mensaje en español. Así cada regla
/// está escrita en un solo lugar (la entidad) y no repetida con atributos.
/// </summary>
public class ClienteGuardarDto
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Dni { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
}
