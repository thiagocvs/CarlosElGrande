using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.DTOs.Clientes;

/// <summary>
/// Cliente tal como lo devuelve la API (salida).
/// No incluye la lista de turnos: así se evitan ciclos en el JSON
/// (Cliente → Turnos → Cliente → ...) y respuestas innecesariamente grandes.
/// </summary>
public class ClienteDto : PersonaDto
{
    public string Dni { get; }
    public string Telefono { get; }
    public string? Email { get; }

    public ClienteDto(Cliente cliente) : base(cliente)
    {
        Dni = cliente.Dni;
        Telefono = cliente.Telefono;
        Email = cliente.Email;
    }
}
