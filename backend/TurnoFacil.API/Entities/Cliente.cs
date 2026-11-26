using System.Text.RegularExpressions;

namespace TurnoFacil.API.Entities;

/// <summary>
/// Cliente de la peluquería. Hereda Id, Nombre y Apellido de <see cref="Persona"/>
/// y agrega DNI, teléfono y email.
/// Un cliente puede tener muchos turnos (relación 1 a N).
/// </summary>
public class Cliente : Persona
{
    public const int LongitudMaximaDni = 8;
    public const int LongitudMaximaTelefono = 20;
    public const int LongitudMaximaEmail = 100;

    // Expresiones regulares de validación (se crean una sola vez).
    // Se usa [0-9] en lugar de \d porque \d también acepta dígitos de otros alfabetos.
    private static readonly Regex FormatoDni = new(@"^[0-9]{7,8}$");
    private static readonly Regex CaracteresTelefono = new(@"^[0-9 +\-]+$");
    private static readonly Regex FormatoEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    // ENCAPSULAMIENTO: lectura pública, escritura solo desde esta clase.
    public string Dni { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public string? Email { get; private set; }          // Opcional (decisión D7)

    /// <summary>Turnos del cliente (propiedad de navegación de EF Core).</summary>
    public ICollection<Turno> Turnos { get; private set; } = new List<Turno>();

    /// <summary>Constructor privado sin parámetros: lo usa EF Core al leer de la base.</summary>
    private Cliente() { }

    /// <summary>Crea un cliente con todos sus datos.</summary>
    public Cliente(string nombre, string apellido, string dni, string telefono, string? email)
    {
        Actualizar(nombre, apellido, dni, telefono, email);
    }

    /// <summary>
    /// Único punto para modificar los datos del cliente.
    /// Limpia espacios y normaliza el email a minúsculas.
    /// La validación se hace después con Validar().
    /// </summary>
    public void Actualizar(string nombre, string apellido, string dni, string telefono, string? email)
    {
        AsignarNombre(nombre, apellido);
        Dni = Limpiar(dni);
        Telefono = Limpiar(telefono);
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// POLIMORFISMO: sobrescribe el método abstracto de Persona
    /// con las reglas propias del cliente.
    /// </summary>
    protected override void ValidarDatosPropios(List<string> errores)
    {
        if (string.IsNullOrWhiteSpace(Dni))
        {
            errores.Add("El DNI es obligatorio.");
        }
        else if (!FormatoDni.IsMatch(Dni))
        {
            errores.Add("El DNI debe tener 7 u 8 números, sin puntos ni espacios.");
        }

        if (string.IsNullOrWhiteSpace(Telefono))
        {
            errores.Add("El teléfono es obligatorio.");
        }
        else
        {
            int cantidadDigitos = Telefono.Count(char.IsAsciiDigit);

            if (Telefono.Length > LongitudMaximaTelefono
                || !CaracteresTelefono.IsMatch(Telefono)
                || cantidadDigitos < 8
                || cantidadDigitos > 15)
            {
                errores.Add("El teléfono solo puede tener números, espacios, + y -, con entre 8 y 15 dígitos.");
            }
        }

        if (Email is not null
            && (Email.Length > LongitudMaximaEmail || !FormatoEmail.IsMatch(Email)))
        {
            errores.Add("El email no tiene un formato válido.");
        }
    }

    /// <summary>
    /// POLIMORFISMO: el cliente se describe con su DNI,
    /// así se distinguen dos clientes con el mismo nombre.
    /// Ejemplo: "Pérez, Juan — DNI 30111222".
    /// </summary>
    public override string ObtenerDescripcion() => $"{Apellido}, {Nombre} — DNI {Dni}";
}
