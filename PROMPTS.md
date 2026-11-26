# TurnoFácil — Registro de prompts

Todos los prompts usados durante el desarrollo del Trabajo Práctico Integrador, en orden, con lo que produjo cada uno, cómo se verificó y las correcciones realizadas. Cumple la regla 14 del Prompt 01.

## Índice

- [Prompt 01 — Planificación del proyecto](#prompt-01--planificación-del-proyecto)
- [Prompt 02 — Etapa 1: solución, proyecto y Entities](#prompt-02--etapa-1-solución-proyecto-y-entities)
- [Prompt 03 — Etapa 2: capa Data (DbContext, configuraciones y migración)](#prompt-03--etapa-2-capa-data-dbcontext-configuraciones-y-migración)
- [Prompt 04 — Etapa 3: repositorios y consultas LINQ](#prompt-04--etapa-3-repositorios-y-consultas-linq)
- [Prompt 05 — Etapa 4: DTOs, excepciones, validador polimórfico y servicios de clientes y profesionales](#prompt-05--etapa-4-dtos-excepciones-validador-polimórfico-y-servicios-de-clientes-y-profesionales)
- [Prompt 06 — Etapa 5: IGestorTurnos, TurnoService y DashboardService](#prompt-06--etapa-5-igestorturnos-turnoservice-y-dashboardservice)
- [Prompt 07 — Etapa 6: Controllers, middleware de errores y Program.cs](#prompt-07--etapa-6-controllers-middleware-de-errores-y-programcs)
- [Prompt 08 — Etapas 7, 8 y 9: Frontend (Inicio, Clientes, Profesionales y Turnos)](#prompt-08--etapas-7-8-y-9-frontend-inicio-clientes-profesionales-y-turnos)
- [Prompt 09 — Etapa 10: Pruebas integrales, documentación y cierre](#prompt-09--etapa-10-pruebas-integrales-documentación-y-cierre)
- [Prompt 10 — Subir el proyecto a GitHub](#prompt-10--subir-el-proyecto-a-github)
- [Prompt 11 — Organizar el repositorio en backend, frontend y prompts](#prompt-11--organizar-el-repositorio-en-backend-frontend-y-prompts)

## Ubicación de los archivos

Los prompts 01 a 10 nombran los archivos con la estructura original del proyecto. Desde el Prompt 11 el repositorio está organizado así:

| Ruta original (prompts 01 a 10) | Ruta actual |
|---|---|
| `TurnoFacil.sln` | `backend/TurnoFacil.sln` |
| `TurnoFacil.API/...` | `backend/TurnoFacil.API/...` |
| `TurnoFacil.API/wwwroot/...` | `frontend/...` |
| `docs/...` | `backend/docs/...` |
| `prompts/01-...md` a `prompts/09-...md` | este archivo |

---

## Prompt 01 — Planificación del proyecto

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 0 · Planificación |
| Herramienta | Claude (Anthropic) |
| Objetivo | Obtener la planificación técnica completa de TurnoFácil antes de escribir código. |
| Resultado | `docs/01-planificacion.md` |
| Estado | Aprobado (26/11/2026) |

### Resumen de lo obtenido

- Problemática, solución y alcance (incluido y excluido).
- Modelo de las 3 entidades con tipos C# y SQL Server, claves y relaciones.
- Diseño de POO: `Persona` abstracta, herencia en `Cliente` y `Profesional`, interfaz `IGestorTurnos`, encapsulamiento de estados del turno y polimorfismo en validación y descripción.
- Reglas de negocio R1 a R13 y algoritmo de superposición de turnos de 60 minutos.
- Endpoints REST con métodos y códigos de estado.
- Estructura de carpetas, flujo entre capas y plan de 11 etapas.
- Batería de 57 pruebas.
- 15 decisiones técnicas pendientes (D1 a D15), cada una con su recomendación.

### Correcciones y modificaciones

- 26/11/2026 — Respuesta: **"apruebo"**. Se aprobaron las 15 decisiones (D1 a D15) tal como se recomendaron, sin cambios. Ver Prompt 02.

---

### Prompt utilizado (textual)

````markdown
# PROMPT 01 — PLANIFICACIÓN DEL PROYECTO TURNOFÁCIL

Actuá como un desarrollador de software especializado en C#, ASP.NET Core Web API .NET 8, Entity Framework Core, SQL Server, arquitectura por capas y desarrollo frontend con HTML, CSS y JavaScript.

Estoy desarrollando un Trabajo Práctico Integrador Individual para la materia Programación II de la Tecnicatura en Desarrollo de Software.

El proyecto se realizará utilizando Inteligencia Artificial como herramienta de asistencia. Sin embargo, necesito comprender completamente el código generado para poder explicarlo y defenderlo individualmente.

Quiero trabajar de manera organizada, por etapas, sin desarrollar todo el sistema de una sola vez.

## 1. Descripción del proyecto

**Nombre:** TurnoFácil — Sistema de Gestión de Turnos para una Peluquería.

**Problemática:**

Una peluquería administra sus clientes, profesionales y turnos mediante mensajes, llamadas o anotaciones manuales. Esto puede generar confusiones, reservas duplicadas y dificultades para organizar los horarios de atención.

**Solución propuesta:**

Desarrollar una aplicación web que permita administrar clientes, profesionales y turnos, facilitando la organización de las reservas y evitando superposiciones de horarios.

**Usuario principal:** administrador o recepcionista de la peluquería.

El sistema será sencillo, funcional, de alcance reducido y posible de desarrollar y probar en un período corto.

## 2. Requisitos técnicos obligatorios

- Backend: ASP.NET Core Web API .NET 8.
- Lenguaje: C#.
- Arquitectura por capas: Controllers, Business/Services, Data/Repositories y Entities.
- Base de datos: SQL Server.
- Acceso a datos: Entity Framework Core.
- Consultas: LINQ.
- Frontend: HTML5, CSS3 y JavaScript vainilla, sin frameworks.
- Comunicación: consumo de API REST mediante fetch().
- Implementación de endpoints REST.
- Utilización correcta de métodos HTTP y códigos de estado.
- Validaciones en backend y frontend.
- Manejo adecuado de errores.
- Pruebas de todas las funcionalidades.

No utilizar React, Angular, Vue, Bootstrap, autenticación JWT ni tecnologías adicionales innecesarias.

## 3. Programación Orientada a Objetos (POO)

El sistema debe implementar obligatoriamente los siguientes conceptos:

### Herencia
Implementar una relación de herencia entre clases.

Propuesta: crear una clase Persona de la cual hereden Cliente y Profesional.

### Clases abstractas
La clase Persona deberá ser abstracta y contener propiedades o comportamientos comunes.

### Interfaces
Crear una interfaz propia, por ejemplo IGestorTurnos, que establezca un contrato para las operaciones de gestión de turnos.

### Encapsulamiento
Proteger los datos mediante modificadores de acceso, propiedades y métodos que controlen las modificaciones de los objetos.

### Polimorfismo
Implementar polimorfismo utilizando referencias de tipo Persona para trabajar con objetos Cliente y Profesional, aprovechando comportamientos definidos o sobrescritos en las clases derivadas.

IMPORTANTE: estos conceptos deben tener una utilidad real y coherente. No deben incorporarse artificialmente para cumplir requisitos.

Antes de programar, explicar cómo se utilizará cada concepto y qué problema resuelve.

## 4. Entidades principales

El sistema tendrá tres entidades principales.

### Cliente
- Id
- Nombre
- Apellido
- DNI
- Telefono
- Email

### Profesional
- Id
- Nombre
- Apellido
- Especialidad

### Turno
- Id
- ClienteId
- ProfesionalId
- Fecha
- Hora
- Estado

### Relaciones
- Un cliente puede tener muchos turnos.
- Un profesional puede tener muchos turnos.
- Cada turno pertenece a un único cliente y a un único profesional.
- Implementar correctamente las claves primarias y foráneas.

Los conceptos adicionales de POO podrán implementarse mediante clases de dominio, interfaces y servicios sin agregar entidades innecesarias.

## 5. Funcionalidades CRUD

Implementar tres CRUD completos.

### Gestión de clientes
- Registrar clientes.
- Consultar todos los clientes.
- Consultar por ID.
- Buscar por nombre o DNI.
- Modificar información.
- Eliminar clientes cuando las reglas de integridad lo permitan.

### Gestión de profesionales
- Registrar profesionales.
- Consultar profesionales.
- Consultar por ID.
- Modificar información.
- Eliminar profesionales cuando las reglas de integridad lo permitan.

### Gestión de turnos
- Registrar turnos.
- Consultar todos los turnos.
- Consultar por ID.
- Modificar turnos.
- Eliminar turnos.
- Filtrar por fecha, profesional y estado.

## 6. Lógica de negocio

La funcionalidad principal será el control de disponibilidad y reservas de turnos.

Reglas:

1. Para registrar un turno se debe seleccionar un cliente, un profesional, una fecha y una hora.
2. El sistema debe verificar que el cliente exista.
3. El sistema debe verificar que el profesional exista.
4. No se permiten turnos en fechas u horarios pasados.
5. No se permiten dos turnos superpuestos para el mismo profesional.
6. Un profesional puede tener varios turnos siempre que sus horarios no se superpongan.
7. Los turnos pueden cambiar de estado: Pendiente, Confirmado, Cancelado o Finalizado.
8. Los turnos cancelados no deben bloquear la disponibilidad.
9. Se debe permitir modificar la fecha, hora o profesional de un turno, verificando nuevamente la disponibilidad.
10. No se permite eliminar clientes o profesionales que tengan turnos asociados, salvo que se implemente previamente una regla segura para esos registros.

Para mantener el alcance reducido, cada turno tendrá una duración fija de 60 minutos.

La validación de disponibilidad debe realizarse en la capa Business/Services y no directamente en los Controllers.

## 7. Arquitectura por capas

### Entities
Contendrá las entidades, clases de dominio, relaciones y las implementaciones de POO.

### Data / Repositories
Contendrá el DbContext, las configuraciones de Entity Framework Core y los repositorios para acceder a SQL Server.

### Business / Services
Contendrá las reglas de negocio, validaciones, control de disponibilidad y operaciones principales.

### Controllers
Recibirá las solicitudes HTTP, llamará a los servicios y devolverá respuestas HTTP adecuadas.

No colocar lógica de negocio directamente en los Controllers.

## 8. Endpoints REST

Definir endpoints para:

- Clientes.
- Profesionales.
- Turnos.

Utilizar:
- GET para consultar.
- POST para crear.
- PUT para modificar.
- DELETE para eliminar.

Códigos de estado:
- 200 OK.
- 201 Created.
- 204 No Content.
- 400 Bad Request.
- 404 Not Found.
- 409 Conflict cuando exista un conflicto de disponibilidad.

## 9. Pantallas del frontend

El sistema tendrá cuatro pantallas principales.

### Inicio / Dashboard
Mostrar:
- Cantidad total de clientes.
- Cantidad total de profesionales.
- Turnos del día.
- Turnos pendientes.
- Turnos confirmados.
- Próximos turnos.

Los datos deben obtenerse desde la API.

### Clientes
- Tabla de clientes.
- Buscador por nombre o DNI.
- Botón Nuevo cliente.
- Botones Editar y Eliminar.
- Formularios para crear y modificar.

### Profesionales
- Tabla o tarjetas de profesionales.
- Nombre y apellido.
- Especialidad.
- Botón Nuevo profesional.
- Botones Editar y Eliminar.

### Turnos
- Tabla de turnos.
- Nombre del cliente.
- Nombre del profesional.
- Fecha y hora.
- Estado.
- Filtro por fecha.
- Filtro por profesional.
- Botón Nuevo turno.
- Botones Editar y Cancelar.

## 10. Identidad visual

El sistema debe tener una identidad visual moderna, minimalista y profesional relacionada con peluquerías.

Nombre: TurnoFácil.

Paleta de colores:
- Color primario: #6C4AB6.
- Color secundario: #9275C8.
- Color claro: #EEE8F8.
- Fondo principal: #F8F7FA.
- Blanco: #FFFFFF.
- Texto principal: #292435.

Diseño:
- Sidebar lateral.
- Logo TurnoFácil.
- Área principal con fondo claro.
- Tarjetas con bordes redondeados.
- Tablas organizadas.
- Botones para acciones principales.
- Estados diferenciados visualmente.
- Formularios para registrar y modificar.
- Mensajes de éxito, error y confirmación.
- Diseño consistente en todas las pantallas.

No implementar inicio de sesión ni autenticación.

## 11. Validaciones

Implementar:
- Campos obligatorios.
- DNI único.
- Email con formato válido.
- Teléfono válido.
- Profesional existente.
- Cliente existente.
- Fechas válidas.
- Prevención de turnos superpuestos.
- Control de registros inexistentes.
- Restricciones de eliminación por relaciones.
- Validación de estados permitidos.
- Manejo de errores y mensajes claros.

Las validaciones importantes deben realizarse en el backend.

## 12. Pruebas

Probar:
- Los tres CRUD completos.
- Relaciones entre entidades.
- Persistencia en SQL Server.
- Consultas LINQ.
- Disponibilidad de profesionales.
- Prevención de turnos superpuestos.
- Modificación y cancelación de turnos.
- Los cinco conceptos de POO.
- Respuestas HTTP.
- Validaciones y manejo de errores.
- Comunicación entre frontend y backend.

Indicar cómo probar cada funcionalidad y qué resultado se espera.

## 13. Reglas para trabajar con la IA

1. No generar todo el proyecto de una sola vez.
2. Avanzar por etapas y esperar mi confirmación.
3. Mantener las decisiones previamente definidas.
4. No agregar funcionalidades innecesarias.
5. Explicar la responsabilidad de cada capa.
6. Indicar dónde debe ubicarse cada archivo.
7. Generar código claro y comprensible.
8. Evitar complejidad innecesaria.
9. Explicar los métodos importantes y consultas LINQ.
10. Explicar cómo se implementan los conceptos de POO.
11. Indicar cómo probar cada funcionalidad.
12. No modificar archivos existentes sin revisar previamente su contenido.
13. No asumir que existen archivos que todavía no fueron creados.
14. Documentar todos los prompts utilizados, incluidas correcciones y modificaciones, en archivos Markdown (.md).
15. Priorizar un sistema que funcione correctamente y que pueda defender individualmente.

## 14. Primera tarea: planificación

Por ahora NO escribas código.

Necesito que realices la planificación técnica completa del proyecto y presentes:

1. Descripción definitiva de la problemática y solución.
2. Alcance del sistema y funcionalidades incluidas y excluidas.
3. Modelo de las tres entidades con propiedades, tipos de datos y relaciones.
4. Diseño de herencia y clase abstracta.
5. Diseño de interfaces propias.
6. Explicación del encapsulamiento.
7. Explicación del polimorfismo.
8. Reglas de negocio y validaciones.
9. Definición de los tres CRUD.
10. Propuesta de endpoints REST con métodos HTTP y códigos de estado.
11. Responsabilidades de cada capa.
12. Estructura recomendada de carpetas y archivos.
13. Flujo entre frontend, Controller, Service, Repository y base de datos.
14. Plan de desarrollo por etapas.
15. Estrategia de pruebas para comprobar todos los requisitos.

Antes de programar, identificá las decisiones técnicas pendientes y explicá las alternativas de forma sencilla.

Verificá que el proyecto cumpla todos los requisitos del Trabajo Práctico Integrador Individual.

No comiences a programar hasta que apruebe la planificación.
````

---

## Prompt 02 — Etapa 1: solución, proyecto y Entities

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 1 · Solución, proyecto Web API y capa Entities |
| Herramienta | Claude (Anthropic) |
| Objetivo | Aprobar la planificación y construir la base del proyecto con las clases de dominio y los conceptos de POO. |
| Estado | Aprobado (26/11/2026, se avanzó a la Etapa 2) |

### Prompt utilizado (textual)

```
apruebo
```

> Contexto: respuesta al cierre de la planificación (Prompt 01), que pedía aprobar las decisiones D1 a D15 para empezar la Etapa 1.

### Archivos generados

| Archivo | Descripción |
|---|---|
| `TurnoFacil.sln` | Solución de Visual Studio. |
| `.gitignore` | Ignora `bin/`, `obj/`, `.vs/`, etc. (plantilla oficial de .NET). |
| `TurnoFacil.API/TurnoFacil.API.csproj` | Proyecto Web API .NET 8 con EF Core SqlServer, Tools y Design (8.0.*) y Swagger. |
| `TurnoFacil.API/Program.cs` | Configuración base de la plantilla, sin el ejemplo WeatherForecast ni `UseAuthorization`. |
| `TurnoFacil.API/appsettings*.json`, `Properties/launchSettings.json` | Configuración estándar de la plantilla. |
| `TurnoFacil.API/TurnoFacil.http` | Archivo de peticiones de prueba (se completa en la Etapa 6). |
| `TurnoFacil.API/Entities/EstadoTurno.cs` | Enum con los 4 estados. |
| `TurnoFacil.API/Entities/Persona.cs` | Clase abstracta base. |
| `TurnoFacil.API/Entities/Cliente.cs` | Hereda de Persona y agrega DNI, teléfono y email. |
| `TurnoFacil.API/Entities/Profesional.cs` | Hereda de Persona y agrega la especialidad. |
| `TurnoFacil.API/Entities/Turno.cs` | Turno con estados encapsulados y reprogramación. |

### Dónde está cada concepto de POO

| Concepto | Dónde | Qué mirar en la defensa |
|---|---|---|
| Herencia | `Cliente : Persona`, `Profesional : Persona` | Id, Nombre, Apellido, `NombreCompleto` y `Validar()` se escriben una sola vez. |
| Clase abstracta | `Persona` | `abstract class`, constructor `protected`, métodos `abstract ValidarDatosPropios` y `ObtenerDescripcion`. `new Persona()` da error CS0144. |
| Encapsulamiento | `private set` / `protected set` en todas las propiedades | Los datos entran solo por constructores y por `Actualizar(...)`. El estado del turno solo cambia con `Confirmar()`, `Cancelar()`, `Finalizar()` y `CambiarEstado()`. Asignar `turno.Estado` da error CS0272. |
| Polimorfismo | `override ValidarDatosPropios` y `override ObtenerDescripcion` | `Persona.Validar()` llama al método abstracto; con una referencia `Persona` se ejecuta la versión de Cliente o la de Profesional. El helper `ValidadorPersona` que lo aprovecha se crea en la Etapa 4. |
| Interfaz | `IGestorTurnos` | Se crea en la Etapa 5 (capa Business). |

### Decisiones de implementación de esta etapa

- **Errores en las entidades:** las transiciones inválidas lanzan `InvalidOperationException`. Es la excepción estándar de .NET para "operación no válida en el estado actual del objeto". Entities no puede usar las excepciones de Business (las dependencias van de Business hacia Entities, nunca al revés), así que `TurnoService` la convertirá en un error 400.
- **`Validar()` devuelve una lista de errores** en lugar de lanzar una excepción. Así se informan todos los problemas juntos y la decisión de cortar con un 400 queda en Business.
- **Constructores privados sin parámetros:** EF Core los usa para reconstruir objetos desde la base. El resto del código está obligado a usar el constructor con datos.
- **`[0-9]` en lugar de `\d`** en las expresiones regulares: en .NET, `\d` también acepta dígitos de otros alfabetos (por ejemplo árabes).
- **Versiones `8.0.*`** de EF Core: NuGet descarga el último parche de la versión 8, compatible con .NET 8.

### Verificación realizada

Se compilaron las entidades con el SDK de .NET 8 y se ejecutaron 20 comprobaciones de comportamiento más 3 de compilación. Todas pasaron:

- Limpieza de espacios y email en minúsculas.
- Cliente válido sin errores; cliente inválido con 4 errores (nombre, DNI, teléfono, email).
- DNI de 7 dígitos aceptado, DNI con dígitos no ASCII rechazado, teléfono con menos de 8 dígitos rechazado, email opcional.
- Profesional válido; profesional inválido con 2 errores.
- Polimorfismo: un arreglo `Persona[]` con clientes y profesionales devuelve descripciones y errores distintos según el tipo real.
- Turno nuevo en Pendiente; fin igual a inicio + 60 minutos.
- Transiciones válidas (Pendiente → Confirmado → Finalizado) e inválidas rechazadas (Pendiente → Finalizado, Cancelado → Confirmado, Finalizado → Cancelado, volver a Pendiente, reprogramar un turno finalizado).
- Un turno cancelado no bloquea la disponibilidad.
- Errores de compilación esperados: `new Persona()` (CS0144) y asignar `Estado` o `Dni` desde afuera (CS0272).

### Correcciones y modificaciones

_Ninguna por ahora._

---

## Prompt 03 — Etapa 2: capa Data (DbContext, configuraciones y migración)

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 2 · Data: DbContext, Fluent API, cadena de conexión y migración inicial |
| Herramienta | Claude (Anthropic) |
| Objetivo | Conectar el modelo de dominio con SQL Server mediante Entity Framework Core. |
| Estado | Migración generada y aplicada; revisada contra el diseño |

### Prompt utilizado (textual)

```
sqlexpress
```

> Contexto: respuesta a la pregunta del cierre de la Etapa 1 sobre qué instancia de SQL Server se usa. Como no se indicó otro método de acceso, se asumió **autenticación de Windows**.

### Archivos generados o modificados

| Archivo | Acción | Descripción |
|---|---|---|
| `TurnoFacil.API/Data/TurnoFacilDbContext.cs` | Nuevo | Contexto con `DbSet` de Clientes, Profesionales y Turnos. Aplica las configuraciones de la carpeta `Configurations`. |
| `TurnoFacil.API/Data/Configurations/ClienteConfiguration.cs` | Nuevo | Tabla `Clientes`: longitudes, `varchar` para DNI y teléfono, email opcional, índice único en DNI. |
| `TurnoFacil.API/Data/Configurations/ProfesionalConfiguration.cs` | Nuevo | Tabla `Profesionales`. |
| `TurnoFacil.API/Data/Configurations/TurnoConfiguration.cs` | Nuevo | Tabla `Turnos`: `date`, `time(0)`, estado como texto, 2 FK con `Restrict`, índice (ProfesionalId, Fecha). |
| `TurnoFacil.API/Program.cs` | Modificado | Registra `TurnoFacilDbContext` con `UseSqlServer`. Si falta la cadena de conexión, el error lo dice claramente. |
| `TurnoFacil.API/appsettings.json` | Modificado | Agrega `ConnectionStrings:TurnoFacil` → `.\SQLEXPRESS`, base `TurnoFacilDb`. |
| `docs/sql/01-verificacion-esquema.sql` | Nuevo | Consultas para revisar la estructura y probar las restricciones sin dejar datos. |
| `README.md` | Modificado | Requisitos y pasos para crear la base. |

### Explicación

#### Cadena de conexión

```
Server=.\SQLEXPRESS;Database=TurnoFacilDb;Trusted_Connection=True;TrustServerCertificate=True;
```

| Parte | Significado |
|---|---|
| `Server=.\SQLEXPRESS` | El punto es "esta computadora"; `SQLEXPRESS` es el nombre de la instancia. En el JSON la barra se escribe doble (`\\`). |
| `Database=TurnoFacilDb` | Nombre de la base. La crea `Update-Database` si no existe. |
| `Trusted_Connection=True` | Autenticación de Windows: entra con el usuario de la PC, sin contraseña en el archivo. |
| `TrustServerCertificate=True` | El driver de SQL Server que usa EF Core 8 cifra la conexión por defecto, y SQL Express trae un certificado autofirmado. Sin esta opción la conexión falla en una instalación local. |

#### Por qué Fluent API y no atributos

Las reglas de la base (longitudes, índices, relaciones, conversión del enum) quedan en `Data/Configurations` y no en las entidades. Así Entities no depende de EF Core y cada capa conserva su responsabilidad.

#### Herencia en la base

`Persona` no tiene `DbSet` y EF Core no agrega las clases base por su cuenta. Cada tabla hija recibe las columnas heredadas: `Clientes` y `Profesionales` tienen cada una su `Id`, `Nombre` y `Apellido` (decisión D2).

#### Restricción de borrado

`DeleteBehavior.Restrict` hace que SQL Server rechace con el error 547 el borrado de un cliente o profesional con turnos. En SSMS aparece como `NO_ACTION`, que es como SQL Server lo llama. En la Etapa 4 el servicio lo va a verificar antes, para responder 409 con un mensaje claro en vez de llegar al error de la base.

#### Modelo esperado después de la migración

| Tabla | Columnas |
|---|---|
| Clientes | Id `int` PK IDENTITY · Nombre `nvarchar(50)` · Apellido `nvarchar(50)` · Dni `varchar(8)` único · Telefono `varchar(20)` · Email `nvarchar(100)` NULL |
| Profesionales | Id `int` PK IDENTITY · Nombre `nvarchar(50)` · Apellido `nvarchar(50)` · Especialidad `nvarchar(50)` |
| Turnos | Id `int` PK IDENTITY · ClienteId `int` FK · ProfesionalId `int` FK · Fecha `date` · Hora `time(0)` · Estado `varchar(20)` |

Índices: `IX_Clientes_Dni` (único), `IX_Turnos_ClienteId` e `IX_Turnos_ProfesionalId_Fecha`.

### Pasos pendientes

1. Compilar la solución (descarga los paquetes de NuGet).
2. Crear la migración y la base (ver README, opciones A o B):
   - `Add-Migration Inicial -OutputDir Data/Migrations`
   - `Update-Database`
3. Revisar el archivo generado `Data/Migrations/..._Inicial.cs`: tiene que crear las 3 tablas, con `onDelete: ReferentialAction.Restrict` en las dos FK.
4. Ejecutar `docs/sql/01-verificacion-esquema.sql` en SSMS y comprobar los resultados esperados en los comentarios.

### Verificación realizada

- Se revisó que los archivos existentes (`Program.cs` y `appsettings.json`) no hubieran cambiado desde la Etapa 1 antes de modificarlos.
- No se pudo compilar el código de EF Core en el entorno de la IA (acceso a NuGet bloqueado), ni ejecutar la migración (requiere el SQL Server de la PC del alumno). La compilación y la migración se verifican en los pasos pendientes.

### Correcciones y modificaciones

#### Corrección 1 — 26/11/2026: `Add-Migration` no se reconoce

**Prompt (textual, error pegado por el alumno; se reemplazó la ruta personal de la carpeta por una genérica):**

```
Add-Migration : El término 'Add-Migration' no se reconoce como nombre de un cmdlet, función, archivo de script o programa
ejecutable. [...]
Update-Database : El término 'Update-Database' no se reconoce como nombre de un cmdlet, función, archivo de script o programa
ejecutable. [...]
PS C:\...\<carpeta del proyecto>>
```

**Causa:** los comandos se ejecutaron en una terminal PowerShell común (prompt `PS`). `Add-Migration` y `Update-Database` los agrega el paquete `Microsoft.EntityFrameworkCore.Tools` y solo existen en la *Consola del Administrador de paquetes* de Visual Studio (prompt `PM>`).

**Solución:** usar la herramienta de línea de comandos `dotnet ef`, que funciona en cualquier terminal:

```powershell
dotnet tool install --global dotnet-ef --version "8.*"
cd TurnoFacil.API
dotnet build
dotnet ef migrations add Inicial --output-dir Data/Migrations
dotnet ef database update
```

Se agregó `dotnet build` antes de la migración, porque `dotnet ef` solo informa "Build failed" sin mostrar el error de compilación.

**Cambios:** el README ahora presenta primero la opción por terminal y aclara en qué ventana funciona cada opción.

#### Resultado — 26/11/2026

**Prompt (textual):**

```
ya esta
```

Se generó `Data/Migrations/20261126210300_Inicial.cs` (EF Core 8.0.34) y se ejecutó `dotnet ef database update`. Revisión de la migración contra el diseño:

| Esperado | Resultado en la migración |
|---|---|
| 3 tablas: Clientes, Profesionales, Turnos (sin tabla Personas) | ✔ |
| Columnas heredadas Nombre y Apellido `nvarchar(50)` en Clientes y Profesionales | ✔ |
| Dni `varchar(8)`, Telefono `varchar(20)`, Email `nvarchar(100)` NULL | ✔ |
| Fecha `date`, Hora `time(0)`, Estado `varchar(20)` | ✔ |
| FK `FK_Turnos_Clientes_ClienteId` y `FK_Turnos_Profesionales_ProfesionalId` con `ReferentialAction.Restrict` | ✔ |
| `IX_Clientes_Dni` único, `IX_Turnos_ClienteId`, `IX_Turnos_ProfesionalId_Fecha` | ✔ |
| Propiedades calculadas (NombreCompleto, Inicio, Fin, etc.) sin columna | ✔ |

El proyecto compila en la PC del alumno, incluido el código de EF Core que no se había podido compilar en el entorno de la IA.

---

## Prompt 04 — Etapa 3: repositorios y consultas LINQ

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 3 · Repositorios (interfaces e implementaciones con LINQ) |
| Herramienta | Claude (Anthropic) |
| Objetivo | Encapsular todo el acceso a SQL Server en repositorios y escribir las consultas LINQ del sistema. |
| Estado | Aprobado (compila en la PC del alumno, 26/11/2026) |

### Prompt utilizado (textual)

```
si
```

> Contexto: confirmación para avanzar a la Etapa 3 después de revisar la migración `Inicial`.

### Archivos generados

| Archivo | Descripción |
|---|---|
| `Data/Repositories/Interfaces/IClienteRepository.cs` | Contrato: listado con búsqueda, por Id, existencia, DNI repetido, turnos asociados, conteo, agregar, guardar y eliminar. |
| `Data/Repositories/Interfaces/IProfesionalRepository.cs` | Contrato equivalente, sin búsqueda ni DNI. |
| `Data/Repositories/Interfaces/ITurnoRepository.cs` | Contrato: filtros, por Id, superposición, conteos y próximos del dashboard, agregar, guardar y eliminar. |
| `Data/Repositories/ClienteRepository.cs` | Implementación con EF Core. |
| `Data/Repositories/ProfesionalRepository.cs` | Implementación con EF Core. |
| `Data/Repositories/TurnoRepository.cs` | Implementación con la consulta de superposición. |
| `docs/consultas-linq.md` | Explicación de cada consulta con su SQL aproximado. |

### Decisiones de implementación de esta etapa

- **Cambio respecto de la planificación:** la sección 8.2 decía que la superposición usaría `AnyAsync` (verdadero o falso). Se cambió a `BuscarSuperpuestoAsync`, que devuelve **el turno que choca** con `FirstOrDefaultAsync`. Así el mensaje 409 puede indicar la hora del turno existente, como muestra el ejemplo de la sección 10.5 del plan.
- **`GuardarCambiosAsync()` en lugar de `Actualizar(entidad)`:** las entidades a modificar se obtienen con seguimiento de cambios. Llamar a `Update()` marcaría como modificadas también las entidades relacionadas cargadas con `Include` (cliente y profesional del turno) y generaría UPDATE innecesarios.
- **Cada repositorio guarda por su cuenta** (`SaveChangesAsync` dentro de cada método de escritura). Como el DbContext es *Scoped* (uno por petición) y cada operación modifica una sola entidad, no hace falta un patrón *Unit of Work*.
- **"Próximos turnos" filtra Pendiente o Confirmado**, no solo "no cancelados": un turno Finalizado nunca es "próximo".
- **Repositorios no registrados todavía** en `Program.cs`: se registran en la Etapa 6 junto con los servicios, como indica el plan.

### Verificación realizada

Como NuGet está bloqueado en el entorno de la IA, se compilaron los repositorios junto con las entidades contra un **sustituto mínimo de EF Core**: `DbSet` sobre una lista en memoria y versiones sincrónicas de `ToListAsync`, `AnyAsync`, etc. Las consultas LINQ se ejecutaron sobre datos de prueba. **37 comprobaciones, todas OK**:

- Ids generados al agregar.
- Orden por apellido; búsqueda por apellido parcial, nombre completo y DNI parcial con espacios; búsqueda sin resultados.
- DNI existente, DNI propio excluido al editar, DNI de otro cliente al editar.
- Cliente y profesional con o sin turnos; conteos.
- Superposición:
  - chocan 10:00, 10:30, 09:30 y 10:59;
  - quedan libres 09:00 y 11:00 (contiguos), otro profesional, otra fecha y el propio turno excluido;
  - devuelve el turno que choca;
  - un cancelado no bloquea.
- Filtros: sin filtros (orden por fecha y hora), por fecha, por profesional, por estado y combinados.
- Dashboard: turnos del día sin cancelados, pendientes desde hoy y desde mañana, próximos que excluyen pasados y cancelados, `Take(1)`.
- Reprogramar y guardar, eliminar, inexistentes que devuelven null o false.

**Pendiente:** `dotnet build` en la PC del alumno, para confirmar la compilación contra EF Core real.

### Correcciones y modificaciones

_Ninguna por ahora._

---

## Prompt 05 — Etapa 4: DTOs, excepciones, validador polimórfico y servicios de clientes y profesionales

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 4 · Business (1) |
| Herramienta | Claude (Anthropic) |
| Objetivo | Implementar las reglas de negocio de clientes y profesionales sin conocer HTTP. |
| Estado | Pendiente: compilar en la PC del alumno |

### Prompt utilizado (textual)

```
sigue
```

> Contexto: confirmación para avanzar a la Etapa 4. Antes de empezar se comprobó en la carpeta del alumno que `TurnoFacil.API.dll` se había compilado después de agregar los repositorios, así que la Etapa 3 compila contra EF Core real.

### Archivos generados

| Archivo | Descripción |
|---|---|
| `Business/Exceptions/NotFoundException.cs` | Recurso inexistente → 404. |
| `Business/Exceptions/ReglaNegocioException.cs` | Datos inválidos → 400. Guarda una lista de errores para informarlos todos juntos. |
| `Business/Exceptions/ConflictoException.cs` | Conflicto con los datos existentes → 409. |
| `Business/DTOs/PersonaDto.cs` | DTO base abstracto. Su constructor recibe una `Persona` y llama a `ObtenerDescripcion()` (polimorfismo). |
| `Business/DTOs/Clientes/ClienteDto.cs` | Salida: hereda de `PersonaDto` y agrega DNI, teléfono y email. |
| `Business/DTOs/Clientes/ClienteGuardarDto.cs` | Entrada de POST y PUT. |
| `Business/DTOs/Profesionales/ProfesionalDto.cs` | Salida: hereda de `PersonaDto` y agrega la especialidad. |
| `Business/DTOs/Profesionales/ProfesionalGuardarDto.cs` | Entrada de POST y PUT. |
| `Business/Services/ValidadorPersona.cs` | Recibe una `Persona`, ejecuta `Validar()` y lanza `ReglaNegocioException` si hay errores. |
| `Business/Interfaces/IClienteService.cs` | Contrato del servicio de clientes. |
| `Business/Interfaces/IProfesionalService.cs` | Contrato del servicio de profesionales. |
| `Business/Services/ClienteService.cs` | Validación, DNI único y restricción de borrado. |
| `Business/Services/ProfesionalService.cs` | Validación y restricción de borrado. |

### Flujo de un alta de cliente

```
ClienteGuardarDto ──► new Cliente(...)              limpia espacios, email en minúsculas
                  ──► ValidadorPersona.Validar()    Persona.Validar() → Cliente.ValidarDatosPropios()
                         └─ errores → ReglaNegocioException (400)
                  ──► ExisteDniAsync()              ¿DNI ocupado? → ConflictoException (409)
                  ──► AgregarAsync()                INSERT en SQL Server, se completa el Id
                  ──► new ClienteDto(cliente)       PersonaDto llama a ObtenerDescripcion()
```

### Dónde está el polimorfismo (para la defensa)

1. **`ValidadorPersona.Validar(Persona persona)`**: `ClienteService` le pasa un `Cliente` y `ProfesionalService` un `Profesional`. El mismo código produce errores distintos ("El DNI es obligatorio." o "La especialidad es obligatoria.") según el objeto real, sin ningún `if` de tipo.
2. **`PersonaDto(Persona persona)`**: el constructor base llama a `persona.ObtenerDescripcion()`. Devuelve "Pérez, Juan — DNI 30111222" o "Ana López — Colorista" según el tipo real.

Además, los DTOs **replican la herencia** del dominio: `ClienteDto : PersonaDto` y `ProfesionalDto : PersonaDto`. Las propiedades comunes (Id, Nombre, Apellido, NombreCompleto, Descripcion) se cargan en un solo lugar.

### Decisiones de implementación de esta etapa

- **Cambio respecto de la planificación (sección 8.3):** el plan proponía atributos `[Required]` en los DTOs, además de `Validar()` en la entidad. Se dejó **la entidad como única fuente de las reglas**: los DTOs de entrada aceptan `null` y la entidad devuelve los mensajes en español. Así cada regla se escribe una sola vez y todos los errores de datos llegan con el mismo formato. Los JSON mal formados (por ejemplo, texto donde va un número) los sigue rechazando ASP.NET con 400 automáticamente.
- **Un único DTO de entrada por entidad** (`ClienteGuardarDto` y `ProfesionalGuardarDto`) para POST y PUT, en lugar de `ClienteCrearDto`: los datos son los mismos en ambos casos.
- **Modificar verifica primero que el Id exista.** Un PUT a un Id inexistente responde 404 aunque el cuerpo esté vacío.
- **Errores acumulados:** con el cuerpo vacío, el alta de cliente informa los 4 errores juntos (nombre, apellido, DNI y teléfono) en lugar de uno por vez.

### Verificación realizada

Se compilaron Entities, Repositories y Business juntos (sustituto de EF Core en memoria). Se ejecutaron 23 comprobaciones sobre los servicios, con los mismos IDs que la batería de pruebas del plan. **Todas OK**:

- **Clientes:** C01 a C07, C09 a C14, cuerpo vacío con 4 errores y modificar un inexistente (404).
- **Profesionales:** P01 a P06.
- **Polimorfismo:** la descripción de `ClienteDto` y de `ProfesionalDto`.
- **JSON:** `ClienteDto` serializado con las opciones web de ASP.NET incluye propiedades propias y heredadas en camelCase:

```json
{"dni":"30111222","telefono":"3519999999","email":null,"id":1,"nombre":"Juan","apellido":"Pérez","nombreCompleto":"Juan Pérez","descripcion":"Pérez, Juan — DNI 30111222"}
```

**Pendiente:** `dotnet build` en la PC del alumno. Los servicios todavía no se registran en `Program.cs` ni tienen endpoints (Etapa 6).

### Correcciones y modificaciones

_Ninguna por ahora._

---

## Prompt 06 — Etapa 5: IGestorTurnos, TurnoService y DashboardService

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 5 · Business (2): disponibilidad, estados y dashboard |
| Herramienta | Claude (Anthropic) |
| Objetivo | Implementar la lógica principal del sistema: el control de disponibilidad y reservas. |
| Estado | Aprobado (verificado; ver abajo) |

### Prompt utilizado (textual)

```
revisa el resultado de cada etapa y continua sin mi confirmacion a no ser q sea estrictamente necesario
```

> Contexto: a partir de este prompt la IA avanza por las etapas 5 a 10 sin esperar confirmación entre una y otra. Revisa el resultado de cada etapa antes de pasar a la siguiente. Antes de empezar se comprobó en la carpeta del alumno que la Etapa 4 compiló (`TurnoFacil.API.dll` posterior a los servicios).

### Archivos generados

| Archivo | Descripción |
|---|---|
| `Business/Interfaces/IGestorTurnos.cs` | **Interfaz propia del TP**: contrato de todas las operaciones de turnos. |
| `Business/Interfaces/IDashboardService.cs` | Contrato del resumen. |
| `Business/Services/TurnoService.cs` | Implementa `IGestorTurnos`: reglas R1 a R12. |
| `Business/Services/DashboardService.cs` | Conteos y próximos turnos. |
| `Business/Services/HorarioAtencion.cs` | Constantes del horario: de 09:00 a 20:00, con el último inicio a las 19:00 (D4). |
| `Business/DTOs/Turnos/TurnoCrearDto.cs` | Entrada de POST. |
| `Business/DTOs/Turnos/TurnoReprogramarDto.cs` | Entrada de PUT (profesional, fecha y hora). |
| `Business/DTOs/Turnos/TurnoEstadoDto.cs` | Entrada de PUT `/estado`. |
| `Business/DTOs/Turnos/TurnoDto.cs` | Salida, con los nombres del cliente y del profesional, la hora de fin y `esModificable`. |
| `Business/DTOs/DashboardDto.cs` | Salida del dashboard. |

### Orden de validación al registrar un turno

```
1. R1  Campos obligatorios (se informan todos juntos)           → 400
2. R2  ¿Existe el cliente?                                       → 400
3. R3  ¿Existe el profesional?                                   → 400
4. R5  ¿Empieza entre 09:00 y 19:00?                             → 400
   R4  ¿Fecha + hora es posterior a ahora?                       → 400
5. R6  ¿Hay un turno no cancelado del profesional a < 60 min?    → 409
6. new Turno(...) → estado Pendiente → INSERT                    → 201
```

Al reprogramar se repite todo, excluyendo el propio turno (R11). Antes, `Turno.Reprogramar()` rechaza los turnos cancelados o finalizados (R12).

### Decisiones de implementación de esta etapa

- **La hora se recibe como texto** (`"10:00"`). Se verificó en el entorno de la IA que el convertidor JSON de .NET 8 rechaza `"10:00"` para `TimeOnly` y solo acepta `"10:00:00"`. Los `<input type="time">` envían el primer formato. `TurnoService` acepta `HH:mm`, `HH:mm:ss` y `H:mm`, y si el formato es incorrecto responde en español.
- **El estado se recibe como texto** y se compara sin distinguir mayúsculas con los nombres del enum. Un valor inválido devuelve las opciones permitidas. Se rechazan los números, aunque `Enum.TryParse` los aceptaría.
- **Reloj inyectado (`TimeProvider`, incluido en .NET 8)** en lugar de `DateTime.Now`. Así las pruebas fijan "ahora" y verifican las reglas de fechas pasadas sin depender del día en que se ejecuten.
- **Conversión de errores de dominio:** `AplicarReglaDeDominio()` convierte la `InvalidOperationException` de la entidad `Turno` en `ReglaNegocioException` (400) con el mismo mensaje.
- **Después de guardar, el turno se vuelve a leer** para que la respuesta tenga el nombre actualizado del profesional, por ejemplo al cambiar de profesional.
- **El dashboard consulta en secuencia** (un `await` después de otro): un `DbContext` no admite consultas simultáneas.
- **Pendientes y confirmados se cuentan desde hoy en adelante**, como define la sección 9.4 del plan.

### Verificación realizada

1. **Compilación del proyecto completo contra EF Core 8.0.34 real**, con las DLL que descargó la compilación del alumno: 0 advertencias, con *TreatWarningsAsErrors*.
2. **51 comprobaciones de servicio** con el reloj fijado en el 01/12/2026 a las 10:30, sobre un sustituto de EF Core en memoria. El sustituto trabaja con una copia por petición, guarda solo con `SaveChanges` y aplica las restricciones de la base. **Todas OK**:
   - T01 a T25 de la batería del plan.
   - Hoy con hora pasada y con hora futura; 08:59 y 19:01 fuera de horario; hora mal escrita.
   - Estado vacío o inexistente; Pendiente → Finalizado rechazado.
   - Reprogramar al pasado o un turno inexistente.
   - **Un 409 al reprogramar no deja el turno modificado.**
   - Filtro con estado inválido; dashboard (totales, hoy, pendientes, confirmados, próximos).

Ejemplo de mensaje 409:

> Ana López ya tiene un turno el 03/12/2026 de 10:00 a 11:00, que se superpone con el horario pedido (10:30 a 11:30).

### Correcciones y modificaciones

_Ninguna._

---

## Prompt 07 — Etapa 6: Controllers, middleware de errores y Program.cs

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 6 · Controllers + manejo de errores + inyección de dependencias |
| Herramienta | Claude (Anthropic) |
| Objetivo | Exponer la lógica como API REST con los métodos y códigos HTTP correctos. |
| Estado | Aprobado (verificado; ver abajo) |

### Prompt utilizado

El mismo de la Etapa 5: avanzar sin confirmación entre etapas (ver Prompt 06).

### Archivos generados o modificados

| Archivo | Acción | Descripción |
|---|---|---|
| `Controllers/ClientesController.cs` | Nuevo | GET (con `?busqueda`), GET `{id}`, POST, PUT, DELETE. |
| `Controllers/ProfesionalesController.cs` | Nuevo | GET, GET `{id}`, POST, PUT, DELETE. |
| `Controllers/TurnosController.cs` | Nuevo | GET (con filtros), GET `{id}`, POST, PUT, PUT `{id}/estado`, DELETE. Depende de `IGestorTurnos`. |
| `Controllers/DashboardController.cs` | Nuevo | GET. |
| `Middleware/ManejoErroresMiddleware.cs` | Nuevo | Excepción → 400, 404, 409 o 500 en formato ProblemDetails. |
| `Middleware/RespuestaModeloInvalido.cs` | Nuevo | Errores de formato (JSON inválido, tipos incorrectos) en español, con el mismo formato. |
| `Program.cs` | Modificado | Registra repositorios, servicios, `TimeProvider`, middleware y archivos estáticos. |
| `Properties/launchSettings.json` | Modificado | `launchUrl` vacío: al ejecutar se abre el frontend; Swagger sigue en `/swagger`. |
| `TurnoFacil.http` | Modificado | Peticiones de prueba para todos los endpoints, con los IDs de la batería. |

### Formato de error (todas las respuestas 4xx y 5xx)

```json
{
  "title": "Datos inválidos",
  "status": 400,
  "detail": "El nombre es obligatorio. El DNI es obligatorio.",
  "instance": "/api/clientes",
  "errores": ["El nombre es obligatorio.", "El DNI es obligatorio."]
}
```

### Decisiones de implementación de esta etapa

- **Nombres de acción sin sufijo `Async`** (`ObtenerPorId` y no `ObtenerPorIdAsync`). ASP.NET Core quita ese sufijo de los nombres de acción, y `CreatedAtAction(nameof(...))` fallaría al armar el header `Location`.
- **Se quitó `UseHttpsRedirection()`**. Con el perfil `http` no hay puerto HTTPS y solo generaba una advertencia en la consola. El frontend y la API comparten el mismo origen.
- **El middleware va primero en el pipeline**, para atrapar las excepciones de todo lo que viene después.
- **`DbUpdateException` → 409**: segunda barrera si SQL Server rechaza un cambio (por ejemplo, dos altas con el mismo DNI en el mismo instante). Se registra en la consola.
- **Errores 500 sin detalles internos** en la respuesta; el detalle completo va solo a la consola.

### Verificación realizada

1. **Compilación contra EF Core real:** 0 advertencias.
2. **API levantada en el entorno de la IA** con el `Program.cs` real (controllers, middleware, servicios, repositorios y Swagger reales) y EF Core reemplazado por el sustituto en memoria. **56 pruebas HTTP** con la batería del plan (C01–C14, P01–P06, T01–T25, D01–D02) más 9 de formato y errores (H01–H09):
   - Códigos 200, 201 (con `Location`), 204, 400, 404 y 409 donde corresponde.
   - `Content-Type: application/problem+json` en los errores.
   - JSON con tipo incorrecto, JSON mal escrito, cuerpo vacío, fecha inválida en el filtro, Id no numérico (404), hora inválida.
   - Swagger documenta todos los endpoints.

### Correcciones y modificaciones

#### Corrección 1 — mensaje duplicado en errores de formato

Al revisar los mensajes, un JSON con un tipo incorrecto (`"clienteId": "abc"`) devolvía dos errores: el mensaje genérico "El cuerpo de la petición falta o no es un JSON válido." y el concreto del campo. Se cambió `RespuestaModeloInvalido` para que el mensaje genérico aparezca **solo si no hay un error de campo más concreto**. Se repitió la batería: 56/56 OK.

---

## Prompt 08 — Etapas 7, 8 y 9: Frontend (Inicio, Clientes, Profesionales y Turnos)

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapas | 7 · Base del frontend y Dashboard — 8 · Clientes y Profesionales — 9 · Turnos |
| Herramienta | Claude (Anthropic) |
| Objetivo | Construir las 4 pantallas con HTML5, CSS3 y JavaScript vainilla, consumiendo la API con `fetch()`. |
| Estado | Aprobado (verificado; ver abajo) |

### Prompt utilizado

El mismo de la Etapa 5: avanzar sin confirmación entre etapas (ver Prompt 06). Se mantuvieron la identidad visual y las pantallas definidas en el prompt 01 (secciones 9 y 10) y las decisiones D10, D11 y D12.

### Archivos generados (`TurnoFacil.API/wwwroot/`)

| Archivo | Descripción |
|---|---|
| `index.html` + `js/dashboard.js` | Inicio: 5 tarjetas (turnos de hoy, pendientes, confirmados, clientes, profesionales), próximos turnos y botón "Nuevo turno". |
| `clientes.html` + `js/clientes.js` | Tabla, buscador mientras se escribe, alta y edición en un modal, eliminación con confirmación. |
| `profesionales.html` + `js/profesionales.js` | Tarjetas con iniciales y especialidad, alta, edición y eliminación. |
| `turnos.html` + `js/turnos.js` | Tabla con filtros (fecha, profesional, estado, "Hoy", "Limpiar"), alta, reprogramación, confirmar, finalizar, cancelar y eliminar. |
| `js/api.js` | Todas las llamadas `fetch()` en un solo lugar. Convierte las respuestas de error (ProblemDetails) en `ErrorApi` con el mensaje del backend. |
| `js/ui.js` | Funciones compartidas: avisos, confirmación, modales, errores de formulario, formatos de fecha y hora, escape de HTML. |
| `css/styles.css` | Hoja única con la paleta de TurnoFácil como variables CSS. |
| `img/logo.svg` | Logo original: tijera estilizada sobre el color primario. |

### Decisiones de implementación

- **Módulos ES (`<script type="module">`)**: son JavaScript estándar del navegador, sin frameworks ni herramientas de compilación. Permiten `import` entre archivos (`api.js`, `ui.js`) y evitan variables globales.
- **Delegación de eventos**: un solo `addEventListener` en el `<tbody>` atiende los botones de todas las filas, incluso las que se vuelven a dibujar.
- **`<dialog>` nativo de HTML5** para los formularios y las confirmaciones, sin librerías.
- **Validación en dos niveles**: el frontend replica las reglas para avisar antes de enviar (mensajes debajo de cada campo). El backend vuelve a validar todo. Sus errores 400 y 409 se muestran dentro del formulario.
- **Seguridad**: todo dato que viene de la API pasa por `escaparHtml()` antes de insertarse con `innerHTML`. Así un nombre con etiquetas HTML no se interpreta como código.
- **Selectores de cliente y profesional** con el campo `descripcion` que arma el backend por polimorfismo, por ejemplo "Pérez, Juan — DNI 30111222". Permite distinguir clientes con el mismo nombre.
- **Botones según el estado del turno** (D12):
  - Pendiente: Confirmar, Editar, Cancelar y Eliminar.
  - Confirmado: Finalizar, Editar, Cancelar y Eliminar.
  - Cancelado o Finalizado: solo Eliminar.
- **Fechas sin corrimiento de zona horaria**: `"2026-12-03"` se formatea separando año, mes y día, y no con `new Date("2026-12-03")`, que la interpretaría en UTC.
- **"Nuevo turno" desde el inicio**: abre `turnos.html?nuevo=1`, que muestra el formulario directamente.

### Verificación realizada

1. **Capturas de las 4 pantallas** en Chrome (1366 px y 420 px), con datos de ejemplo cargados por la API.
2. **41 pruebas de punta a punta con Chrome + Playwright**: altas, ediciones, bajas, búsqueda, filtros, cambios de estado, mensajes 400 y 409 en pantalla, escape de HTML, API caída, recarga de datos, peticiones `fetch` observadas y ausencia de errores de JavaScript. **41/41 OK.** El detalle está en `docs/02-pruebas.md`, sección 5.

### Correcciones y modificaciones

#### Corrección 1 — campo "Cliente fijo" visible en el alta de turno

Al revisar la captura del formulario "Nuevo turno" se vio un bloque "Cliente" vacío, que solo debe aparecer al reprogramar. **Causa:** la clase `.campo` define `display: flex`, y eso anula el atributo `hidden` de HTML. **Solución:** se agregó en `styles.css` la regla `[hidden] { display: none !important; }`.

#### Corrección 2 — tabla de turnos en dos renglones

En la captura de Turnos, los botones de acción saltaban a dos renglones y algunos horarios se cortaban ("09:00 –" arriba y "10:00" abajo). **Solución:**
- Columnas de fecha, horario, estado y acciones sin corte de línea (clase `sin-corte`).
- Padding de celdas más compacto.
- "Eliminar" como ícono de papelera, con `title` y `aria-label` "Eliminar turno".
- Altura uniforme de 40 px en inputs y selects, que además alinea las etiquetas de los filtros.

#### Corrección 3 — prueba automática (no la aplicación)

En la primera ejecución fallaron 9 pruebas: leían el aviso anterior, que seguía visible, en lugar del nuevo. Se cambió la prueba para esperar un aviso con el texto concreto. 41/41 OK sin cambios en la aplicación.

---

## Prompt 09 — Etapa 10: Pruebas integrales, documentación y cierre

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Etapa | 10 · Pruebas integrales y revisión final |
| Herramienta | Claude (Anthropic) |
| Objetivo | Ejecutar la batería completa, documentar los resultados y dejar el proyecto listo para defender. |
| Estado | Completo. Pendiente: repetir las pruebas de la sección 6 de `docs/02-pruebas.md` con el SQL Server de la PC. |

### Prompt utilizado

El mismo de la Etapa 5: avanzar sin confirmación entre etapas (ver Prompt 06).

### Qué se hizo

1. **Regresión completa desde cero**, con todas las suites de las etapas anteriores contra el código final:
   - Compilación contra EF Core 8.0.34 real: 0 advertencias.
   - Entidades: 20 comprobaciones y 3 errores de compilación esperados.
   - Repositorios: 37. Servicios de clientes y profesionales: 23. `TurnoService` y `DashboardService`: 51.
   - API HTTP: 56. Navegador: 41.
   - **Total: 231 comprobaciones automáticas, todas OK.**
2. **`docs/02-pruebas.md`**: cada requisito de la sección 12 del enunciado con cómo se prueba, el resultado esperado y el obtenido. Las tablas se generaron directamente de las salidas de las pruebas, sin transcribir a mano.
3. **Pruebas manuales para la PC del alumno** (sección 6 del documento): 11 pasos con la base real, incluida la persistencia después de reiniciar la API.
4. **README** final: requisitos, cómo crear la base, cómo ejecutar, estructura y dónde está cada concepto de POO.
5. **Planificación**: se agregó la sección 18 con los ajustes hechos durante el desarrollo.

### Limitación del entorno de la IA (para la defensa)

La IA no puede conectarse al SQL Server de la PC del alumno. Por eso:
- La estructura de la base se verificó revisando la migración generada en la PC.
- El comportamiento de la base (DNI único, claves foráneas, borrado restringido) se reprodujo en un sustituto en memoria, que se usó en las pruebas automáticas.
- La persistencia real se confirma con los pasos de la sección 6 de `docs/02-pruebas.md` y con `docs/sql/01-verificacion-esquema.sql`.

### Correcciones y modificaciones

_Ninguna._

---

## Prompt 10 — Subir el proyecto a GitHub

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Herramienta | Claude (Anthropic) |
| Objetivo | Publicar el proyecto en el repositorio `thiagocvs/CarlosElGrande`. |
| Estado | Subido por el alumno desde su PC |

### Prompt utilizado (textual)

```
agrega el proyecto a este repo https://github.com/thiagocvs/CarlosElGrande.git
```

### Resultado

- La sesión de la IA no tenía una cuenta de GitHub vinculada, así que no pudo hacer el push. Se le dieron al alumno los comandos `git init`, `add`, `commit`, `remote add` y `push` para ejecutarlos desde la carpeta del proyecto.
- Antes de publicar se revisaron los archivos en busca de datos personales. En el Prompt 03 estaba copiada la ruta local de Windows del alumno; se reemplazó por una ruta genérica. No hay contraseñas: la conexión a SQL Server usa autenticación de Windows.

---

## Prompt 11 — Organizar el repositorio en backend, frontend y prompts

| Campo | Detalle |
|---|---|
| Fecha | 26/11/2026 |
| Herramienta | Claude (Anthropic) |
| Objetivo | Separar el repositorio en una carpeta `backend`, una carpeta `frontend` y un archivo con todos los prompts. |
| Estado | Completo (verificado). Falta que el alumno suba los cambios. |

### Prompt utilizado (textual)

```
organiza el repo, tien q haber una carpeta backend, otra frontend y el archivo con los prompts, adentro de esas carpetas todo lo relacionado
```

### Situación encontrada

El primer push (Prompt 10) se hizo desde adentro de `TurnoFacil.API`. Por eso el repositorio:

- no tenía la solución `.sln`, el README, la documentación ni los prompts;
- **sí tenía `bin/` y `obj/`** (154 archivos compilados), porque el `.gitignore` estaba en la carpeta de arriba.

### Nueva estructura

```
CarlosElGrande/
├── README.md
├── PROMPTS.md                ← todos los prompts (01 a 11) en un solo archivo
├── .gitignore                ← excluye bin/, obj/, .vs/
├── backend/
│   ├── TurnoFacil.sln
│   ├── TurnoFacil.API/       ← Entities, Data, Business, Controllers, Middleware
│   └── docs/                 ← planificación, pruebas, consultas LINQ, script SQL
└── frontend/                 ← index.html, clientes.html, profesionales.html, turnos.html, css/, js/, img/
```

### Cambios en el código

| Archivo | Cambio |
|---|---|
| `backend/TurnoFacil.API/Program.cs` | La API ya no sirve `wwwroot`. Sirve la carpeta `frontend/` del repositorio con `PhysicalFileProvider`. Si no la encuentra, deja un aviso en la consola y sigue funcionando la API. |
| `backend/TurnoFacil.API/appsettings.json` | Nueva opción `"Frontend": { "Carpeta": "../../frontend" }`, relativa al proyecto. |
| `frontend/js/api.js` | Solo cambió un comentario. Las peticiones siguen usando `/api/...` porque el frontend y la API comparten la dirección `http://localhost:5298`. **Se mantiene la decisión D10**: no hace falta CORS. |
| Documentación | Rutas actualizadas a `backend/docs/...` y referencias a los prompts apuntando a `PROMPTS.md`. Se agregó una fila en la sección 18 de la planificación. |

### Verificación realizada

Se repitió toda la batería con la nueva estructura. La API se levantó desde `backend/TurnoFacil.API`, encontrando el frontend con la ruta por defecto `../../frontend`:

- Compilación contra EF Core 8.0.34 real: 0 advertencias.
- Entidades, repositorios, servicios de clientes y profesionales, y `TurnoService`: todo OK.
- 56/56 pruebas HTTP y 41/41 pruebas de navegador.

### Correcciones y modificaciones

_Ninguna._
