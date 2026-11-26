# TurnoFácil — Documento de pruebas

> **Etapa 10 · Pruebas integrales.** Cómo se probó cada requisito del TP, qué resultado se esperaba y qué se obtuvo.
> Fecha: 26/11/2026

---

## 1. Resumen

| Nivel | Qué se prueba | Herramienta | Resultado |
|---|---|---|---|
| Compilación | Proyecto completo contra EF Core 8.0.34 y Swagger reales | `dotnet build` (advertencias tratadas como errores) | ✔ 0 errores, 0 advertencias |
| Entidades (POO) | Herencia, abstracción, encapsulamiento, polimorfismo, transiciones de estado | Programa de prueba en C# | ✔ 20/20 + 3 errores de compilación esperados |
| Repositorios (LINQ) | Búsqueda, filtros, superposición, conteos, guardar y eliminar | Programa de prueba en C# | ✔ 37/37 |
| Servicios de clientes y profesionales | Validaciones, DNI único, restricciones de borrado | Programa de prueba en C# | ✔ 23/23 |
| `TurnoService` y `DashboardService` | Reglas R1 a R13 con el reloj fijado | Programa de prueba en C# | ✔ 51/51 |
| API REST | Endpoints, métodos, códigos HTTP y formato de errores | Peticiones HTTP reales (Python) | ✔ 56/56 |
| Frontend | Las 4 pantallas usadas como lo haría la recepcionista | Chrome manejado por Playwright | ✔ 41/41 |
| Base de datos real | Tablas, claves, índices y restricciones en SQL Server | `backend/docs/sql/01-verificacion-esquema.sql` en SSMS | Ver sección 6 |
| **Total automatizado** | | | **✔ 231 comprobaciones** |

### Cómo se ejecutaron

- **Entorno de desarrollo asistido por IA:** las pruebas de C#, HTTP y navegador se ejecutaron sobre el **código real** del proyecto:
  - `Program.cs`, controllers, middleware, servicios, repositorios, entidades y el frontend (`frontend/`).
  - EF Core se reemplazó por un **sustituto en memoria** que imita su comportamiento: una copia de los datos por petición, cambios guardados solo con `SaveChanges`, IDENTITY, DNI único, claves foráneas y borrado restringido.
  - Desde ese entorno no se puede llegar al SQL Server de la PC del alumno.
- **PC del alumno (SQL Server Express real):**
  - Se generó y aplicó la migración `Inicial`.
  - Se revisó que crea exactamente las tablas, columnas, claves foráneas con `Restrict` e índices del diseño (ver Prompt 03 en `PROMPTS.md`).
  - Cada etapa compiló correctamente en Visual Studio.
  - La sección 6 lista las pruebas que conviene repetir con la base real antes de la defensa.

---

## 2. Requisitos del TP y cómo se probaron

| Requisito (sección 12 del enunciado) | Cómo se prueba | Resultado esperado | Pruebas | Estado |
|---|---|---|---|---|
| Los tres CRUD completos | Alta, consulta, búsqueda o filtro, modificación y baja por API y por pantalla | 201 / 200 / 204 y la tabla actualizada | C01–C14, P01–P06, T01–T25, FC1–FC10, FP1–FP5, FT3–FT14 | ✔ |
| Relaciones entre entidades | Turno con cliente y profesional (nombres en la respuesta); FK obligatorias | El turno muestra los datos relacionados; un Id inexistente se rechaza | T01, T02, T03, T16, FT1 | ✔ |
| Persistencia en SQL Server | Migración aplicada; script de verificación; recarga de pantalla | Datos guardados entre reinicios | Migración revisada; F03; sección 6 | ✔ / repetir en PC |
| Consultas LINQ | Búsqueda, filtros combinados, superposición, conteos, `Take` | Resultados exactos sobre datos conocidos | 37 de repositorios; C08, C09, T21–T24, D01, D02 | ✔ |
| Disponibilidad de profesionales | Misma hora, superposición parcial, contiguos, otro profesional | Choca solo si empiezan a menos de 60 min | T07–T11, FT4, FT5 | ✔ |
| Prevención de turnos superpuestos | Alta y reprogramación sobre horario ocupado | 409 con el turno que choca | T07–T09, T14, FT4, FT10 | ✔ |
| Modificación y cancelación | Reprogramar, cambiar profesional, cancelar, liberar horario | 200 y el horario liberado | T12–T17, FT9–FT12 | ✔ |
| Los cinco conceptos de POO | Ver sección 3 | — | O01–O05 | ✔ |
| Respuestas HTTP | Todas las pruebas de API verifican el código | 200, 201 (+`Location`), 204, 400, 404, 409 | 56 pruebas HTTP | ✔ |
| Validaciones y manejo de errores | Datos faltantes o inválidos en backend y frontend; JSON mal formado; API caída | Mensajes claros en español, sin enviar datos inválidos | C02–C06, P02, T02–T06, T18–T20, H01–H08, F02, F04, FV1, FT2 | ✔ |
| Comunicación frontend–backend | Peticiones `fetch` observadas en el navegador | GET, POST, PUT y DELETE a `/api/...` | F01, FC4, FT6, D03 | ✔ |

---

## 3. Conceptos de POO

| ID | Concepto | Cómo se prueba | Resultado esperado | Estado |
|---|---|---|---|---|
| O01 | Herencia | `Cliente` y `Profesional` usan `Id`, `Nombre`, `Apellido`, `NombreCompleto` y `Validar()` definidos en `Persona`; la migración crea esas columnas en ambas tablas | Atributos y comportamiento heredados | ✔ |
| O02 | Clase abstracta | Compilar `new Persona()` | Error CS0144: no se puede instanciar una clase abstracta | ✔ |
| O03 | Encapsulamiento | Compilar `turno.Estado = ...` y `cliente.Dni = ...` desde afuera; transiciones inválidas | Error CS0272 (set inaccesible); Cancelado → Confirmado lanza una excepción con mensaje | ✔ |
| O04 | Interfaz propia | `TurnosController` recibe `IGestorTurnos`; `Program.cs` registra `TurnoService` | La API funciona sin que el controller conozca la clase concreta | ✔ |
| O05 | Polimorfismo | El mismo `ValidadorPersona.Validar(Persona)` con un cliente y un profesional inválidos; `PersonaDto` con `ObtenerDescripcion()` | Mensajes distintos según el tipo real; "Pérez, Juan — DNI 30111222" frente a "Ana López — Colorista" | ✔ |

---

## 4. Pruebas de la API REST

Script: peticiones HTTP reales contra la API en ejecución. Los IDs coinciden con la sección 15 de la planificación; las H son pruebas extra de formato y errores. Se pueden repetir a mano con `backend/TurnoFacil.API/TurnoFacil.http`.

| ID | Prueba | Cómo | Resultado |
|---|---|---|---|
| C01 | Alta válida → 201 + Location | /api/clientes | ✔ OK |
| C02 | Sin nombre → 400 en español | /api/clientes | ✔ OK |
| C03 | DNI inválido → 400 | /api/clientes | ✔ OK |
| C04 | DNI repetido → 409 | /api/clientes | ✔ OK |
| C05 | Email inválido → 400 | /api/clientes | ✔ OK |
| C06 | Teléfono inválido → 400 | /api/clientes | ✔ OK |
| C07 | Listar → 200 ordenado | /api/clientes | ✔ OK |
| C08 | Buscar por apellido | /api/clientes | ✔ OK |
| C09 | Buscar por DNI | /api/clientes | ✔ OK |
| C10 | Id inexistente → 404 | /api/clientes | ✔ OK |
| C11 | Modificar → 200 | /api/clientes | ✔ OK |
| C12 | DNI de otro → 409 | /api/clientes | ✔ OK |
| C13 | Eliminar sin turnos → 204 y luego 404 | /api/clientes | ✔ OK |
| P01 | Alta → 201 + descripción | /api/profesionales | ✔ OK |
| P02 | Sin especialidad → 400 | /api/profesionales | ✔ OK |
| P03 | Listar / por Id / inexistente → 200/200/404 | /api/profesionales | ✔ OK |
| P04 | Modificar → 200 | /api/profesionales | ✔ OK |
| P05 | Eliminar sin turnos → 204 | /api/profesionales | ✔ OK |
| T01 | Alta válida → 201 Pendiente | /api/turnos | ✔ OK |
| T02 | Cliente inexistente → 400 | /api/turnos | ✔ OK |
| T03 | Profesional inexistente → 400 | /api/turnos | ✔ OK |
| T04 | Fecha pasada → 400 | /api/turnos | ✔ OK |
| T05 | Hoy 17:44 (pasada) → 400 | /api/turnos | ✔ OK |
| T06 | Fuera de horario → 400 | /api/turnos | ✔ OK |
| T07 | Misma hora mismo profesional → 409 | /api/turnos | ✔ OK |
| T08 | 10:30 → 409 | /api/turnos | ✔ OK |
| T09 | 09:30 → 409 | /api/turnos | ✔ OK |
| T10 | Contiguo 11:00 → 201 | /api/turnos | ✔ OK |
| T11 | Mismo horario otro profesional → 201 | /api/turnos | ✔ OK |
| T12 | Cancelar libera el horario → 200 y 201 | /api/turnos | ✔ OK |
| T13 | Reprogramar a libre → 200 | /api/turnos | ✔ OK |
| T14 | Reprogramar a ocupado → 409 (sin cambios) | /api/turnos | ✔ OK |
| T15 | Reprogramar sin cambios → 200 | /api/turnos | ✔ OK |
| T16 | Cambiar de profesional → 200 | /api/turnos | ✔ OK |
| T17 | Pendiente → Confirmado → Finalizado | /api/turnos | ✔ OK |
| T18 | Cancelado → Confirmado → 400 | /api/turnos | ✔ OK |
| T19 | Reprogramar finalizado → 400 | /api/turnos | ✔ OK |
| T20 | Estado inexistente → 400 | /api/turnos | ✔ OK |
| T21 | Filtro fecha | /api/turnos | ✔ OK |
| T22 | Filtro profesional | /api/turnos | ✔ OK |
| T23 | Filtro estado | /api/turnos | ✔ OK |
| T24 | Filtros combinados | /api/turnos | ✔ OK |
| T25 | Eliminar → 204 y luego 404 | /api/turnos | ✔ OK |
| C14 | Cliente con turnos → 409 | /api/clientes | ✔ OK |
| P06 | Profesional con turnos → 409 | /api/profesionales | ✔ OK |
| D01 | Dashboard → 200 con totales | GET /api/dashboard | ✔ OK |
| D02 | Próximos ordenados, activos, máx. 5 | GET /api/dashboard | ✔ OK |
| H01 | JSON con tipo incorrecto → 400 en español | Petición con datos mal formados | ✔ OK |
| H02 | JSON mal escrito → 400 | Petición con datos mal formados | ✔ OK |
| H03 | Cuerpo vacío → 400 | Petición con datos mal formados | ✔ OK |
| H04 | Filtro fecha inválida → 400 | Petición con datos mal formados | ✔ OK |
| H05 | Filtro estado inválido → 400 | Petición con datos mal formados | ✔ OK |
| H06 | Id no numérico → 404 | Petición con datos mal formados | ✔ OK |
| H07 | Hora inválida → 400 | Petición con datos mal formados | ✔ OK |
| H08 | Turno vacío → 400 con 4 errores | Petición con datos mal formados | ✔ OK |
| H09 | Swagger documenta los 4 controllers | Petición con datos mal formados | ✔ OK |

Ejemplo de respuesta 409 (T07):

```json
{
  "title": "Conflicto",
  "status": 409,
  "detail": "Ana López ya tiene un turno el 03/12/2026 de 10:00 a 11:00, que se superpone con el horario pedido (10:00 a 11:00).",
  "instance": "/api/turnos"
}
```

---

## 5. Pruebas del frontend (navegador)

Chrome manejado con Playwright: clics, formularios y lectura de lo que se ve en pantalla, igual que una persona.

| ID | Prueba | Cómo | Resultado |
|---|---|---|---|
| F04 | Formulario vacío: no envía y marca los campos | Navegador | ✔ OK |
| FV1 | Validación de formato en el navegador (DNI y teléfono) | Pantalla Clientes | ✔ OK |
| FC1 | DNI repetido: el 409 se muestra dentro del formulario | Pantalla Clientes | ✔ OK |
| FC2 | Alta de cliente desde la pantalla | Pantalla Clientes | ✔ OK |
| FS1 | Texto con HTML se muestra escapado (sin inyección) | Pantalla Clientes | ✔ OK |
| FC3 | Contador actualizado | Pantalla Clientes | ✔ OK |
| FC4 | Buscador por DNI (consulta la API mientras se escribe) | Pantalla Clientes | ✔ OK |
| FC5 | Búsqueda sin resultados muestra mensaje | Pantalla Clientes | ✔ OK |
| FC6 | Editar carga los datos en el formulario | Pantalla Clientes | ✔ OK |
| FC7 | Modificación de cliente | Pantalla Clientes | ✔ OK |
| FC8 | Confirmación: 'Volver' no elimina | Pantalla Clientes | ✔ OK |
| FC9 | Eliminar cliente sin turnos | Pantalla Clientes | ✔ OK |
| FC10 | Eliminar cliente con turnos → aviso de error 409 | Pantalla Clientes | ✔ OK |
| FP1 | Especialidad obligatoria (validación del navegador) | Pantalla Profesionales | ✔ OK |
| FP2 | Alta de profesional (tarjeta con iniciales) | Pantalla Profesionales | ✔ OK |
| FP3 | Modificación de profesional | Pantalla Profesionales | ✔ OK |
| FP4 | Eliminar profesional sin turnos | Pantalla Profesionales | ✔ OK |
| FP5 | Eliminar profesional con turnos → 409 | Pantalla Profesionales | ✔ OK |
| FT0 | Botón 'Nuevo turno' del inicio abre el formulario | Pantalla Turnos | ✔ OK |
| FT1 | Selectores con la descripción polimórfica | Pantalla Turnos | ✔ OK |
| FT2 | Hora fuera de horario: validación del navegador | Pantalla Turnos | ✔ OK |
| FT3 | Alta de turno desde la pantalla | Pantalla Turnos | ✔ OK |
| FT4 | Turno superpuesto: el 409 se muestra en el formulario | Pantalla Turnos | ✔ OK |
| FT5 | Turno contiguo (11:00) se registra | Pantalla Turnos | ✔ OK |
| FT6 | Filtro por fecha | Pantalla Turnos | ✔ OK |
| FT7 | Confirmar cambia la etiqueta de estado | Pantalla Turnos | ✔ OK |
| FT8 | Filtro por estado combinado con fecha | Pantalla Turnos | ✔ OK |
| FT9 | Reprogramar: cliente fijo y datos precargados | Pantalla Turnos | ✔ OK |
| FT10 | Reprogramar a horario ocupado → 409 | Pantalla Turnos | ✔ OK |
| FT11 | Reprogramar a horario libre | Pantalla Turnos | ✔ OK |
| FT12 | Cancelar turno (con confirmación) deja solo 'Eliminar' | Pantalla Turnos | ✔ OK |
| FT13 | Finalizar turno confirmado | Pantalla Turnos | ✔ OK |
| FT14 | Eliminar turno | Pantalla Turnos | ✔ OK |
| FT15 | 'Limpiar filtros' vuelve a mostrar todos | Pantalla Turnos | ✔ OK |
| FT16 | Botón 'Hoy' filtra por la fecha actual | Pantalla Turnos | ✔ OK |
| D03 | Tarjetas del inicio = datos de la API | Pantalla Inicio | ✔ OK |
| D04 | Tabla de próximos turnos | Pantalla Inicio | ✔ OK |
| F03 | Los datos siguen al recargar (vienen de la API) | Navegador | ✔ OK |
| F01 | El frontend usa GET, POST, PUT y DELETE vía fetch | Navegador | ✔ OK |
| F02 | Sin conexión con la API → mensaje claro | Navegador | ✔ OK |
| F05 | Sin errores de JavaScript en ninguna pantalla | Navegador | ✔ OK |

Además se revisaron capturas de las 4 pantallas en escritorio (1366 px) y en pantalla angosta (420 px). Por esa revisión se corrigieron dos problemas visuales (ver Prompt 08 en `PROMPTS.md`).

---

## 6. Pruebas para repetir en la PC con SQL Server (antes de la defensa)

Estas pruebas confirman la persistencia en la base real. Llevan unos 10 minutos.

| # | Paso | Resultado esperado |
|---|---|---|
| 1 | En SSMS, ejecutar `backend/docs/sql/01-verificacion-esquema.sql` (F5) | Tablas Clientes, Profesionales y Turnos sin tabla Personas; 2 FK con `NO_ACTION`; índices `IX_Clientes_Dni` (único) e `IX_Turnos_ProfesionalId_Fecha`; 4 mensajes "OK" en la pestaña Mensajes |
| 2 | Ejecutar la API (perfil `http`) | Se abre el inicio en `http://localhost:5298` con los contadores en 0 |
| 3 | Cargar 2 profesionales y 2 clientes desde las pantallas | Aparecen en las tablas y tarjetas; en SSMS, `SELECT * FROM Clientes` los muestra |
| 4 | Intentar un cliente con el mismo DNI | Mensaje "Ya existe un cliente registrado con el DNI …" |
| 5 | Reservar un turno a las 10:00 y otro con el mismo profesional a las 10:30 | El primero se registra; el segundo muestra el mensaje de superposición |
| 6 | Reservar con el mismo profesional a las 11:00, y con otro profesional a las 10:00 | Ambos se registran |
| 7 | Confirmar, finalizar y cancelar turnos desde la tabla | La etiqueta de estado cambia; en SSMS la columna `Estado` muestra el texto |
| 8 | Cancelar el turno de las 10:00 y reservar de nuevo a las 10:00 | Se registra: el cancelado no bloquea |
| 9 | Intentar eliminar un cliente con turnos | Aviso "No se puede eliminar al cliente … porque tiene turnos registrados." |
| 10 | Cerrar la API, volver a ejecutarla y recargar | Los datos siguen ahí (persistencia en SQL Server) |
| 11 | Abrir `/swagger` y probar `GET /api/dashboard` | 200 con los totales que muestra el inicio |

---

## 7. Limitaciones conocidas

- **Concurrencia:** si dos personas reservan el mismo horario en el mismo instante, ambas podrían pasar la verificación. Con un solo recepcionista no ocurre en la práctica. Si ocurriera con el DNI, el índice único de SQL Server lo impide y la API responde 409.
- **Mayúsculas y acentos en la búsqueda:** dependen de la intercalación de SQL Server. Con la intercalación por defecto (`..._CI_AS`), "pérez" encuentra "Pérez", pero "perez" no.
- **Zona horaria:** "ahora" se toma de la hora local del servidor (la PC donde corre la API).
