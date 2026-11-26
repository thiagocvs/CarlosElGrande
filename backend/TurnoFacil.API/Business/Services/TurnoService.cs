using System.Globalization;
using TurnoFacil.API.Business.DTOs.Turnos;
using TurnoFacil.API.Business.Exceptions;
using TurnoFacil.API.Business.Interfaces;
using TurnoFacil.API.Data.Repositories.Interfaces;
using TurnoFacil.API.Entities;

namespace TurnoFacil.API.Business.Services;

/// <summary>
/// Implementación de la interfaz propia IGestorTurnos.
/// Acá está la lógica principal del sistema: el control de disponibilidad y reservas.
///
/// Reglas que aplica:
///   R1  cliente, profesional, fecha y hora son obligatorios
///   R2  el cliente debe existir                      → 400
///   R3  el profesional debe existir                  → 400
///   R4  no se reserva en fechas u horarios pasados   → 400
///   R5  la hora debe estar en el horario de atención → 400
///   R6  no se superponen turnos del mismo profesional → 409
///   R8  estados permitidos                           → 400
///   R9  transiciones de estado válidas (las controla la entidad Turno) → 400
///   R10 los cancelados no bloquean (lo resuelve la consulta del repositorio)
///   R11 al reprogramar se verifica todo de nuevo, sin chocar consigo mismo
///   R12 solo se reprograman turnos pendientes o confirmados (entidad Turno) → 400
/// </summary>
public class TurnoService : IGestorTurnos
{
    // Formatos de hora aceptados: "10:30" (input type="time"), "10:30:00" y "9:30".
    private static readonly string[] FormatosHora = { "HH:mm", "HH:mm:ss", "H:mm" };

    private readonly ITurnoRepository _turnos;
    private readonly IClienteRepository _clientes;
    private readonly IProfesionalRepository _profesionales;

    // Reloj del sistema. Se recibe por inyección (TimeProvider viene con .NET 8)
    // en lugar de usar DateTime.Now directamente, así las pruebas pueden fijar "ahora".
    private readonly TimeProvider _reloj;

    public TurnoService(
        ITurnoRepository turnos,
        IClienteRepository clientes,
        IProfesionalRepository profesionales,
        TimeProvider reloj)
    {
        _turnos = turnos;
        _clientes = clientes;
        _profesionales = profesionales;
        _reloj = reloj;
    }

    // ===================== Consultas =====================

    public async Task<List<TurnoDto>> ObtenerTurnosAsync(DateOnly? fecha, int? profesionalId, string? estado)
    {
        EstadoTurno? estadoFiltro = string.IsNullOrWhiteSpace(estado) ? null : ConvertirEstado(estado);

        List<Turno> turnos = await _turnos.ObtenerFiltradosAsync(fecha, profesionalId, estadoFiltro);
        return turnos.Select(t => new TurnoDto(t)).ToList();
    }

    public async Task<TurnoDto> ObtenerPorIdAsync(int id)
    {
        Turno turno = await BuscarExistenteAsync(id);
        return new TurnoDto(turno);
    }

    public async Task<bool> EstaDisponibleAsync(int profesionalId, DateOnly fecha, TimeOnly hora, int? excluirTurnoId = null)
    {
        Turno? superpuesto = await _turnos.BuscarSuperpuestoAsync(profesionalId, fecha, hora, excluirTurnoId);
        return superpuesto is null;
    }

    // ===================== Registrar =====================

    public async Task<TurnoDto> RegistrarAsync(TurnoCrearDto datos)
    {
        // R1 — Datos obligatorios. Se juntan todos los faltantes en un solo error.
        var errores = new List<string>();
        if (datos.ClienteId is null) errores.Add("Seleccioná un cliente.");
        if (datos.ProfesionalId is null) errores.Add("Seleccioná un profesional.");
        if (datos.Fecha is null) errores.Add("La fecha es obligatoria.");
        TimeOnly? horaLeida = LeerHora(datos.Hora, errores);

        if (errores.Count > 0)
        {
            throw new ReglaNegocioException(errores);
        }

        int clienteId = datos.ClienteId!.Value;
        DateOnly fecha = datos.Fecha!.Value;
        TimeOnly hora = horaLeida!.Value;

        // R2 — El cliente debe existir.
        if (!await _clientes.ExisteAsync(clienteId))
        {
            throw new ReglaNegocioException("El cliente indicado no existe.");
        }

        // R3 — El profesional debe existir (se trae completo para usar su nombre en los mensajes).
        Profesional profesional = await BuscarProfesionalAsync(datos.ProfesionalId!.Value);

        // R4 y R5 — Fecha futura y dentro del horario de atención.
        ValidarFechaYHora(fecha, hora);

        // R6 — Disponibilidad del profesional.
        await VerificarDisponibilidadAsync(profesional, fecha, hora, excluirTurnoId: null);

        // Todo correcto: se crea el turno. El constructor lo deja en estado Pendiente.
        var turno = new Turno(clienteId, profesional.Id, fecha, hora);
        await _turnos.AgregarAsync(turno);

        // Se vuelve a leer para devolverlo con los datos del cliente y del profesional.
        return await ObtenerPorIdAsync(turno.Id);
    }

    // ===================== Reprogramar =====================

    public async Task<TurnoDto> ReprogramarAsync(int id, TurnoReprogramarDto datos)
    {
        Turno turno = await BuscarExistenteAsync(id);

        var errores = new List<string>();
        if (datos.ProfesionalId is null) errores.Add("Seleccioná un profesional.");
        if (datos.Fecha is null) errores.Add("La fecha es obligatoria.");
        TimeOnly? horaLeida = LeerHora(datos.Hora, errores);

        if (errores.Count > 0)
        {
            throw new ReglaNegocioException(errores);
        }

        DateOnly fecha = datos.Fecha!.Value;
        TimeOnly hora = horaLeida!.Value;

        Profesional profesional = await BuscarProfesionalAsync(datos.ProfesionalId!.Value);

        // R12 — La entidad rechaza reprogramar un turno cancelado o finalizado.
        // El cambio queda en memoria: si una validación posterior falla, no se guarda.
        AplicarReglaDeDominio(() => turno.Reprogramar(profesional.Id, fecha, hora));

        // R11 — Se verifica todo de nuevo con los datos nuevos.
        ValidarFechaYHora(fecha, hora);
        await VerificarDisponibilidadAsync(profesional, fecha, hora, excluirTurnoId: turno.Id);

        await _turnos.GuardarCambiosAsync();

        return await ObtenerPorIdAsync(turno.Id);
    }

    // ===================== Cambiar estado =====================

    public async Task<TurnoDto> CambiarEstadoAsync(int id, TurnoEstadoDto datos)
    {
        Turno turno = await BuscarExistenteAsync(id);

        if (string.IsNullOrWhiteSpace(datos.Estado))
        {
            throw new ReglaNegocioException("El estado es obligatorio.");
        }

        // R8 — Solo estados permitidos.
        EstadoTurno nuevoEstado = ConvertirEstado(datos.Estado);

        // R9 — La entidad decide si la transición es válida (encapsulamiento).
        // Cambiar el estado no vuelve a verificar la disponibilidad: al cancelar,
        // el horario simplemente queda libre (R10).
        AplicarReglaDeDominio(() => turno.CambiarEstado(nuevoEstado));

        await _turnos.GuardarCambiosAsync();

        return new TurnoDto(turno);
    }

    // ===================== Eliminar =====================

    public async Task EliminarAsync(int id)
    {
        Turno turno = await BuscarExistenteAsync(id);
        await _turnos.EliminarAsync(turno);
    }

    // ===================== Métodos privados =====================

    private async Task<Turno> BuscarExistenteAsync(int id)
    {
        return await _turnos.ObtenerPorIdAsync(id)
            ?? throw new NotFoundException($"No existe un turno con Id {id}.");
    }

    private async Task<Profesional> BuscarProfesionalAsync(int profesionalId)
    {
        // D9: el profesional viene en el cuerpo, no en la URL → 400 y no 404.
        return await _profesionales.ObtenerPorIdAsync(profesionalId)
            ?? throw new ReglaNegocioException("El profesional indicado no existe.");
    }

    /// <summary>
    /// Convierte el texto de la hora a TimeOnly. Si falta o tiene mal formato, agrega el
    /// error a la lista y devuelve null. Se descartan los segundos (la columna es time(0)).
    /// </summary>
    private static TimeOnly? LeerHora(string? texto, List<string> errores)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            errores.Add("La hora es obligatoria.");
            return null;
        }

        if (!TimeOnly.TryParseExact(texto.Trim(), FormatosHora, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out TimeOnly hora))
        {
            errores.Add("La hora debe tener el formato HH:mm, por ejemplo 10:30.");
            return null;
        }

        return new TimeOnly(hora.Hour, hora.Minute);
    }

    /// <summary>R4 y R5: no en el pasado y dentro del horario de atención.</summary>
    private void ValidarFechaYHora(DateOnly fecha, TimeOnly hora)
    {
        var errores = new List<string>();

        if (!HorarioAtencion.PermiteInicio(hora))
        {
            errores.Add(
                $"La peluquería atiende de {Hora(HorarioAtencion.Apertura)} a {Hora(HorarioAtencion.Cierre)}: " +
                $"los turnos pueden empezar entre las {Hora(HorarioAtencion.Apertura)} y las {Hora(HorarioAtencion.UltimoInicio)}.");
        }

        DateTime ahora = _reloj.GetLocalNow().DateTime;
        if (fecha.ToDateTime(hora) <= ahora)
        {
            errores.Add("No se pueden reservar turnos en fechas u horarios pasados.");
        }

        if (errores.Count > 0)
        {
            throw new ReglaNegocioException(errores);
        }
    }

    /// <summary>R6: si hay un turno superpuesto, lanza ConflictoException (409) indicando cuál.</summary>
    private async Task VerificarDisponibilidadAsync(Profesional profesional, DateOnly fecha, TimeOnly hora, int? excluirTurnoId)
    {
        Turno? superpuesto = await _turnos.BuscarSuperpuestoAsync(profesional.Id, fecha, hora, excluirTurnoId);

        if (superpuesto is not null)
        {
            TimeOnly finExistente = superpuesto.Hora.AddMinutes(Turno.DuracionMinutos);
            TimeOnly finPedido = hora.AddMinutes(Turno.DuracionMinutos);

            throw new ConflictoException(
                $"{profesional.NombreCompleto} ya tiene un turno el {Fecha(fecha)} de " +
                $"{Hora(superpuesto.Hora)} a {Hora(finExistente)}, que se superpone con el horario pedido " +
                $"({Hora(hora)} a {Hora(finPedido)}).");
        }
    }

    /// <summary>R8: convierte el texto en un estado válido (sin distinguir mayúsculas).</summary>
    private static EstadoTurno ConvertirEstado(string texto)
    {
        string buscado = texto.Trim();

        foreach (EstadoTurno estado in Enum.GetValues<EstadoTurno>())
        {
            if (estado.ToString().Equals(buscado, StringComparison.OrdinalIgnoreCase))
            {
                return estado;
            }
        }

        throw new ReglaNegocioException(
            $"El estado '{buscado}' no es válido. Valores permitidos: {string.Join(", ", Enum.GetNames<EstadoTurno>())}.");
    }

    /// <summary>
    /// Ejecuta un método de la entidad Turno. Si la entidad rechaza la operación
    /// (InvalidOperationException), se convierte en un error 400 con el mismo mensaje.
    /// Entities no puede lanzar excepciones de Business porque no depende de esta capa.
    /// </summary>
    private static void AplicarReglaDeDominio(Action accion)
    {
        try
        {
            accion();
        }
        catch (InvalidOperationException ex)
        {
            throw new ReglaNegocioException(ex.Message);
        }
    }

    private static string Hora(TimeOnly hora) => hora.ToString("HH:mm", CultureInfo.InvariantCulture);

    private static string Fecha(DateOnly fecha) => fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
