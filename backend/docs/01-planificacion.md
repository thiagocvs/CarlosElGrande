# TurnoFácil — Planificación técnica

> **Etapa 0 · Planificación** — Documento previo al desarrollo. No contiene código.
> Estado: **aprobado** el 26/11/2026, con las decisiones D1 a D15 tal como se recomendaron.
> Fecha: 26/11/2026

---

## Índice

1. [Problemática y solución](#1-problemática-y-solución)
2. [Alcance](#2-alcance)
3. [Modelo de entidades](#3-modelo-de-entidades)
4. [Herencia y clase abstracta](#4-herencia-y-clase-abstracta)
5. [Interfaces propias](#5-interfaces-propias)
6. [Encapsulamiento](#6-encapsulamiento)
7. [Polimorfismo](#7-polimorfismo)
8. [Reglas de negocio y validaciones](#8-reglas-de-negocio-y-validaciones)
9. [Definición de los tres CRUD](#9-definición-de-los-tres-crud)
10. [Endpoints REST](#10-endpoints-rest)
11. [Responsabilidades de cada capa](#11-responsabilidades-de-cada-capa)
12. [Estructura de carpetas y archivos](#12-estructura-de-carpetas-y-archivos)
13. [Flujo entre capas](#13-flujo-entre-capas)
14. [Plan de desarrollo por etapas](#14-plan-de-desarrollo-por-etapas)
15. [Estrategia de pruebas](#15-estrategia-de-pruebas)
16. [Decisiones técnicas pendientes](#16-decisiones-técnicas-pendientes)
17. [Verificación de requisitos del TP](#17-verificación-de-requisitos-del-tp)
18. [Ajustes durante el desarrollo](#18-ajustes-durante-el-desarrollo)

---

## 1. Problemática y solución

### Problemática

Una peluquería organiza sus turnos por WhatsApp, llamadas y anotaciones en papel. La información queda repartida entre varios lugares y nadie tiene una vista única de la agenda. Eso trae tres problemas concretos:

- **Reservas duplicadas o superpuestas:** dos clientes quedan citados con el mismo profesional a la misma hora.
- **Datos de clientes desordenados:** teléfonos y nombres anotados de distintas formas, clientes repetidos, sin forma rápida de buscarlos.
- **Poca visibilidad del día:** cuesta saber cuántos turnos hay hoy, cuáles están confirmados y cuáles se cancelaron.

### Solución

**TurnoFácil** es una aplicación web para la recepción de la peluquería. Centraliza en una base de datos SQL Server los clientes, los profesionales y los turnos, y aplica automáticamente las reglas de reserva:

- No deja reservar en el pasado.
- No deja superponer dos turnos del mismo profesional (cada turno dura 60 minutos).
- Libera el horario cuando un turno se cancela.
- Controla el ciclo de vida del turno (Pendiente → Confirmado → Finalizado, o Cancelado).

El backend es una API REST en ASP.NET Core .NET 8 con arquitectura por capas. El frontend es HTML, CSS y JavaScript sin frameworks, y consume la API con `fetch()`.

**Usuario:** una sola persona, el administrador o recepcionista. No hay inicio de sesión.

---

## 2. Alcance

### Incluido

| Módulo | Funcionalidades |
|---|---|
| Clientes | Alta, listado, consulta por ID, búsqueda por nombre/apellido o DNI, modificación y baja (solo si no tiene turnos). |
| Profesionales | Alta, listado, consulta por ID, modificación y baja (solo si no tiene turnos). |
| Turnos | Alta con control de disponibilidad, listado, consulta por ID, reprogramación (fecha, hora, profesional) con nuevo control, cambio de estado, baja y filtros por fecha, profesional y estado. |
| Dashboard | Total de clientes, total de profesionales, turnos del día, turnos pendientes, turnos confirmados y próximos turnos. |
| Validaciones | En backend (obligatorias) y en frontend (de apoyo a la experiencia de uso). |
| Manejo de errores | Respuestas HTTP con código correcto y mensaje claro, mostradas en pantalla. |
| Documentación | Planificación, registro de prompts y documento de pruebas en Markdown. |

### Excluido (a propósito)

- Inicio de sesión, usuarios, roles y autenticación (JWT u otra).
- Frameworks de frontend (React, Angular, Vue) y librerías CSS (Bootstrap).
- Turnos de duración variable: todos duran 60 minutos.
- Agenda semanal por profesional, francos o vacaciones.
- Catálogo de servicios, precios, cobros o facturación.
- Notificaciones por WhatsApp, SMS o email.
- Reportes, estadísticas avanzadas, exportación a Excel o PDF.
- Paginación, multi-sucursal, borrado lógico y despliegue en la nube.
- Control de concurrencia entre dos recepcionistas reservando en el mismo segundo (ver limitación en la sección 8.4).

---

## 3. Modelo de entidades

### 3.1 Diagrama

```
                 ┌────────────────────────┐
                 │  «abstract» Persona    │
                 │  Id         : int      │
                 │  Nombre     : string   │
                 │  Apellido   : string   │
                 │  NombreCompleto (calc) │
                 └───────────▲────────────┘
                     hereda  │  hereda
            ┌────────────────┴────────────────┐
┌───────────┴───────────┐         ┌───────────┴───────────┐
│ Cliente               │         │ Profesional           │
│ Dni       : string    │         │ Especialidad : string │
│ Telefono  : string    │         │ Turnos : ICollection  │
│ Email     : string    │         └───────────┬───────────┘
│ Turnos : ICollection  │                     │ 1
└───────────┬───────────┘                     │
            │ 1                               │
            │            N ┌──────────────────┴────┐ N
            └──────────────┤ Turno                 ├─────
                           │ Id            : int   │
                           │ ClienteId     : int FK│
                           │ ProfesionalId : int FK│
                           │ Fecha     : DateOnly  │
                           │ Hora      : TimeOnly  │
                           │ Estado : EstadoTurno  │
                           └───────────────────────┘

«enum» EstadoTurno: Pendiente | Confirmado | Cancelado | Finalizado
```

### 3.2 Persona (abstracta, no es tabla)

| Propiedad | Tipo C# | Reglas |
|---|---|---|
| Id | `int` | Clave primaria, autoincremental en cada tabla hija. |
| Nombre | `string` | Obligatorio, máx. 50 caracteres, sin espacios al inicio ni al final. |
| Apellido | `string` | Obligatorio, máx. 50 caracteres. |
| NombreCompleto | `string` (solo lectura, calculada) | `Nombre + " " + Apellido`. No se guarda en la base. |

### 3.3 Cliente → tabla `Clientes`

| Propiedad | Tipo C# | Tipo SQL Server | Reglas |
|---|---|---|---|
| Id | `int` | `int IDENTITY` PK | — |
| Nombre | `string` | `nvarchar(50)` NOT NULL | Heredada. |
| Apellido | `string` | `nvarchar(50)` NOT NULL | Heredada. |
| Dni | `string` | `varchar(8)` NOT NULL, **índice único** | Solo números, 7 u 8 dígitos. |
| Telefono | `string` | `varchar(20)` NOT NULL | Dígitos, espacios, `+` y `-`; entre 8 y 15 dígitos. |
| Email | `string?` | `nvarchar(100)` NULL | Opcional (ver D7); si se carga, formato válido. |
| Turnos | `ICollection<Turno>` | — | Propiedad de navegación (1 cliente → N turnos). |

> El DNI se guarda como texto y no como número porque no se hacen cuentas con él y así se valida su formato más fácil.

### 3.4 Profesional → tabla `Profesionales`

| Propiedad | Tipo C# | Tipo SQL Server | Reglas |
|---|---|---|---|
| Id | `int` | `int IDENTITY` PK | — |
| Nombre | `string` | `nvarchar(50)` NOT NULL | Heredada. |
| Apellido | `string` | `nvarchar(50)` NOT NULL | Heredada. |
| Especialidad | `string` | `nvarchar(50)` NOT NULL | Obligatoria. Texto libre, por ejemplo "Corte", "Colorista", "Barbería". |
| Turnos | `ICollection<Turno>` | — | Navegación (1 profesional → N turnos). |

### 3.5 Turno → tabla `Turnos`

| Propiedad | Tipo C# | Tipo SQL Server | Reglas |
|---|---|---|---|
| Id | `int` | `int IDENTITY` PK | — |
| ClienteId | `int` | `int` NOT NULL, **FK → Clientes(Id)** | El cliente debe existir. |
| Cliente | `Cliente` | — | Navegación. |
| ProfesionalId | `int` | `int` NOT NULL, **FK → Profesionales(Id)** | El profesional debe existir. |
| Profesional | `Profesional` | — | Navegación. |
| Fecha | `DateOnly` | `date` NOT NULL | No anterior a hoy. |
| Hora | `TimeOnly` | `time` NOT NULL | Dentro del horario de atención (D4). |
| Estado | `EstadoTurno` (enum) | `varchar(20)` NOT NULL | Se guarda como texto ("Pendiente"). Valor inicial: Pendiente. |

**Propiedades calculadas (no se guardan):** `Inicio` (Fecha + Hora), `Fin` (Inicio + 60 min), `BloqueaDisponibilidad` (verdadero si el estado no es Cancelado) y `EsModificable` (verdadero si está Pendiente o Confirmado).

### 3.6 Relaciones y configuración en EF Core

- **Cliente 1 — N Turno** y **Profesional 1 — N Turno**, configuradas con Fluent API en clases de configuración separadas.
- Las dos FK usan **`DeleteBehavior.Restrict`**: SQL Server rechaza borrar un cliente o profesional con turnos. Es una segunda barrera, además del control del servicio (regla 10).
- **Índice único** sobre `Clientes.Dni`.
- **Índice compuesto** sobre `Turnos(ProfesionalId, Fecha)`: la consulta de disponibilidad siempre filtra por esas dos columnas.
- `Estado` se guarda como texto con una conversión del enum, así la tabla se entiende a simple vista desde SQL Server Management Studio.

---

## 4. Herencia y clase abstracta

### Qué problema resuelve

Cliente y Profesional comparten datos (Id, Nombre, Apellido) y comportamiento: armar el nombre completo, limpiar espacios y validar que nombre y apellido estén cargados. Sin herencia, ese código estaría duplicado en las dos clases y cualquier cambio habría que hacerlo dos veces.

### Diseño

- **`Persona` es abstracta** porque en la peluquería no existe "una persona" a secas: siempre es un cliente o un profesional. Ser abstracta impide escribir `new Persona(...)`, y eso refleja la realidad del dominio.
- `Persona` contiene:
  - Las propiedades comunes `Id`, `Nombre`, `Apellido` y la calculada `NombreCompleto`.
  - Un método protegido para asignar nombre y apellido, que limpia espacios. Solo lo usan las clases hijas.
  - Un método público `Validar()` que revisa los datos comunes y después llama a un método abstracto `ValidarDatosPropios(...)`. Cada hija lo implementa con sus propias reglas (patrón *Template Method*).
  - Un método abstracto `ObtenerDescripcion()` que cada hija resuelve a su manera (se usa en el polimorfismo, sección 7).
- **`Cliente : Persona`** agrega Dni, Telefono, Email y sus validaciones.
- **`Profesional : Persona`** agrega Especialidad y su validación.

### Cómo se mapea a la base

La herencia existe **solo en C#**. En EF Core se registran únicamente `Cliente` y `Profesional`, y cada una tiene su propia tabla con las columnas heredadas. `Persona` no genera tabla (ver la decisión D2, con las alternativas TPH y TPC explicadas).

---

## 5. Interfaces propias

### 5.1 `IGestorTurnos` (la interfaz principal del TP)

**Qué problema resuelve:** define un contrato con todo lo que se puede hacer con un turno. El `TurnosController` depende de la interfaz y no de la clase concreta `TurnoService`. Así el controller no sabe ni le importa cómo se verifica la disponibilidad o cómo se guarda el turno: solo pide la operación.

**Operaciones del contrato:**

| Operación | Descripción |
|---|---|
| Obtener turnos filtrados | Lista con filtros opcionales de fecha, profesional y estado. |
| Obtener turno por ID | Devuelve el turno o informa que no existe. |
| Registrar turno | Valida cliente, profesional, fecha y disponibilidad. Crea el turno en estado Pendiente. |
| Reprogramar turno | Cambia fecha, hora o profesional y vuelve a verificar la disponibilidad. |
| Cambiar estado | Confirmar, cancelar o finalizar, respetando las transiciones permitidas. |
| Eliminar turno | Borra el registro. |
| Verificar disponibilidad | Indica si un profesional está libre en una fecha y hora. Puede excluir un turno, para no chocar consigo mismo al reprogramar. |

Se ubica en `Business/Interfaces/IGestorTurnos.cs` y la implementa `TurnoService`.

### 5.2 Interfaces de soporte (necesarias para la inyección de dependencias)

| Interfaz | La implementa | Para qué sirve |
|---|---|---|
| `IClienteService` | `ClienteService` | Contrato de la lógica de clientes. |
| `IProfesionalService` | `ProfesionalService` | Contrato de la lógica de profesionales. |
| `IDashboardService` | `DashboardService` | Contrato del resumen del dashboard. |
| `IClienteRepository` | `ClienteRepository` | Acceso a datos de clientes. |
| `IProfesionalRepository` | `ProfesionalRepository` | Acceso a datos de profesionales. |
| `ITurnoRepository` | `TurnoRepository` | Acceso a datos de turnos, incluida la consulta de superposición. |

Todas se registran en `Program.cs` con `AddScoped`. Cada capa conoce solo la interfaz de la capa siguiente: si mañana cambia la forma de guardar los datos, los servicios no se tocan.

---

## 6. Encapsulamiento

### Qué problema resuelve

Evita que cualquier parte del sistema deje un objeto en un estado inválido. Por ejemplo, que un turno pase de Cancelado a Confirmado, que se cree un turno directamente como Finalizado o que se guarde un nombre con espacios sobrantes.

### Cómo se aplica

| Clase | Mecanismo | Efecto |
|---|---|---|
| `Persona` | Propiedades con `get` público y `set` protegido o privado. Método protegido para asignar nombre y apellido. | Nadie de afuera puede escribir `cliente.Nombre = ""`. Los datos entran solo por métodos que limpian y controlan. |
| `Cliente` / `Profesional` | Constructor con los datos obligatorios y método `Actualizar(...)` para modificar. | Un cliente se crea completo. La modificación pasa siempre por el mismo punto. |
| `Turno` | `Estado` con `private set`. El constructor fija siempre el estado **Pendiente**. | El estado solo cambia con los métodos del turno. |
| `Turno` | Métodos `Confirmar()`, `Cancelar()`, `Finalizar()` y `Reprogramar(...)`. | Cada método revisa que la transición sea válida y, si no lo es, lanza una excepción con un mensaje claro. |
| Todas | Constructor privado sin parámetros para EF Core. | EF puede reconstruir el objeto desde la base, pero el resto del código está obligado a usar el constructor con datos. |
| Servicios | Campos `private readonly` para los repositorios inyectados. | Las dependencias no se pueden reemplazar desde afuera. |

### Transiciones de estado permitidas

```
              Confirmar()            Finalizar()
 Pendiente ───────────────► Confirmado ───────────► Finalizado
     │                          │
     │ Cancelar()               │ Cancelar()
     ▼                          ▼
 Cancelado ◄────────────────────┘

 Cancelado y Finalizado son estados finales: no cambian más.
 Reprogramar() solo se permite en Pendiente o Confirmado.
```

---

## 7. Polimorfismo

### Qué problema resuelve

Los servicios de clientes y de profesionales necesitan validar y describir personas. Con polimorfismo se escribe **un solo código que trabaja con referencias de tipo `Persona`**, y en tiempo de ejecución se ejecuta la versión de `Cliente` o la de `Profesional` según el objeto real.

### Uso 1 — Validación (polimorfismo con método abstracto)

- `Persona.Validar()` revisa Nombre y Apellido y luego llama a `ValidarDatosPropios(...)`, que es abstracto.
  - En **Cliente**, la sobrescritura revisa el formato del DNI, el teléfono y el email.
  - En **Profesional**, la sobrescritura revisa que la especialidad esté cargada y no supere 50 caracteres.
- En Business existe un único helper `ValidadorPersona` que recibe una **`Persona`**, llama a `Validar()` y, si hay errores, lanza una excepción con todos los mensajes juntos.
- `ClienteService` y `ProfesionalService` usan ese mismo helper. El helper no pregunta de qué tipo es la persona ni usa `if (persona is Cliente)`: el polimorfismo resuelve a qué versión llamar.

### Uso 2 — Descripción para mostrar (método abstracto sobrescrito)

- `ObtenerDescripcion()`:
  - **Cliente** → `"Pérez, Juan — DNI 30111222"`. Permite distinguir a dos clientes con el mismo nombre.
  - **Profesional** → `"Ana López — Colorista"`. Muestra la especialidad al elegir.
- Un único método de mapeo recibe una `Persona` y arma el elemento `{ id, descripcion }` que usan los `<select>` del formulario de turnos. Sirve igual para clientes y profesionales.

### Qué se puede mostrar en la defensa

Que el helper y el mapeo tienen un parámetro `Persona`, que se les pasa un `Cliente` o un `Profesional`, y que el resultado cambia sin ningún `if` de tipo. Esa es la definición de polimorfismo por sobrescritura.

---

## 8. Reglas de negocio y validaciones

### 8.1 Reglas de turnos (todas en `TurnoService`)

| # | Regla | Dónde se valida | Respuesta si falla |
|---|---|---|---|
| R1 | Cliente, profesional, fecha y hora son obligatorios. | DTO con atributos y servicio | 400 |
| R2 | El cliente debe existir. | `TurnoService` → `IClienteRepository` | 400 "El cliente indicado no existe" (D9) |
| R3 | El profesional debe existir. | `TurnoService` → `IProfesionalRepository` | 400 "El profesional indicado no existe" (D9) |
| R4 | No se reserva en el pasado: fecha + hora debe ser posterior a ahora. | `TurnoService` | 400 |
| R5 | La hora debe estar dentro del horario de atención (D4). | `TurnoService` | 400 |
| R6 | No se superponen dos turnos del mismo profesional. | `TurnoService` → `ITurnoRepository` | **409** |
| R7 | Un profesional puede tener varios turnos si no se superponen. | Consecuencia de R6 | — |
| R8 | Estados válidos: Pendiente, Confirmado, Cancelado, Finalizado. | Enum y DTO | 400 |
| R9 | Las transiciones de estado siguen el diagrama de la sección 6. | Métodos de `Turno` | 400 |
| R10 | Los turnos cancelados no bloquean la disponibilidad. | Consulta de superposición | — |
| R11 | Al reprogramar se verifica todo de nuevo (R3 a R6), excluyendo el propio turno. | `TurnoService` | 400 / 409 |
| R12 | Solo se reprograman turnos Pendientes o Confirmados. | `Turno.Reprogramar()` | 400 |
| R13 | No se borra un cliente o profesional con turnos asociados. | Servicio + `DeleteBehavior.Restrict` | **409** |

### 8.2 Cómo se detecta la superposición

Como todos los turnos duran 60 minutos, dos turnos del mismo profesional **en la misma fecha** se superponen cuando sus horas de inicio están a menos de 60 minutos de distancia.

```
Nuevo turno a las 10:00 → ocupa de 10:00 a 11:00

Existente 09:00 (09:00–10:00) → NO se superpone (termina justo cuando empieza el nuevo)
Existente 09:30 (09:30–10:30) → SÍ se superpone
Existente 10:00               → SÍ se superpone
Existente 10:59               → SÍ se superpone
Existente 11:00 (11:00–12:00) → NO se superpone
```

Condición que usa la consulta LINQ en `TurnoRepository`:

> existe algún turno con **el mismo ProfesionalId**, **la misma Fecha**, **Estado distinto de Cancelado**, **Id distinto del turno que se está editando** y **Hora mayor que (horaNueva − 60 min) y menor que (horaNueva + 60 min)**.

Los límites (hora − 60 y hora + 60) se calculan en C# antes de la consulta. Así EF Core traduce a SQL solo comparaciones simples. La consulta usa `AnyAsync`, que devuelve verdadero o falso sin traer los registros.

> Con el horario de atención acotado (D4) no hay turnos que crucen la medianoche, y el cálculo de los límites no tiene casos raros.

### 8.3 Validaciones generales

| Validación | Backend | Frontend |
|---|---|---|
| Campos obligatorios | Atributos `[Required]` en los DTOs + `Validar()` de la entidad | `required` en los inputs + chequeo en JS antes del `fetch` |
| DNI: 7 u 8 dígitos | Regex en `Cliente.ValidarDatosPropios` | `pattern="\d{7,8}"` |
| DNI único | `ClienteService` consulta el repositorio (excluyendo el propio ID al editar) + índice único | Se muestra el mensaje 409 del backend |
| Email válido | Validación de formato en `Cliente` | `type="email"` |
| Teléfono válido | Regex: dígitos, espacios, `+` y `-`, de 8 a 15 dígitos | `pattern` equivalente |
| Fecha válida y no pasada | `TurnoService` (R4) | `min` = hoy en el input de fecha |
| Estado permitido | Enum + transiciones | `<select>` con valores fijos |
| Registro inexistente | Cada servicio, con `NotFoundException` | Se muestra el mensaje 404 |
| Restricción por relaciones | R13 | Confirmación previa y mensaje 409 |

**Principio:** el frontend valida para dar una buena experiencia, pero **la validación que cuenta es la del backend**. Si alguien llama a la API desde Swagger salteando el formulario, las reglas se siguen cumpliendo.

### 8.4 Manejo de errores

- La capa Business lanza **excepciones propias**:
  - `NotFoundException` → 404
  - `ReglaNegocioException` → 400
  - `ConflictoException` → 409
- Un **middleware de manejo de errores** las atrapa y responde con un JSON uniforme (formato *ProblemDetails*, con estado, título y detalle). Los controllers quedan limpios, sin `try/catch` repetidos (D8).
- Cualquier error no previsto devuelve **500** con un mensaje genérico y se registra en el log, sin exponer detalles internos.
- En el frontend, `api.js` centraliza todos los `fetch`: si la respuesta no es OK, lee el mensaje y lo muestra en un aviso.
- **Limitación conocida (para mencionar en la defensa):** si dos personas reservaran el mismo horario en el mismo instante, ambas podrían pasar la verificación. Con un solo recepcionista no ocurre en la práctica, y resolverlo (transacciones con aislamiento serializable o un índice especial) queda fuera del alcance.

---

## 9. Definición de los tres CRUD

### 9.1 Clientes

| Operación | Entrada | Proceso en el servicio | Resultado |
|---|---|---|---|
| Registrar | Nombre, Apellido, DNI, Teléfono, Email | Validar (polimórfico) → DNI no repetido → guardar | Cliente creado |
| Listar | Texto de búsqueda opcional | Si hay texto, filtrar por nombre, apellido o DNI que lo contengan. Ordenar por apellido y nombre. | Lista |
| Consultar por ID | Id | Buscar; si no existe, 404 | Cliente |
| Modificar | Id + datos | Existe → validar → DNI no repetido en *otro* cliente → `Actualizar()` → guardar | Cliente actualizado |
| Eliminar | Id | Existe → no tiene turnos → borrar | Sin contenido |

### 9.2 Profesionales

| Operación | Entrada | Proceso | Resultado |
|---|---|---|---|
| Registrar | Nombre, Apellido, Especialidad | Validar (polimórfico) → guardar | Profesional creado |
| Listar | — | Ordenar por apellido y nombre | Lista |
| Consultar por ID | Id | Buscar; si no existe, 404 | Profesional |
| Modificar | Id + datos | Existe → validar → `Actualizar()` → guardar | Profesional actualizado |
| Eliminar | Id | Existe → no tiene turnos → borrar | Sin contenido |

### 9.3 Turnos

| Operación | Entrada | Proceso | Resultado |
|---|---|---|---|
| Registrar | ClienteId, ProfesionalId, Fecha, Hora | R1 a R6 → crear en Pendiente → guardar | Turno creado |
| Listar / filtrar | Fecha, ProfesionalId y Estado, todos opcionales | Filtros LINQ que se suman solo si vienen. Incluye cliente y profesional. Ordena por fecha y hora. | Lista |
| Consultar por ID | Id | Buscar con cliente y profesional | Turno |
| Modificar (reprogramar) | Id + ProfesionalId, Fecha, Hora | Existe → modificable → R3 a R6 excluyendo el propio Id → `Reprogramar()` → guardar | Turno actualizado |
| Cambiar estado | Id + nuevo estado | Existe → `Confirmar()` / `Cancelar()` / `Finalizar()` → guardar | Turno actualizado |
| Eliminar | Id | Existe → borrar | Sin contenido |

### 9.4 Dashboard (solo lectura)

| Dato | Cálculo (LINQ) |
|---|---|
| Total de clientes | Cantidad de clientes. |
| Total de profesionales | Cantidad de profesionales. |
| Turnos del día | Turnos con Fecha = hoy y estado distinto de Cancelado. |
| Turnos pendientes | Turnos en estado Pendiente desde hoy en adelante. |
| Turnos confirmados | Turnos en estado Confirmado desde hoy en adelante. |
| Próximos turnos | Los 5 turnos más cercanos posteriores a este momento, no cancelados, ordenados por fecha y hora. |

---

## 10. Endpoints REST

Base: `/api`. Los datos viajan en JSON. Se usan **DTOs** para entrada y salida, así no se exponen las entidades ni las relaciones circulares (D6).

### 10.1 Clientes — `ClientesController`

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/clientes` | Lista todos. Acepta `?busqueda=texto` (nombre, apellido o DNI). | 200 |
| GET | `/api/clientes/{id}` | Cliente por ID. | 200 · 404 |
| POST | `/api/clientes` | Crea un cliente. | 201 (+ header `Location`) · 400 · 409 DNI repetido |
| PUT | `/api/clientes/{id}` | Modifica un cliente. | 200 · 400 · 404 · 409 DNI repetido |
| DELETE | `/api/clientes/{id}` | Elimina un cliente. | 204 · 404 · 409 tiene turnos |

### 10.2 Profesionales — `ProfesionalesController`

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/profesionales` | Lista todos. | 200 |
| GET | `/api/profesionales/{id}` | Profesional por ID. | 200 · 404 |
| POST | `/api/profesionales` | Crea un profesional. | 201 · 400 |
| PUT | `/api/profesionales/{id}` | Modifica un profesional. | 200 · 400 · 404 |
| DELETE | `/api/profesionales/{id}` | Elimina un profesional. | 204 · 404 · 409 tiene turnos |

### 10.3 Turnos — `TurnosController` (depende de `IGestorTurnos`)

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/turnos` | Lista con filtros opcionales `?fecha=2026-12-01&profesionalId=2&estado=Pendiente`. | 200 · 400 filtro inválido |
| GET | `/api/turnos/{id}` | Turno por ID. | 200 · 404 |
| POST | `/api/turnos` | Registra un turno. | 201 · 400 · **409 superposición** |
| PUT | `/api/turnos/{id}` | Reprograma (profesional, fecha, hora). | 200 · 400 · 404 · **409 superposición** |
| PUT | `/api/turnos/{id}/estado` | Cambia el estado (cuerpo: `{ "estado": "Cancelado" }`). | 200 · 400 transición inválida · 404 |
| DELETE | `/api/turnos/{id}` | Elimina un turno. | 204 · 404 |

> El cambio de estado tiene su propio endpoint porque es una operación distinta de reprogramar: tiene otras reglas y no vuelve a verificar la disponibilidad. Se usa PUT y no PATCH porque el enunciado pide GET, POST, PUT y DELETE.

### 10.4 Dashboard — `DashboardController`

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/dashboard` | Resumen de la sección 9.4. | 200 |

### 10.5 Ejemplos de mensajes

Alta de turno:

```json
POST /api/turnos
{ "clienteId": 1, "profesionalId": 2, "fecha": "2026-12-03", "hora": "10:00" }
```

Respuesta 201:

```json
{
  "id": 7,
  "clienteId": 1, "clienteNombre": "Juan Pérez",
  "profesionalId": 2, "profesionalNombre": "Ana López",
  "fecha": "2026-12-03", "hora": "10:00", "estado": "Pendiente"
}
```

Respuesta 409:

```json
{
  "status": 409,
  "title": "Conflicto",
  "detail": "Ana López ya tiene un turno el 03/12/2026 a las 09:30 que se superpone con el horario solicitado."
}
```

---

## 11. Responsabilidades de cada capa

| Capa | Responsabilidad | Puede usar | No debe |
|---|---|---|---|
| **Entities** | Modelo de dominio: `Persona` (abstracta), `Cliente`, `Profesional`, `Turno` y `EstadoTurno`. Reglas que dependen solo del propio objeto: formato de datos y transiciones de estado. | Nada de las otras capas. | Acceder a la base, conocer HTTP o EF Core. |
| **Data / Repositories** | `TurnoFacilDbContext`, configuraciones Fluent API, migraciones y repositorios con consultas LINQ. | Entities. | Decidir reglas de negocio (por ejemplo, si un turno es válido). |
| **Business / Services** | Reglas de negocio, disponibilidad, unicidad del DNI, restricciones de borrado, armado de DTOs, excepciones propias. | Entities e interfaces de repositorios. | Conocer HTTP: no devuelve `Ok()` ni `NotFound()`. |
| **Controllers** | Reciben la petición, validan el formato del DTO (automático con `[ApiController]`), llaman al servicio y devuelven el código HTTP. | Interfaces de servicios y DTOs. | Contener lógica de negocio o usar el DbContext. |
| **Frontend (wwwroot)** | Mostrar datos, formularios, validaciones de apoyo, mensajes. | La API por `fetch()`. | Asumir reglas: siempre confía en la respuesta del backend. |

**Dependencias:** Controllers → Business → Data → Entities. Nunca al revés.

---

## 12. Estructura de carpetas y archivos

Propuesta con un solo proyecto Web API y las capas como carpetas (ver D1):

```
TurnoFacil/
├── README.md
├── docs/
│   ├── 01-planificacion.md            ← este documento
│   └── 02-pruebas.md                  ← se completa en la última etapa
├── prompts/
│   └── 01-planificacion.md            ← registro de prompts (regla 14)
│
├── TurnoFacil.sln
└── TurnoFacil.API/
    ├── Program.cs                      ← inyección de dependencias, middleware, archivos estáticos
    ├── appsettings.json                ← cadena de conexión a SQL Server
    ├── TurnoFacil.http                 ← peticiones de prueba
    │
    ├── Entities/
    │   ├── Persona.cs                  ← clase abstracta
    │   ├── Cliente.cs
    │   ├── Profesional.cs
    │   ├── Turno.cs
    │   └── EstadoTurno.cs              ← enum
    │
    ├── Data/
    │   ├── TurnoFacilDbContext.cs
    │   ├── Configurations/
    │   │   ├── ClienteConfiguration.cs
    │   │   ├── ProfesionalConfiguration.cs
    │   │   └── TurnoConfiguration.cs
    │   ├── Repositories/
    │   │   ├── Interfaces/
    │   │   │   ├── IClienteRepository.cs
    │   │   │   ├── IProfesionalRepository.cs
    │   │   │   └── ITurnoRepository.cs
    │   │   ├── ClienteRepository.cs
    │   │   ├── ProfesionalRepository.cs
    │   │   └── TurnoRepository.cs
    │   └── Migrations/                 ← la genera EF Core
    │
    ├── Business/
    │   ├── Interfaces/
    │   │   ├── IGestorTurnos.cs
    │   │   ├── IClienteService.cs
    │   │   ├── IProfesionalService.cs
    │   │   └── IDashboardService.cs
    │   ├── Services/
    │   │   ├── TurnoService.cs         ← implementa IGestorTurnos
    │   │   ├── ClienteService.cs
    │   │   ├── ProfesionalService.cs
    │   │   ├── DashboardService.cs
    │   │   └── ValidadorPersona.cs     ← polimorfismo
    │   ├── DTOs/
    │   │   ├── Clientes/               ← ClienteCrearDto, ClienteDto
    │   │   ├── Profesionales/          ← ProfesionalCrearDto, ProfesionalDto
    │   │   ├── Turnos/                 ← TurnoCrearDto, TurnoReprogramarDto, TurnoEstadoDto, TurnoDto
    │   │   └── DashboardDto.cs
    │   └── Exceptions/
    │       ├── NotFoundException.cs
    │       ├── ReglaNegocioException.cs
    │       └── ConflictoException.cs
    │
    ├── Controllers/
    │   ├── ClientesController.cs
    │   ├── ProfesionalesController.cs
    │   ├── TurnosController.cs
    │   └── DashboardController.cs
    │
    ├── Middleware/
    │   └── ManejoErroresMiddleware.cs
    │
    └── wwwroot/                        ← frontend servido por la misma API
        ├── index.html                  ← Dashboard
        ├── clientes.html
        ├── profesionales.html
        ├── turnos.html
        ├── css/
        │   └── styles.css              ← variables con la paleta de TurnoFácil
        ├── img/
        │   └── logo.svg
        └── js/
            ├── api.js                  ← funciones fetch + manejo de errores
            ├── ui.js                   ← avisos, modales, confirmaciones, badges de estado
            ├── dashboard.js
            ├── clientes.js
            ├── profesionales.js
            └── turnos.js
```

### Diseño visual previsto

- **Paleta como variables CSS:** primario `#6C4AB6`, secundario `#9275C8`, claro `#EEE8F8`, fondo `#F8F7FA`, blanco `#FFFFFF`, texto `#292435`.
- **Layout:** sidebar fijo a la izquierda con el logo y los 4 enlaces (el activo resaltado), y área principal con fondo claro.
- **Componentes:** tarjetas con bordes redondeados para los indicadores, tablas con encabezado en color claro, botón primario violeta y botón secundario con borde.
- **Formularios:** en modales con el elemento nativo `<dialog>` de HTML5, sin librerías.
- **Estados como etiquetas de color:** Pendiente (ámbar), Confirmado (violeta primario), Finalizado (verde) y Cancelado (gris, texto tachado).
- **Mensajes:** avisos flotantes de éxito y error, y confirmación antes de eliminar o cancelar.

---

## 13. Flujo entre capas

### 13.1 Flujo general

```
Usuario ─► HTML/JS ─fetch()─► Controller ─► Service ─► Repository ─► DbContext ─► SQL Server
                                                                                       │
Usuario ◄─ mensaje/tabla ◄─ JSON + código HTTP ◄─ DTO ◄─ Entidad ◄─────────────────────┘
```

### 13.2 Ejemplo completo: registrar un turno

1. **Frontend (`turnos.js`):** el usuario completa el modal. JS verifica que no haya campos vacíos y que la fecha no sea pasada, y llama a `api.post('/api/turnos', datos)`.
2. **Controller (`TurnosController.Crear`):** `[ApiController]` valida el DTO. Si falta un campo, responde 400 automáticamente. Si está bien, llama a `_gestorTurnos.RegistrarAsync(dto)`.
3. **Service (`TurnoService`):**
   1. Pide al `IClienteRepository` el cliente. Si no existe, lanza `ReglaNegocioException`.
   2. Pide al `IProfesionalRepository` el profesional. Si no existe, lanza `ReglaNegocioException`.
   3. Verifica que fecha + hora sea futura y esté en el horario de atención.
   4. Llama a `ITurnoRepository.ExisteSuperposicionAsync(...)`. Si devuelve verdadero, lanza `ConflictoException`.
   5. Crea `new Turno(...)` (nace en Pendiente) y llama a `AgregarAsync`.
4. **Repository (`TurnoRepository`):** agrega el turno al DbContext y ejecuta `SaveChangesAsync()`.
5. **SQL Server:** inserta la fila, valida las FK y genera el Id.
6. **Vuelta:** el servicio convierte la entidad en `TurnoDto` y el controller responde **201 Created** con el DTO y el header `Location`.
7. **Errores:** si en el paso 3 se lanzó una excepción, el middleware la convierte en 400 o 409 con mensaje. `api.js` la detecta y `ui.js` muestra el aviso rojo.
8. **Frontend:** si todo salió bien, cierra el modal, muestra "Turno registrado" y recarga la tabla.

---

## 14. Plan de desarrollo por etapas

Cada etapa termina con: código revisado, prueba de lo construido, registro del prompt en `prompts/` y **tu confirmación** antes de pasar a la siguiente.

| Etapa | Contenido | Entregable verificable |
|---|---|---|
| **0** | Planificación (este documento). | Plan aprobado. |
| **1** | Crear la solución y el proyecto Web API .NET 8, instalar los paquetes de EF Core (SqlServer, Tools, Design), crear la estructura de carpetas. **Entities:** Persona, Cliente, Profesional, Turno y EstadoTurno. | El proyecto compila. Explicación de herencia, abstracción y encapsulamiento en el código. |
| **2** | **Data:** DbContext, configuraciones Fluent API, cadena de conexión, migración inicial y creación de la base. | Tablas, FK e índices visibles en SSMS. |
| **3** | **Repositorios:** interfaces e implementaciones con las consultas LINQ (búsqueda, filtros, superposición, conteos). | Explicación de cada consulta LINQ. |
| **4** | **Business (1):** DTOs, excepciones propias, `ValidadorPersona`, `ClienteService` y `ProfesionalService`. | Polimorfismo funcionando en las validaciones. |
| **5** | **Business (2):** `IGestorTurnos`, `TurnoService` con disponibilidad y estados, y `DashboardService`. | Reglas R1 a R13 implementadas. |
| **6** | **Controllers + middleware de errores + Program.cs** (inyección de dependencias, archivos estáticos). Pruebas de la API con Swagger y `TurnoFacil.http`. | Todos los endpoints responden con el código correcto. |
| **7** | **Frontend base:** layout con sidebar, `styles.css` con la paleta, `api.js`, `ui.js` y pantalla Dashboard. | Dashboard con datos reales. |
| **8** | Pantallas **Clientes** y **Profesionales** (tabla, buscador, modales, editar, eliminar). | CRUD completos desde el navegador. |
| **9** | Pantalla **Turnos** (tabla, filtros, alta, reprogramación, cambio de estado, eliminación). | Flujo de reservas completo. |
| **10** | **Pruebas integrales:** ejecutar la batería de la sección 15, documentar resultados en `docs/02-pruebas.md`, ajustes finales y cierre del registro de prompts. | Proyecto listo para defender. |

---

## 15. Estrategia de pruebas

### 15.1 Herramientas

- **Swagger** (viene con la plantilla de .NET 8) y **`TurnoFacil.http`** (se ejecuta desde Visual Studio o VS Code) para probar la API sin el frontend.
- **SQL Server Management Studio** para comprobar que los datos se guardan.
- **Navegador** (con la pestaña Network de las herramientas de desarrollador) para probar el frontend y ver las peticiones `fetch`.
- Cada prueba se registra en `docs/02-pruebas.md` con: ID, pasos, resultado esperado, resultado obtenido y estado.

### 15.2 Datos base para las pruebas

- 2 profesionales: Ana López (Colorista) y Bruno Díaz (Barbería).
- 3 clientes, uno con DNI `30111222`.
- Fecha de referencia: un día futuro, en adelante **F**.

### 15.3 Batería de pruebas

**Clientes**

| ID | Prueba | Cómo | Resultado esperado |
|---|---|---|---|
| C01 | Alta válida | POST con datos completos | 201 + cliente con Id; aparece en SSMS |
| C02 | Campos obligatorios | POST sin nombre | 400 con mensaje |
| C03 | DNI inválido | DNI `12ab` | 400 |
| C04 | DNI repetido | POST con DNI `30111222` otra vez | 409 |
| C05 | Email inválido | `juan@` | 400 |
| C06 | Teléfono inválido | `abc` | 400 |
| C07 | Listar | GET `/api/clientes` | 200, ordenados por apellido |
| C08 | Buscar por nombre | `?busqueda=pér` | Solo los que coinciden |
| C09 | Buscar por DNI | `?busqueda=3011` | El cliente con ese DNI |
| C10 | Consultar por ID inexistente | GET `/api/clientes/999` | 404 |
| C11 | Modificar | PUT con teléfono nuevo | 200; cambio visible en SSMS |
| C12 | Modificar con el DNI de otro cliente | PUT | 409 |
| C13 | Eliminar sin turnos | DELETE | 204; desaparece de la tabla |
| C14 | Eliminar con turnos | DELETE de un cliente con turno | 409; sigue en la base |

**Profesionales**

| ID | Prueba | Cómo | Resultado esperado |
|---|---|---|---|
| P01 | Alta válida | POST | 201 |
| P02 | Sin especialidad | POST | 400 |
| P03 | Listar / por ID / inexistente | GET | 200 / 200 / 404 |
| P04 | Modificar | PUT | 200 |
| P05 | Eliminar sin turnos | DELETE | 204 |
| P06 | Eliminar con turnos | DELETE | 409 |

**Turnos y disponibilidad**

| ID | Prueba | Cómo | Resultado esperado |
|---|---|---|---|
| T01 | Alta válida | Ana, F 10:00 | 201, estado Pendiente |
| T02 | Cliente inexistente | clienteId 999 | 400 "El cliente indicado no existe" |
| T03 | Profesional inexistente | profesionalId 999 | 400 |
| T04 | Fecha pasada | Ayer 10:00 | 400 |
| T05 | Hoy, hora ya pasada | Hoy, hora anterior a la actual | 400 |
| T06 | Fuera de horario | F 22:00 | 400 |
| T07 | Misma hora, mismo profesional | Ana, F 10:00 | **409** |
| T08 | Superposición parcial | Ana, F 10:30 | **409** |
| T09 | Superposición parcial previa | Ana, F 09:30 | **409** |
| T10 | Turno contiguo | Ana, F 11:00 | 201 (no se superpone) |
| T11 | Mismo horario, otro profesional | Bruno, F 10:00 | 201 |
| T12 | Cancelado libera el horario | Cancelar T01 → crear Ana, F 10:00 | 201 |
| T13 | Reprogramar a un horario libre | PUT T10 → F 14:00 | 200 |
| T14 | Reprogramar a un horario ocupado | PUT a la hora de otro turno de Ana | 409 |
| T15 | Reprogramar sin cambiar la hora | PUT con los mismos datos | 200 (no choca consigo mismo) |
| T16 | Reprogramar cambiando de profesional | PUT a Bruno, con Bruno libre | 200 |
| T17 | Transiciones válidas | Pendiente → Confirmado → Finalizado | 200 en cada paso |
| T18 | Transición inválida | Cancelado → Confirmado | 400 |
| T19 | Reprogramar un turno finalizado | PUT | 400 |
| T20 | Estado inexistente | `{ "estado": "Otro" }` | 400 |
| T21 | Filtro por fecha | `?fecha=F` | Solo turnos de F |
| T22 | Filtro por profesional | `?profesionalId=1` | Solo los de Ana |
| T23 | Filtro por estado | `?estado=Confirmado` | Solo los confirmados |
| T24 | Filtros combinados | Los tres juntos | La intersección |
| T25 | Eliminar | DELETE | 204; luego GET → 404 |

**Dashboard, POO, HTTP y frontend**

| ID | Prueba | Cómo | Resultado esperado |
|---|---|---|---|
| D01 | Resumen | GET `/api/dashboard` | Los números coinciden con conteos hechos a mano en SSMS |
| D02 | Próximos turnos | Con 7 turnos futuros | Muestra los 5 más cercanos y excluye cancelados |
| O01 | Herencia | Revisar código y tablas | Cliente y Profesional heredan Id, Nombre y Apellido de Persona |
| O02 | Abstracción | Intentar `new Persona()` | No compila |
| O03 | Encapsulamiento | Intentar `turno.Estado = ...` desde un servicio | No compila; solo funcionan los métodos |
| O04 | Interfaz | Revisar `Program.cs` y `TurnosController` | El controller recibe `IGestorTurnos` |
| O05 | Polimorfismo | Validar un cliente y un profesional inválidos con el mismo `ValidadorPersona` | Mensajes distintos según el tipo real |
| H01 | Códigos HTTP | Revisar todas las pruebas anteriores | 200, 201, 204, 400, 404 y 409 aparecen donde corresponde |
| F01 | Comunicación | Pestaña Network | Cada acción dispara el `fetch` correcto |
| F02 | Mensajes | Provocar 400, 404 y 409 desde la interfaz | Avisos claros y legibles |
| F03 | Persistencia | Crear datos, reiniciar la API y recargar | Los datos siguen estando |
| F04 | Validación frontend | Formulario vacío | No se envía y se marcan los campos |

---

## 16. Decisiones técnicas pendientes

Para cada decisión hay una recomendación. Si estás de acuerdo con todas, alcanza con que respondas "apruebo".

| # | Decisión | Alternativas | Recomendación |
|---|---|---|---|
| **D1** | Organización de la solución | **A)** Un solo proyecto Web API con carpetas por capa. **B)** Cuatro proyectos (API, Business, Data, Entities) con referencias entre ellos. | **A.** Es más simple de crear, compilar y explicar. **B** obliga a respetar las dependencias desde el compilador, pero suma complejidad. Si el profesor exige proyectos separados, se elige B. |
| **D2** | Cómo se guarda la herencia en la base | **A)** Persona solo en C#; tablas `Clientes` y `Profesionales` separadas. **B)** TPH: una tabla `Personas` con columna discriminadora y columnas vacías según el tipo. **C)** TPC: como A, pero con Persona registrada en EF y un Id compartido. | **A.** Tablas limpias y fáciles de leer, sin columnas nulas ni secuencias compartidas. La herencia sigue siendo real en el código. |
| **D3** | Tipos de Fecha y Hora | **A)** `DateOnly` + `TimeOnly` (columnas `date` y `time`). **B)** `DateTime` + `TimeSpan`. **C)** Un único `DateTime FechaHora`. | **A.** Coincide con el modelo pedido (Fecha y Hora separadas). EF Core 8 los soporta sin configuración extra y el JSON queda limpio (`"2026-12-03"`, `"10:00"`). |
| **D4** | Horario de atención | **A)** Fijo, de 09:00 a 20:00: el último turno empieza a las 19:00. **B)** Sin restricción. | **A.** Es realista, evita turnos que crucen la medianoche y simplifica la superposición. Queda en constantes fáciles de cambiar. ¿Te sirve ese horario? |
| **D5** | Estado en la base | **A)** Texto (`varchar(20)`). **B)** Número entero. | **A.** Se lee directo en SSMS y en el JSON. |
| **D6** | DTOs | **A)** Usar DTOs de entrada y salida. **B)** Exponer las entidades. | **A.** Evita ciclos en el JSON (Cliente → Turnos → Cliente), protege el encapsulamiento y permite validar la entrada con atributos. |
| **D7** | Email del cliente | **A)** Opcional, validado si se carga. **B)** Obligatorio. | **A.** Muchos clientes de peluquería solo dejan el teléfono. |
| **D8** | Cómo llegan los errores a HTTP | **A)** Excepciones propias + middleware. **B)** `try/catch` en cada controller. **C)** Objeto resultado devuelto por el servicio. | **A.** Controllers cortos y un único lugar que traduce errores. |
| **D9** | Código si el cliente o profesional del turno no existe | **A)** 400 (el dato enviado es inválido). **B)** 404. | **A.** El 404 se reserva para cuando no existe el recurso de la URL. Es fácil de justificar en la defensa. |
| **D10** | Frontend | **A)** En `wwwroot`, servido por la misma API. **B)** Carpeta aparte con Live Server, que requiere CORS. | **A.** Un solo `dotnet run` levanta todo y no hace falta configurar CORS. |
| **D11** | Páginas del frontend | **A)** 4 archivos HTML, uno por pantalla. **B)** Una sola página que muestra y oculta secciones. | **A.** Cada pantalla tiene su HTML y su JS, y se explican por separado. |
| **D12** | Acciones en la tabla de turnos | **A)** Botones según el estado: Confirmar, Finalizar, Cancelar, Editar y Eliminar. **B)** Solo Editar y Cancelar, con el estado dentro del formulario. | **A.** Deja claro qué transiciones son posibles y separa reprogramar de cambiar estado. Se suma además el filtro por estado a la pantalla. |
| **D13** | Datos editables de un turno | **A)** Profesional, fecha y hora; el cliente queda fijo. **B)** También el cliente. | **A.** Es lo que pide la regla 9. Si el cliente es otro, se cancela y se crea un turno nuevo. |
| **D14** | Un cliente con dos turnos a la misma hora (con distintos profesionales) | **A)** Permitirlo (el enunciado no lo restringe). **B)** Bloquearlo. | **A**, para no agregar reglas que no se pidieron. Se puede sumar fácilmente si lo querés. |
| **D15** | Pruebas automatizadas (xUnit) | **A)** Pruebas manuales documentadas + `TurnoFacil.http`. **B)** Sumar un proyecto xUnit. | **A.** Cumple el requisito sin tecnologías adicionales. **B** sería un plus opcional al final. |

---

## 17. Verificación de requisitos del TP

| Requisito | Cómo se cumple | Sección |
|---|---|---|
| ASP.NET Core Web API .NET 8 + C# | Proyecto Web API .NET 8 | 12 |
| Capas Controllers / Business / Data / Entities | Carpetas y dependencias en un solo sentido | 11, 12 |
| SQL Server + Entity Framework Core | DbContext, Fluent API, migraciones | 3.6, 14 |
| LINQ | Búsqueda, filtros, superposición, dashboard | 8.2, 9 |
| Frontend HTML5 + CSS3 + JS vainilla con `fetch()` | `wwwroot` con `api.js` | 12, 13 |
| Endpoints REST con GET, POST, PUT y DELETE | 4 controllers | 10 |
| Códigos 200, 201, 204, 400, 404 y 409 | Tabla de respuestas por endpoint | 10 |
| Validaciones en backend y frontend | Tabla de validaciones | 8.3 |
| Manejo de errores | Excepciones propias + middleware + avisos | 8.4 |
| Herencia | Cliente y Profesional heredan de Persona | 4 |
| Clase abstracta | Persona abstracta con métodos abstractos | 4 |
| Interfaz propia | `IGestorTurnos` | 5 |
| Encapsulamiento | Setters privados y métodos de transición | 6 |
| Polimorfismo | `Validar()` y `ObtenerDescripcion()` usados por referencias `Persona` | 7 |
| 3 entidades con PK y FK | Clientes, Profesionales, Turnos | 3 |
| 3 CRUD completos + búsqueda + filtros | Clientes, Profesionales, Turnos | 9 |
| Reglas de negocio 1 a 10 + duración de 60 min | R1 a R13 | 8.1 |
| Disponibilidad en Business, no en Controllers | `TurnoService` | 8.1, 13 |
| 4 pantallas | Dashboard, Clientes, Profesionales, Turnos | 12 |
| Identidad visual con la paleta indicada | Variables CSS, sidebar, tarjetas, badges | 12 |
| Sin login, JWT, Bootstrap ni frameworks | Excluidos | 2 |
| Pruebas de todas las funcionalidades | Batería de 57 casos | 15 |
| Registro de prompts en Markdown | Carpeta `prompts/` | 12, 14 |
| Trabajo por etapas con confirmación | 11 etapas | 14 |

**Resultado:** la planificación cubre todos los requisitos del enunciado. Fue aprobada con todas las decisiones de la sección 16 tal como se recomendaron.

---

## 18. Ajustes durante el desarrollo

Cambios respecto de este plan, decididos al implementar. Ninguno agrega funcionalidades; todos mantienen las decisiones D1 a D15. El detalle de cada uno está en `PROMPTS.md`.

| Sección del plan | Ajuste | Motivo | Registro |
|---|---|---|---|
| 6 | Las transiciones inválidas lanzan `InvalidOperationException` en la entidad, y `TurnoService` la convierte en `ReglaNegocioException` | Entities no puede depender de Business | Prompt 02 |
| 8.2 | La consulta de superposición devuelve **el turno que choca** (`FirstOrDefaultAsync`) en lugar de verdadero o falso (`AnyAsync`) | El mensaje 409 puede indicar la hora del turno existente | Prompt 04 |
| 8.3 | Sin atributos `[Required]` en los DTOs: las reglas están solo en las entidades y los servicios | Cada regla escrita una sola vez; todos los mensajes en español | Prompt 05 |
| 10 | La hora y el estado se reciben como texto y los interpreta el servicio | El convertidor JSON de .NET 8 rechaza `"10:00"` (formato de `input type="time"`); así los errores salen en español | Prompt 06 |
| 10 | Errores de formato (JSON inválido, tipos incorrectos) en español con `RespuestaModeloInvalido` | Mismo formato para todos los errores 400 | Prompt 07 |
| 12 | `Program.cs` sin `UseHttpsRedirection`; `launchUrl` abre el frontend | Con el perfil `http` no hay puerto HTTPS | Prompt 07 |
| 12 | Un solo DTO de entrada por entidad (`ClienteGuardarDto` en lugar de `ClienteCrearDto`) | POST y PUT reciben los mismos datos | Prompt 05 |
| 12 | Se agregaron `HorarioAtencion.cs`, `RespuestaModeloInvalido.cs` y `backend/docs/consultas-linq.md` | Constantes del horario (D4), errores de formato y explicación de LINQ | Prompt 04, `06`, `07` |
| 15 | Batería ampliada: 231 comprobaciones automáticas (antes 57 casos manuales) | Ver `backend/docs/02-pruebas.md` | Prompt 09 |
| 12 | **Estructura del repositorio:** `backend/` (solución, API y documentación), `frontend/` (las 4 pantallas, que antes estaban en `wwwroot`) y un único `PROMPTS.md`. La API sirve la carpeta `frontend/` con `PhysicalFileProvider` | Pedido del alumno al organizar el repositorio de GitHub; se mantiene D10 (misma dirección, sin CORS) | Prompt 11 |
