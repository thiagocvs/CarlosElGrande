namespace TurnoFacil.API.Entities;

/// <summary>
/// Profesional de la peluquería. Hereda Id, Nombre y Apellido de <see cref="Persona"/>
/// y agrega la especialidad.
/// Un profesional puede tener muchos turnos (relación 1 a N).
/// </summary>
public class Profesional : Persona
{
    public const int LongitudMaximaEspecialidad = 50;

    // ENCAPSULAMIENTO: lectura pública, escritura solo desde esta clase.
    public string Especialidad { get; private set; } = string.Empty;

    /// <summary>Turnos del profesional (propiedad de navegación de EF Core).</summary>
    public ICollection<Turno> Turnos { get; private set; } = new List<Turno>();

    /// <summary>Constructor privado sin parámetros: lo usa EF Core al leer de la base.</summary>
    private Profesional() { }

    /// <summary>Crea un profesional con todos sus datos.</summary>
    public Profesional(string nombre, string apellido, string especialidad)
    {
        Actualizar(nombre, apellido, especialidad);
    }

    /// <summary>Único punto para modificar los datos del profesional.</summary>
    public void Actualizar(string nombre, string apellido, string especialidad)
    {
        AsignarNombre(nombre, apellido);
        Especialidad = Limpiar(especialidad);
    }

    /// <summary>
    /// POLIMORFISMO: sobrescribe el método abstracto de Persona
    /// con las reglas propias del profesional.
    /// </summary>
    protected override void ValidarDatosPropios(List<string> errores)
    {
        // "La especialidad" es femenino; por eso no se reutiliza ValidarTextoObligatorio,
        // que arma el mensaje con "El ...".
        if (string.IsNullOrWhiteSpace(Especialidad))
        {
            errores.Add("La especialidad es obligatoria.");
        }
        else if (Especialidad.Length > LongitudMaximaEspecialidad)
        {
            errores.Add($"La especialidad no puede superar los {LongitudMaximaEspecialidad} caracteres.");
        }
    }

    /// <summary>
    /// POLIMORFISMO: el profesional se describe con su especialidad.
    /// Ejemplo: "Ana López — Colorista".
    /// </summary>
    public override string ObtenerDescripcion() => $"{NombreCompleto} — {Especialidad}";
}
