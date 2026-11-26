// =====================================================================
// profesionales.js — Pantalla de profesionales: tarjetas, alta,
// modificación y baja. Consume /api/profesionales.
// =====================================================================
import { profesionalesApi } from './api.js';
import {
  confirmar, escaparHtml, limpiarErrores, mostrarAviso,
  mostrarErrorApi, mostrarErroresCampos, prepararModal
} from './ui.js';

const grilla = document.getElementById('grilla-profesionales');
const contador = document.getElementById('contador');
const modal = document.getElementById('modal-profesional');
const formulario = document.getElementById('form-profesional');
const tituloModal = document.getElementById('titulo-modal-profesional');
const botonGuardar = document.getElementById('btn-guardar');

let profesionales = [];
let idEnEdicion = null;

prepararModal(modal);

// ---------- Listado ----------

async function cargarProfesionales() {
  grilla.innerHTML = '<div class="tarjeta vacio">Cargando…</div>';

  try {
    profesionales = await profesionalesApi.listar();
    mostrarProfesionales();
  } catch (error) {
    grilla.innerHTML = `<div class="tarjeta vacio error">${escaparHtml(error.message)}</div>`;
  }
}

/** Iniciales para el círculo de la tarjeta: "Ana López" → "AL". */
function iniciales(profesional) {
  return `${profesional.nombre.charAt(0)}${profesional.apellido.charAt(0)}`.toUpperCase();
}

function mostrarProfesionales() {
  const cantidad = profesionales.length;
  contador.textContent = cantidad === 0
    ? 'Equipo de la peluquería.'
    : `${cantidad} ${cantidad === 1 ? 'profesional' : 'profesionales'} en el equipo.`;

  if (cantidad === 0) {
    grilla.innerHTML = '<div class="tarjeta vacio">Todavía no hay profesionales. Usá "Nuevo profesional" para cargar el primero.</div>';
    return;
  }

  grilla.innerHTML = profesionales.map((profesional) => `
    <article class="tarjeta profesional">
      <div class="profesional-cabecera">
        <span class="avatar" aria-hidden="true">${escaparHtml(iniciales(profesional))}</span>
        <div>
          <h3>${escaparHtml(profesional.nombreCompleto)}</h3>
          <span class="chip">${escaparHtml(profesional.especialidad)}</span>
        </div>
      </div>
      <div class="profesional-acciones">
        <button type="button" class="btn btn-secundario btn-chico" data-accion="editar" data-id="${profesional.id}">Editar</button>
        <button type="button" class="btn btn-texto btn-chico peligro" data-accion="eliminar" data-id="${profesional.id}">Eliminar</button>
      </div>
    </article>`).join('');
}

grilla.addEventListener('click', async (evento) => {
  const boton = evento.target.closest('button[data-accion]');
  if (!boton) return;

  const profesional = profesionales.find((p) => p.id === Number(boton.dataset.id));
  if (!profesional) return;

  if (boton.dataset.accion === 'editar') {
    abrirFormulario(profesional);
  } else {
    await eliminarProfesional(profesional);
  }
});

async function eliminarProfesional(profesional) {
  const aceptado = await confirmar({
    titulo: 'Eliminar profesional',
    mensaje: `¿Eliminar a ${profesional.nombreCompleto}? Esta acción no se puede deshacer.`,
    textoAceptar: 'Eliminar',
    peligro: true
  });
  if (!aceptado) return;

  try {
    await profesionalesApi.eliminar(profesional.id);
    mostrarAviso('Profesional eliminado.');
    await cargarProfesionales();
  } catch (error) {
    mostrarAviso(error.message, 'error');   // 409 si tiene turnos
  }
}

// ---------- Formulario ----------

document.getElementById('btn-nuevo').addEventListener('click', () => abrirFormulario(null));

function abrirFormulario(profesional) {
  idEnEdicion = profesional ? profesional.id : null;
  tituloModal.textContent = profesional ? 'Modificar profesional' : 'Nuevo profesional';
  formulario.reset();
  limpiarErrores(formulario);

  if (profesional) {
    formulario.elements.nombre.value = profesional.nombre;
    formulario.elements.apellido.value = profesional.apellido;
    formulario.elements.especialidad.value = profesional.especialidad;
  }

  modal.showModal();
  formulario.elements.nombre.focus();
}

function validar(datos) {
  const errores = {};
  if (!datos.nombre) errores.nombre = 'El nombre es obligatorio.';
  if (!datos.apellido) errores.apellido = 'El apellido es obligatorio.';
  if (!datos.especialidad) errores.especialidad = 'La especialidad es obligatoria.';
  return errores;
}

formulario.addEventListener('submit', async (evento) => {
  evento.preventDefault();

  const campos = formulario.elements;
  const datos = {
    nombre: campos.nombre.value.trim(),
    apellido: campos.apellido.value.trim(),
    especialidad: campos.especialidad.value.trim()
  };
  if (!mostrarErroresCampos(formulario, validar(datos))) return;

  botonGuardar.disabled = true;
  try {
    if (idEnEdicion === null) {
      await profesionalesApi.crear(datos);
      mostrarAviso('Profesional registrado.');
    } else {
      await profesionalesApi.actualizar(idEnEdicion, datos);
      mostrarAviso('Profesional actualizado.');
    }
    modal.close();
    await cargarProfesionales();
  } catch (error) {
    mostrarErrorApi(formulario, error);
  } finally {
    botonGuardar.disabled = false;
  }
});

cargarProfesionales();
