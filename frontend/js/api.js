// =====================================================================
// api.js — Comunicación con la API REST mediante fetch().
// Todas las pantallas usan estas funciones: así la URL base, los headers
// y el manejo de errores están escritos en un solo lugar.
// =====================================================================

// La API sirve esta carpeta (frontend/) en su misma dirección, por eso alcanza con una ruta relativa.
const URL_BASE = '/api';

/**
 * Error que devuelve la API. Lleva el código HTTP y la lista de errores
 * que manda el backend en formato ProblemDetails ({ title, detail, errores }).
 */
export class ErrorApi extends Error {
  constructor(mensaje, estado, errores = []) {
    super(mensaje);
    this.estado = estado;       // 400, 404, 409, 500... (0 = sin conexión)
    this.errores = errores;     // lista de mensajes en español
  }
}

/**
 * Hace una petición HTTP y devuelve el JSON de la respuesta.
 * Si la respuesta no es 2xx, lanza un ErrorApi con el mensaje del backend.
 */
async function pedir(metodo, ruta, cuerpo) {
  const opciones = { method: metodo, headers: { Accept: 'application/json' } };

  if (cuerpo !== undefined) {
    opciones.headers['Content-Type'] = 'application/json';
    opciones.body = JSON.stringify(cuerpo);
  }

  let respuesta;
  try {
    respuesta = await fetch(URL_BASE + ruta, opciones);
  } catch {
    // fetch solo falla así cuando no hay conexión con el servidor.
    throw new ErrorApi('No se pudo conectar con el servidor. Verificá que la API esté en ejecución.', 0);
  }

  // 204 No Content: operación correcta sin cuerpo (por ejemplo, DELETE).
  if (respuesta.status === 204) {
    return null;
  }

  const texto = await respuesta.text();
  let datos = null;
  if (texto) {
    try {
      datos = JSON.parse(texto);
    } catch {
      datos = null;
    }
  }

  if (!respuesta.ok) {
    const mensaje = datos?.detail || datos?.title || `Error ${respuesta.status} al comunicarse con el servidor.`;
    const errores = Array.isArray(datos?.errores) ? datos.errores : [];
    throw new ErrorApi(mensaje, respuesta.status, errores);
  }

  return datos;
}

/** Arma "?clave=valor&..." ignorando los valores vacíos. */
function consulta(parametros) {
  const busqueda = new URLSearchParams();
  for (const [clave, valor] of Object.entries(parametros)) {
    if (valor !== undefined && valor !== null && String(valor).trim() !== '') {
      busqueda.append(clave, String(valor).trim());
    }
  }
  const texto = busqueda.toString();
  return texto ? `?${texto}` : '';
}

// ----- Endpoints de cada recurso -----

export const clientesApi = {
  listar: (busqueda) => pedir('GET', `/clientes${consulta({ busqueda })}`),
  obtener: (id) => pedir('GET', `/clientes/${id}`),
  crear: (datos) => pedir('POST', '/clientes', datos),
  actualizar: (id, datos) => pedir('PUT', `/clientes/${id}`, datos),
  eliminar: (id) => pedir('DELETE', `/clientes/${id}`)
};

export const profesionalesApi = {
  listar: () => pedir('GET', '/profesionales'),
  obtener: (id) => pedir('GET', `/profesionales/${id}`),
  crear: (datos) => pedir('POST', '/profesionales', datos),
  actualizar: (id, datos) => pedir('PUT', `/profesionales/${id}`, datos),
  eliminar: (id) => pedir('DELETE', `/profesionales/${id}`)
};

export const turnosApi = {
  /** filtros: { fecha, profesionalId, estado } — todos opcionales. */
  listar: (filtros = {}) => pedir('GET', `/turnos${consulta(filtros)}`),
  obtener: (id) => pedir('GET', `/turnos/${id}`),
  crear: (datos) => pedir('POST', '/turnos', datos),
  reprogramar: (id, datos) => pedir('PUT', `/turnos/${id}`, datos),
  cambiarEstado: (id, estado) => pedir('PUT', `/turnos/${id}/estado`, { estado }),
  eliminar: (id) => pedir('DELETE', `/turnos/${id}`)
};

export const dashboardApi = {
  obtener: () => pedir('GET', '/dashboard')
};
