namespace TurnoFacil.API.Business.Services;

/// <summary>
/// Horario de atención de la peluquería (decisión D4): de 09:00 a 20:00.
/// Como cada turno dura 60 minutos, el último turno puede empezar a las 19:00.
/// Para cambiar el horario alcanza con modificar estas constantes.
/// </summary>
public static class HorarioAtencion
{
    public static readonly TimeOnly Apertura = new(9, 0);
    public static readonly TimeOnly Cierre = new(20, 0);

    /// <summary>Hora más tarde en la que puede empezar un turno (cierre − 60 minutos).</summary>
    public static readonly TimeOnly UltimoInicio = new(19, 0);

    /// <summary>Indica si un turno que empieza a esa hora entra completo en el horario.</summary>
    public static bool PermiteInicio(TimeOnly hora) => hora >= Apertura && hora <= UltimoInicio;
}
