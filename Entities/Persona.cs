namespace TurnoFacil.API.Entities;

/// <summary>
/// Clase base ABSTRACTA para Cliente y Profesional.
///
/// - HERENCIA: Cliente y Profesional heredan Id, Nombre, Apellido y el comportamiento común.
/// - ABSTRACCIÓN: no se puede hacer "new Persona()"; en la peluquería siempre se trata
///   de un cliente o de un profesional.
/// - ENCAPSULAMIENTO: los setters son protegidos, así que desde afuera no se pueden
///   modificar los datos; solo las clases hijas, a través de AsignarNombre().
/// - POLIMORFISMO: ValidarDatosPropios() y ObtenerDescripcion() son abstractos y cada
///   hija los implementa a su manera. Quien tenga una referencia de tipo Persona
///   ejecuta la versión del objeto real (Cliente o Profesional).
///
/// Persona NO es una tabla: EF Core solo registra Cliente y Profesional,
/// y cada una guarda en su propia tabla las columnas heredadas (decisión D2).
/// </summary>
public abstract class Persona
{
    public const int LongitudMaximaNombre = 50;

    public int Id { get; protected set; }
    public string Nombre { get; protected set; } = string.Empty;
    public string Apellido { get; protected set; } = string.Empty;

    /// <summary>Propiedad calculada: no se guarda en la base.</summary>
    public string NombreCompleto => $"{Nombre} {Apellido}";

    /// <summary>Constructor protegido: solo lo usan las clases hijas y EF Core.</summary>
    protected Persona() { }

    /// <summary>
    /// Valida los datos de la persona y devuelve la lista de errores
    /// (vacía si todo está bien).
    ///
    /// Patrón Template Method: este método define los pasos fijos
    /// (validar nombre y apellido) y delega en ValidarDatosPropios()
    /// la parte que cambia según el tipo de persona.
    /// </summary>
    public IReadOnlyList<string> Validar()
    {
        var errores = new List<string>();

        ValidarTextoObligatorio(Nombre, "nombre", LongitudMaximaNombre, errores);
        ValidarTextoObligatorio(Apellido, "apellido", LongitudMaximaNombre, errores);

        // Llamada polimórfica: se ejecuta la versión de Cliente o de Profesional.
        ValidarDatosPropios(errores);

        return errores;
    }

    /// <summary>Cada clase hija agrega aquí las validaciones de sus propios datos.</summary>
    protected abstract void ValidarDatosPropios(List<string> errores);

    /// <summary>Texto que identifica a la persona en listas y selectores.</summary>
    public abstract string ObtenerDescripcion();

    /// <summary>Asigna nombre y apellido limpiando los espacios sobrantes.</summary>
    protected void AsignarNombre(string nombre, string apellido)
    {
        Nombre = Limpiar(nombre);
        Apellido = Limpiar(apellido);
    }

    /// <summary>Quita los espacios del inicio y del final. Si el texto es null, devuelve "".</summary>
    protected static string Limpiar(string? texto) => (texto ?? string.Empty).Trim();

    /// <summary>Regla reutilizable: el texto es obligatorio y no supera el máximo.</summary>
    protected static void ValidarTextoObligatorio(string valor, string campo, int longitudMaxima, List<string> errores)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            errores.Add($"El {campo} es obligatorio.");
        }
        else if (valor.Length > longitudMaxima)
        {
            errores.Add($"El {campo} no puede superar los {longitudMaxima} caracteres.");
        }
    }
}
