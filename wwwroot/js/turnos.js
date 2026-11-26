// =====================================================================
// turnos.js — Pantalla de turnos: tabla con filtros, alta, reprogramación,
// cambio de estado (confirmar, finalizar, cancelar) y eliminación.
// Consume /api/turnos, /api/clientes y /api/profesionales.
// =====================================================================
import { clientesApi, profesionalesApi, turnosApi } from './api.js';
import {
  confirmar, escaparHtml, etiquetaEstado, fechaHoy, filaMensaje, formatearFecha,
  formatearHora, horaActual, limpiarErrores, mostrarAviso, mostrarErrorApi,
  mostrarErroresCampos, prepararModal
} from './ui.js';

const COLUMNAS = 6;
const ICONO_ELIMINAR = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 7h16"/><path d="M10 11v6M14 11v6"/><path d="M6 7l1 13h10l1-13"/><path d="M9 7V4h6v3"/></svg>';
const HORA_APERTURA = '09:00';
const ULTIMO_INICIO = '19:00';   // el último turno termina a las 20:00

const cuerpoTabla = document.querySelector('#tabla-turnos tbody');
const contador = document.getElementById('contador');
const filtros = document.getElementById('filtros');
const filtroProfesional = document.getElementById('filtro-profesional');

const modal = document.getElementById('modal-turno');
const formulario = document.getElementById('form-turno');
const tituloModal = document.getElementById('titulo-modal-turno');
const botonGuardar = document.getElementById('btn-guardar');
const selectCliente = document.getElementById('turno-cliente');
const selectProfesional = document.getElementById('turno-profesional');

let turnos = [];
let clientes = [];
let profesionales = [];
let turnoEnEdicion = null;   // null = alta; objeto = reprogramación

prepararModal(modal);

// ---------- Carga inicial ----------

async function iniciar() {
  try {
    // Las dos listas se piden a la vez y se espera a que lleguen ambas.
    [clientes, profesionales] = await Promise.all([clientesApi.listar(), profesionalesApi.listar()]);
    completarSelectores();
  } catch (error) {
    mostrarAviso(error.message, 'error');
  }

  await cargarTurnos();

  // Desde el dashboard se llega con ?nuevo=1 para abrir el formulario directamente.
  if (new URLSearchParams(location.search).get('nuevo') === '1') {
    history.replaceState(null, '', 'turnos.html');
    abrirFormulario(null);
  }
}

function opciones(lista, textoVacio) {
  // "descripcion" la arma el backend con polimorfismo:
  // cliente → "Pérez, Juan — DNI 30111222"; profesional → "Ana López — Colorista".
  return `<option value="">${escaparHtml(textoVacio)}</option>` +
    lista.map((item) => `<option value="${item.id}">${escaparHtml(item.descripcion)}</option>`).join('');
}

function completarSelectores() {
  const valorFiltro = filtroProfesional.value;
  filtroProfesional.innerHTML = opciones(profesionales, 'Todos');
  filtroProfesional.value = valorFiltro;

  selectCliente.innerHTML = opciones(clientes, 'Seleccioná un cliente');
  selectProfesional.innerHTML = opciones(profesionales, 'Seleccioná un profesional');
}

// ---------- Listado con filtros ----------

async function cargarTurnos() {
  const valores = {
    fecha: filtros.elements.fecha.value,
    profesionalId: filtros.elements.profesionalId.value,
    estado: filtros.elements.estado.value
  };
  cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, 'Cargando…');

  try {
    turnos = await turnosApi.listar(valores);
    mostrarTurnos(valores);
  } catch (error) {
    cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, error.message, true);
    contador.textContent = '';
  }
}

function botonesSegunEstado(turno) {
  const botones = [];
  if (turno.estado === 'Pendiente') {
    botones.push(`<button type="button" class="btn btn-texto btn-chico" data-accion="confirmar" data-id="${turno.id}">Confirmar</button>`);
  }
  if (turno.estado === 'Confirmado') {
    botones.push(`<button type="button" class="btn btn-texto btn-chico" data-accion="finalizar" data-id="${turno.id}">Finalizar</button>`);
  }
  if (turno.esModificable) {
    botones.push(`<button type="button" class="btn btn-texto btn-chico" data-accion="editar" data-id="${turno.id}">Editar</button>`);
    botones.push(`<button type="button" class="btn btn-texto btn-chico peligro" data-accion="cancelar" data-id="${turno.id}">Cancelar</button>`);
  }
  botones.push(`<button type="button" class="btn btn-texto btn-chico btn-icono peligro" data-accion="eliminar" data-id="${turno.id}" title="Eliminar turno" aria-label="Eliminar turno">${ICONO_ELIMINAR}</button>`);
  return botones.join('');
}

function mostrarTurnos(valores) {
  contador.textContent = `${turnos.length} ${turnos.length === 1 ? 'turno' : 'turnos'}`;

  if (turnos.length === 0) {
    const hayFiltros = Object.values(valores).some((valor) => valor);
    cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, hayFiltros
      ? 'No hay turnos con esos filtros.'
      : 'Todavía no hay turnos registrados. Usá "Nuevo turno" para reservar el primero.');
    return;
  }

  cuerpoTabla.innerHTML = turnos.map((turno) => `
    <tr class="${turno.estado === 'Cancelado' ? 'fila-cancelada' : ''}">
      <td class="sin-corte"><span class="dato-principal">${escaparHtml(formatearFecha(turno.fecha))}</span></td>
      <td class="sin-corte">${escaparHtml(formatearHora(turno.hora))} – ${escaparHtml(formatearHora(turno.horaFin))}</td>
      <td>
        ${escaparHtml(turno.clienteNombre)}
        <span class="dato-secundario">DNI ${escaparHtml(turno.clienteDni)}</span>
      </td>
      <td>
        ${escaparHtml(turno.profesionalNombre)}
        <span class="dato-secundario">${escaparHtml(turno.profesionalEspecialidad)}</span>
      </td>
      <td class="sin-corte">${etiquetaEstado(turno.estado)}</td>
      <td class="sin-corte"><div class="acciones">${botonesSegunEstado(turno)}</div></td>
    </tr>`).join('');
}

// Cada cambio en un filtro vuelve a consultar la API.
filtros.addEventListener('change', cargarTurnos);
filtros.addEventListener('submit', (evento) => evento.preventDefault());
filtros.addEventListener('reset', () => setTimeout(cargarTurnos));   // después de que se limpian los campos
document.getElementById('btn-hoy').addEventListener('click', () => {
  filtros.elements.fecha.value = fechaHoy();
  cargarTurnos();
});

// ---------- Acciones de cada fila ----------

cuerpoTabla.addEventListener('click', async (evento) => {
  const boton = evento.target.closest('button[data-accion]');
  if (!boton) return;

  const turno = turnos.find((t) => t.id === Number(boton.dataset.id));
  if (!turno) return;

  switch (boton.dataset.accion) {
    case 'confirmar': await cambiarEstado(turno, 'Confirmado', 'Turno confirmado.'); break;
    case 'finalizar': await cambiarEstado(turno, 'Finalizado', 'Turno finalizado.'); break;
    case 'cancelar': await cancelarTurno(turno); break;
    case 'editar': abrirFormulario(turno); break;
    case 'eliminar': await eliminarTurno(turno); break;
  }
});

function describir(turno) {
  return `${turno.clienteNombre} con ${turno.profesionalNombre}, ${formatearFecha(turno.fecha)} a las ${formatearHora(turno.hora)}`;
}

async function cambiarEstado(turno, estado, mensajeExito) {
  try {
    await turnosApi.cambiarEstado(turno.id, estado);
    mostrarAviso(mensajeExito);
    await cargarTurnos();
  } catch (error) {
    mostrarAviso(error.message, 'error');
  }
}

async function cancelarTurno(turno) {
  const aceptado = await confirmar({
    titulo: 'Cancelar turno',
    mensaje: `¿Cancelar el turno de ${describir(turno)}? El horario quedará libre para otra reserva.`,
    textoAceptar: 'Cancelar turno',
    peligro: true
  });
  if (aceptado) {
    await cambiarEstado(turno, 'Cancelado', 'Turno cancelado. El horario quedó libre.');
  }
}

async function eliminarTurno(turno) {
  const aceptado = await confirmar({
    titulo: 'Eliminar turno',
    mensaje: `¿Eliminar definitivamente el turno de ${describir(turno)}? Para conservar el registro, usá "Cancelar".`,
    textoAceptar: 'Eliminar',
    peligro: true
  });
  if (!aceptado) return;

  try {
    await turnosApi.eliminar(turno.id);
    mostrarAviso('Turno eliminado.');
    await cargarTurnos();
  } catch (error) {
    mostrarAviso(error.message, 'error');
  }
}

// ---------- Formulario de alta y reprogramación ----------

document.getElementById('btn-nuevo').addEventListener('click', () => abrirFormulario(null));

function abrirFormulario(turno) {
  if (!turno && (clientes.length === 0 || profesionales.length === 0)) {
    mostrarAviso('Para reservar un turno primero tiene que haber al menos un cliente y un profesional registrados.', 'error');
    return;
  }

  turnoEnEdicion = turno;
  formulario.reset();
  limpiarErrores(formulario);

  const esAlta = turno === null;
  tituloModal.textContent = esAlta ? 'Nuevo turno' : 'Reprogramar turno';
  document.getElementById('campo-cliente').hidden = !esAlta;
  document.getElementById('campo-cliente-fijo').hidden = esAlta;

  formulario.elements.fecha.min = fechaHoy();   // no se puede elegir una fecha pasada

  if (!esAlta) {
    document.getElementById('cliente-fijo').textContent = `${turno.clienteNombre} — DNI ${turno.clienteDni}`;
    selectProfesional.value = String(turno.profesionalId);
    formulario.elements.fecha.value = turno.fecha;
    formulario.elements.hora.value = formatearHora(turno.hora);
  }

  modal.showModal();
  (esAlta ? selectCliente : selectProfesional).focus();
}

function leerFormulario() {
  const campos = formulario.elements;
  return {
    clienteId: campos.clienteId.value ? Number(campos.clienteId.value) : null,
    profesionalId: campos.profesionalId.value ? Number(campos.profesionalId.value) : null,
    fecha: campos.fecha.value || null,
    hora: campos.hora.value || null
  };
}

/** Validación del frontend (el backend vuelve a validar todo, incluida la disponibilidad). */
function validar(datos) {
  const errores = {};
  if (turnoEnEdicion === null && !datos.clienteId) errores.clienteId = 'Seleccioná un cliente.';
  if (!datos.profesionalId) errores.profesionalId = 'Seleccioná un profesional.';

  const hoy = fechaHoy();
  if (!datos.fecha) errores.fecha = 'La fecha es obligatoria.';
  else if (datos.fecha < hoy) errores.fecha = 'No se pueden reservar turnos en fechas pasadas.';

  // Las horas "HH:mm" se pueden comparar como texto.
  if (!datos.hora) errores.hora = 'La hora es obligatoria.';
  else if (datos.hora < HORA_APERTURA || datos.hora > ULTIMO_INICIO) {
    errores.hora = `Los turnos empiezan entre las ${HORA_APERTURA} y las ${ULTIMO_INICIO}.`;
  } else if (datos.fecha === hoy && datos.hora <= horaActual()) {
    errores.hora = 'Ese horario ya pasó.';
  }
  return errores;
}

formulario.addEventListener('submit', async (evento) => {
  evento.preventDefault();

  const datos = leerFormulario();
  if (!mostrarErroresCampos(formulario, validar(datos))) return;

  botonGuardar.disabled = true;
  try {
    if (turnoEnEdicion === null) {
      await turnosApi.crear(datos);
      mostrarAviso('Turno registrado.');
    } else {
      const { profesionalId, fecha, hora } = datos;
      await turnosApi.reprogramar(turnoEnEdicion.id, { profesionalId, fecha, hora });
      mostrarAviso('Turno reprogramado.');
    }
    modal.close();
    await cargarTurnos();
  } catch (error) {
    // 409: horario ocupado → el mensaje indica con qué turno se superpone.
    mostrarErrorApi(formulario, error);
  } finally {
    botonGuardar.disabled = false;
  }
});

iniciar();
