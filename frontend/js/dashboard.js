// =====================================================================
// dashboard.js — Pantalla de inicio.
// Pide el resumen a GET /api/dashboard y completa las tarjetas y la tabla.
// =====================================================================
import { dashboardApi } from './api.js';
import { escaparHtml, etiquetaEstado, filaMensaje, formatearFecha, formatearHora, mostrarAviso } from './ui.js';

const COLUMNAS = 5;
const cuerpoTabla = document.querySelector('#tabla-proximos tbody');

// Fecha de hoy en el encabezado, por ejemplo "jueves, 26 de noviembre de 2026".
const textoFecha = new Date().toLocaleDateString('es-AR', {
  weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'
});
document.getElementById('fecha-actual').textContent =
  textoFecha.charAt(0).toUpperCase() + textoFecha.slice(1);

async function cargarResumen() {
  cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, 'Cargando…');

  try {
    const resumen = await dashboardApi.obtener();

    document.getElementById('turnos-hoy').textContent = resumen.turnosHoy;
    document.getElementById('turnos-pendientes').textContent = resumen.turnosPendientes;
    document.getElementById('turnos-confirmados').textContent = resumen.turnosConfirmados;
    document.getElementById('total-clientes').textContent = resumen.totalClientes;
    document.getElementById('total-profesionales').textContent = resumen.totalProfesionales;

    mostrarProximos(resumen.proximosTurnos);
  } catch (error) {
    cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, error.message, true);
    mostrarAviso(error.message, 'error');
  }
}

function mostrarProximos(turnos) {
  if (turnos.length === 0) {
    cuerpoTabla.innerHTML = filaMensaje(COLUMNAS, 'No hay turnos pendientes ni confirmados próximamente.');
    return;
  }

  cuerpoTabla.innerHTML = turnos.map((turno) => `
    <tr>
      <td class="sin-corte"><span class="dato-principal">${escaparHtml(formatearFecha(turno.fecha))}</span></td>
      <td class="sin-corte">${escaparHtml(formatearHora(turno.hora))} – ${escaparHtml(formatearHora(turno.horaFin))}</td>
      <td>${escaparHtml(turno.clienteNombre)}</td>
      <td>
        ${escaparHtml(turno.profesionalNombre)}
        <span class="dato-secundario">${escaparHtml(turno.profesionalEspecialidad)}</span>
      </td>
      <td>${etiquetaEstado(turno.estado)}</td>
    </tr>`).join('');
}

cargarResumen();
