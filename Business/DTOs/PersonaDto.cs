using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.DTOs;

/// <summary>
/// Datos comunes que la API devuelve de cualquier persona.
/// Replica la herencia del dominio: ClienteDto y ProfesionalDto heredan de esta clase.
///
/// POLIMORFISMO: el constructor recibe una referencia de tipo Persona y llama a
/// ObtenerDescripcion(). Si el objeto real es un Cliente devuelve "Pérez, Juan — DNI 30111222";
/// si es un Profesional, "Ana López — Colorista". Este código no pregunta de qué tipo es.
/// El frontend usa Descripcion en los selectores del formulario de turnos.
/// </summary>
public abstract class PersonaDto
{
    public int Id { get; }
    public string Nombre { get; }
    public string Apellido { get; }
    public string NombreCompleto { get; }
    public string Descripcion { get; }

    protected PersonaDto(Persona persona)
    {
        Id = persona.Id;
        Nombre = persona.Nombre;
        Apellido = persona.Apellido;
        NombreCompleto = persona.NombreCompleto;
        Descripcion = persona.ObtenerDescripcion();   // llamada polimórfica
    }
}
