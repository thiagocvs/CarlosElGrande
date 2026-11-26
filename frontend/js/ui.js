// =====================================================================
// ui.js — Funciones de interfaz que comparten todas las pantallas:
// avisos, confirmaciones, modales, errores de formularios y formatos.
// =====================================================================

// ---------- Seguridad ----------

/**
 * Escapa un texto antes de insertarlo con innerHTML.
 * Evita que un dato cargado por el usuario (por ejemplo, un nombre con "<script>")
 * se interprete como HTML.
 */
export function escaparHtml(valor) {
  return String(valor ?? '')
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

// ---------- Avisos (mensajes de éxito y error) ----------

function contenedorAvisos() {
  let contenedor = document.getElementById('avisos');
  if (!contenedor) {
    contenedor = document.createElement('div');
    contenedor.id = 'avisos';
    contenedor.className = 'avisos';
    contenedor.setAttribute('aria-live', 'polite');
    document.body.append(contenedor);
  }
  return contenedor;
}

/** Muestra un mensaje flotante abajo a la derecha. tipo: 'exito' | 'error'. */
export function mostrarAviso(mensaje, tipo = 'exito') {
  const aviso = document.createElement('div');
  aviso.className = `aviso ${tipo}`;
  aviso.setAttribute('role', tipo === 'error' ? 'alert' : 'status');
  aviso.textContent = mensaje;
  contenedorAvisos().append(aviso);

  const duracion = tipo === 'error' ? 6000 : 3500;
  setTimeout(() => {
    aviso.classList.add('saliendo');
    setTimeout(() => aviso.remove(), 250);
  }, duracion);
}

// ---------- Confirmación ----------

/**
 * Muestra un cuadro de confirmación y devuelve una promesa con true (aceptó) o false.
 * Se usa antes de eliminar o cancelar.
 */
export function confirmar({ titulo, mensaje, textoAceptar = 'Aceptar', peligro = false }) {
  return new Promise((resolver) => {
    const dialogo = document.createElement('dialog');
    dialogo.className = 'modal modal-confirmar';
    dialogo.innerHTML = `
      <div class="modal-encabezado"><h2>${escaparHtml(titulo)}</h2></div>
      <div class="modal-cuerpo"><p>${escaparHtml(mensaje)}</p></div>
      <div class="modal-pie">
        <button type="button" class="btn btn-secundario" data-respuesta="no">Volver</button>
        <button type="button" class="btn ${peligro ? 'btn-peligro' : 'btn-primario'}" data-respuesta="si">${escaparHtml(textoAceptar)}</button>
      </div>`;
    document.body.append(dialogo);

    let respuesta = false;
    dialogo.addEventListener('click', (evento) => {
      const boton = evento.target.closest('[data-respuesta]');
      if (boton) {
        respuesta = boton.dataset.respuesta === 'si';
        dialogo.close();
      }
    });
    // "close" se dispara al aceptar, al volver o al presionar Escape.
    dialogo.addEventListener('close', () => {
      dialogo.remove();
      resolver(respuesta);
    });

    dialogo.showModal();
    dialogo.querySelector('[data-respuesta="no"]').focus();
  });
}

// ---------- Modales de formulario ----------

/** Conecta los botones con [data-cerrar] para que cierren el modal. */
export function prepararModal(dialogo) {
  dialogo.addEventListener('click', (evento) => {
    if (evento.target.closest('[data-cerrar]')) {
      dialogo.close();
    }
  });
}

// ---------- Errores de formularios ----------

/** Borra los mensajes de error de los campos y del recuadro general. */
export function limpiarErrores(formulario) {
  formulario.querySelectorAll('.campo-error').forEach((elemento) => (elemento.textContent = ''));
  formulario.querySelectorAll('[aria-invalid]').forEach((elemento) => elemento.removeAttribute('aria-invalid'));
  const alerta = formulario.querySelector('.form-alerta');
  if (alerta) alerta.innerHTML = '';
}

/**
 * Muestra los errores de la validación del frontend debajo de cada campo.
 * errores: objeto { nombreDelCampo: 'mensaje' }. Devuelve true si no hay errores.
 */
export function mostrarErroresCampos(formulario, errores) {
  limpiarErrores(formulario);
  const nombres = Object.keys(errores);

  for (const nombre of nombres) {
    const control = formulario.elements[nombre];
    if (!control) continue;
    control.setAttribute('aria-invalid', 'true');
    const mensaje = formulario.querySelector(`[data-error-de="${nombre}"]`);
    if (mensaje) mensaje.textContent = errores[nombre];
  }

  if (nombres.length > 0) {
    formulario.elements[nombres[0]]?.focus();
  }
  return nombres.length === 0;
}

/** Muestra en el recuadro del formulario los errores que devolvió la API (400 o 409). */
export function mostrarErrorApi(formulario, error) {
  const alerta = formulario.querySelector('.form-alerta');
  const lista = error.errores?.length ? error.errores : [error.message];

  if (!alerta) {
    mostrarAviso(lista.join(' '), 'error');
    return;
  }

  alerta.innerHTML = lista.length === 1
    ? escaparHtml(lista[0])
    : `<ul>${lista.map((mensaje) => `<li>${escaparHtml(mensaje)}</li>`).join('')}</ul>`;
}

// ---------- Fechas y horas ----------

/** Fecha de hoy en formato "aaaa-mm-dd" (hora local, como la usan los input type="date"). */
export function fechaHoy() {
  const hoy = new Date();
  const mes = String(hoy.getMonth() + 1).padStart(2, '0');
  const dia = String(hoy.getDate()).padStart(2, '0');
  return `${hoy.getFullYear()}-${mes}-${dia}`;
}

/** Hora actual en formato "HH:mm". */
export function horaActual() {
  const ahora = new Date();
  return `${String(ahora.getHours()).padStart(2, '0')}:${String(ahora.getMinutes()).padStart(2, '0')}`;
}

/**
 * "2026-12-03" → "jue 03/12/2026".
 * Se arma la fecha con año, mes y día por separado para que no la corra la zona horaria.
 */
export function formatearFecha(texto) {
  if (!texto) return '';
  const [anio, mes, dia] = texto.split('-').map(Number);
  const fecha = new Date(anio, mes - 1, dia);
  const diaSemana = fecha.toLocaleDateString('es-AR', { weekday: 'short' }).replace('.', '');
  return `${diaSemana} ${String(dia).padStart(2, '0')}/${String(mes).padStart(2, '0')}/${anio}`;
}

/** "10:00:00" → "10:00". */
export function formatearHora(texto) {
  return texto ? texto.slice(0, 5) : '';
}

/** Etiqueta de color para un estado de turno. */
export function etiquetaEstado(estado) {
  const clase = `estado estado-${String(estado).toLowerCase()}`;
  return `<span class="${clase}">${escaparHtml(estado)}</span>`;
}

// ---------- Utilidades ----------

/** Fila de tabla con un mensaje (cargando, vacío o error). */
export function filaMensaje(columnas, mensaje, esError = false) {
  return `<tr class="fila-mensaje${esError ? ' error' : ''}"><td colspan="${columnas}">${escaparHtml(mensaje)}</td></tr>`;
}

/** Ejecuta la función recién cuando el usuario deja de escribir durante "espera" ms. */
export function demorar(funcion, espera = 300) {
  let temporizador;
  return (...argumentos) => {
    clearTimeout(temporizador);
    temporizador = setTimeout(() => funcion(...argumentos), espera);
  };
}
