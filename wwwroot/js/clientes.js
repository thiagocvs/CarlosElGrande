// =====================================================================
// clientes.js — Pantalla de clientes: listado, búsqueda, alta,
// modificación y baja. Consume /api/clientes.
// =====================================================================
import { clientesApi } from './api.js';
import {
  confirmar, demorar, escaparHtml, filaMensaje, limpiarErrores,
  mostrarAviso, mostrarErrorApi, mostrarErroresCampos, prepararModal
} from './ui.js';

const COLUMNAS = 5;
const cuerpoTabla = document.querySelector('#tabla-clientes tbody');
const buscador = document.getElementById('buscador');
const contador = document.getElementById('contador');
const modal = document.getElementById('modal-cliente');
const formulario = document.getElementById('form-cliente');
const tituloModal = document.getElementById('titulo-modal-cliente');
const botonGuardar = document.getElementById('btn-guardar');

let clientes = [];        // última lista recibida de la API
let idEnEdicion = null;   // null = alta; número = modificación

prepararModal(modal);

// ---------- Listado y búsqueda ----------

async function cargarClientes() {
  const busqueda = buscador.value.trim();
  cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, 'Cargando…');

  try {
    clientes = await clientesApi.listar(busqueda);
    mostrarClientes(busqueda);
  } catch (error) {
    cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, error.message, true);
    contador.textContent = '';
  }
}

function mostrarClientes(busqueda) {
  contador.textContent = `${clientes.length} ${clientes.length === 1 ? 'cliente' : 'clientes'}`;

  if (clientes.length === 0) {
    cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, busqueda
      ? `No se encontraron clientes para "${busqueda}".`
      : 'Todavía no hay clientes registrados. Usá "Nuevo cliente" para cargar el primero.');
    return;
  }

  cuerpoTabla.innerHTML = clientes.map((cliente) => `
    <tr>
      <td><span class="dato-principal">${escaparHtml(cliente.apellido)}, ${escaparHtml(cliente.nombre)}</span></td>
      <td>${escaparHtml(cliente.dni)}</td>
      <td>${escaparHtml(cliente.telefono)}</td>
      <td>${cliente.email ? escaparHtml(cliente.email) : '<span class="dato-secundario">—</span>'}</td>
      <td>
        <div class="acciones">
          <button type="button" class="btn btn-texto btn-chico" data-accion="editar" data-id="${cliente.id}">Editar</button>
          <button type="button" class="btn btn-texto btn-chico peligro" data-accion="eliminar" data-id="${cliente.id}">Eliminar</button>
        </div>
      </td>
    </tr>`).join('');
}

// Busca mientras se escribe, esperando 300 ms desde la última tecla.
buscador.addEventListener('input', demorar(cargarClientes, 300));

// ---------- Botones de cada fila (delegación de eventos) ----------

cuerpoTabla.addEventListener('click', async (evento) => {
  const boton = evento.target.closest('button[data-accion]');
  if (!boton) return;

  const cliente = clientes.find((c) => c.id === Number(boton.dataset.id));
  if (!cliente) return;

  if (boton.dataset.accion === 'editar') {
    abrirFormulario(cliente);
  } else if (boton.dataset.accion === 'eliminar') {
    await eliminarCliente(cliente);
  }
});

async function eliminarCliente(cliente) {
  const aceptado = await confirmar({
    titulo: 'Eliminar cliente',
    mensaje: `¿Eliminar a ${cliente.nombreCompleto} (DNI ${cliente.dni})? Esta acción no se puede deshacer.`,
    textoAceptar: 'Eliminar',
    peligro: true
  });
  if (!aceptado) return;

  try {
    await clientesApi.eliminar(cliente.id);
    mostrarAviso('Cliente eliminado.');
    await cargarClientes();
  } catch (error) {
    // 409: el cliente tiene turnos. El mensaje del backend lo explica.
    mostrarAviso(error.message, 'error');
  }
}

// ---------- Formulario de alta y modificación ----------

document.getElementById('btn-nuevo').addEventListener('click', () => abrirFormulario(null));

function abrirFormulario(cliente) {
  idEnEdicion = cliente ? cliente.id : null;
  tituloModal.textContent = cliente ? 'Modificar cliente' : 'Nuevo cliente';
  formulario.reset();
  limpiarErrores(formulario);

  if (cliente) {
    formulario.elements.nombre.value = cliente.nombre;
    formulario.elements.apellido.value = cliente.apellido;
    formulario.elements.dni.value = cliente.dni;
    formulario.elements.telefono.value = cliente.telefono;
    formulario.elements.email.value = cliente.email ?? '';
  }

  modal.showModal();
  formulario.elements.nombre.focus();
}

function leerFormulario() {
  const campos = formulario.elements;
  return {
    nombre: campos.nombre.value.trim(),
    apellido: campos.apellido.value.trim(),
    dni: campos.dni.value.trim(),
    telefono: campos.telefono.value.trim(),
    email: campos.email.value.trim() || null
  };
}

/**
 * Validación del frontend: avisa antes de enviar.
 * Son las mismas reglas que el backend, que vuelve a validar todo.
 */
function validar(datos) {
  const errores = {};
  if (!datos.nombre) errores.nombre = 'El nombre es obligatorio.';
  if (!datos.apellido) errores.apellido = 'El apellido es obligatorio.';

  if (!datos.dni) errores.dni = 'El DNI es obligatorio.';
  else if (!/^[0-9]{7,8}$/.test(datos.dni)) errores.dni = 'Debe tener 7 u 8 números, sin puntos.';

  const digitos = datos.telefono.replace(/[^0-9]/g, '').length;
  if (!datos.telefono) errores.telefono = 'El teléfono es obligatorio.';
  else if (!/^[0-9 +\-]+$/.test(datos.telefono) || digitos < 8 || digitos > 15) {
    errores.telefono = 'Solo números, espacios, + y -, con 8 a 15 dígitos.';
  }

  if (datos.email && !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(datos.email)) {
    errores.email = 'El email no tiene un formato válido.';
  }
  return errores;
}

formulario.addEventListener('submit', async (evento) => {
  evento.preventDefault();

  const datos = leerFormulario();
  if (!mostrarErroresCampos(formulario, validar(datos))) return;

  botonGuardar.disabled = true;
  try {
    if (idEnEdicion === null) {
      await clientesApi.crear(datos);
      mostrarAviso('Cliente registrado.');
    } else {
      await clientesApi.actualizar(idEnEdicion, datos);
      mostrarAviso('Cliente actualizado.');
    }
    modal.close();
    await cargarClientes();
  } catch (error) {
    // 400 (datos inválidos) o 409 (DNI repetido): se muestra dentro del formulario.
    mostrarErrorApi(formulario, error);
  } finally {
    botonGuardar.disabled = false;
  }
});

cargarClientes();
