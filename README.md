# TurnoFácil

Sistema de gestión de turnos para una peluquería. Trabajo Práctico Integrador Individual de Programación II, Tecnicatura en Desarrollo de Software.

Permite a la recepción administrar **clientes**, **profesionales** y **turnos** de 60 minutos. Evita reservas superpuestas, turnos en el pasado o fuera del horario de atención (09:00 a 20:00), y controla los estados del turno (Pendiente → Confirmado → Finalizado, o Cancelado).

**Stack:** ASP.NET Core Web API .NET 8 · C# · Entity Framework Core 8 · SQL Server · HTML5 + CSS3 + JavaScript vainilla (`fetch`).

## Estructura del repositorio

```
├── backend/                     API REST en capas
│   ├── TurnoFacil.sln
│   ├── TurnoFacil.API/
│   │   ├── Entities/            Persona (abstracta), Cliente, Profesional, Turno, EstadoTurno
│   │   ├── Data/                DbContext, configuraciones Fluent API, migraciones
│   │   │   └── Repositories/    interfaces + implementaciones con LINQ
│   │   ├── Business/            reglas de negocio
│   │   │   ├── Interfaces/      IGestorTurnos (interfaz propia), IClienteService, ...
│   │   │   ├── Services/        TurnoService, ClienteService, ProfesionalService, DashboardService, ValidadorPersona
│   │   │   ├── DTOs/            datos de entrada y salida de la API
│   │   │   └── Exceptions/      NotFound (404), ReglaNegocio (400), Conflicto (409)
│   │   ├── Controllers/         Clientes, Profesionales, Turnos, Dashboard
│   │   ├── Middleware/          manejo de errores → respuestas HTTP
│   │   └── TurnoFacil.http      peticiones de prueba
│   └── docs/                    planificación, pruebas, consultas LINQ, script SQL de verificación
├── frontend/                    4 pantallas: index.html (inicio), clientes.html, profesionales.html, turnos.html
│   ├── css/  js/  img/
└── PROMPTS.md                   registro de todos los prompts usados (01 a 11)
```

Flujo de una petición: **pantalla (fetch)** → **Controller** → **Service** (reglas) → **Repository** (LINQ) → **DbContext** → **SQL Server**.

La API sirve también la carpeta `frontend/` (configurada en `appsettings.json` → `Frontend:Carpeta`). Así el sistema completo funciona en una sola dirección, sin configurar CORS.

## Requisitos

- Visual Studio 2022 (17.8 o superior) con la carga de trabajo "ASP.NET y desarrollo web", o el SDK de .NET 8.
- SQL Server Express (instancia `.\SQLEXPRESS`) con autenticación de Windows.
- SQL Server Management Studio (SSMS) para revisar la base.

## Base de datos

La cadena de conexión está en `backend/TurnoFacil.API/appsettings.json` y apunta a `.\SQLEXPRESS`, base `TurnoFacilDb`. La migración `Inicial` ya está incluida.

**Si la base todavía no existe**, desde la carpeta `backend/TurnoFacil.API`:

```powershell
dotnet tool install --global dotnet-ef --version "8.*"   # solo la primera vez; luego abrir una terminal nueva
dotnet ef database update
```

O en la *Consola del Administrador de paquetes* de Visual Studio (prompt `PM>`): `Update-Database`.

Para revisar la base: abrir `backend/docs/sql/01-verificacion-esquema.sql` en SSMS y ejecutarlo (F5).

## Cómo ejecutar

1. Abrir `backend/TurnoFacil.sln` en Visual Studio.
2. Ejecutar con el perfil **http** (F5), o con `dotnet run` desde `backend/TurnoFacil.API`.
3. Se abre el sistema en **http://localhost:5298**.
   - Documentación interactiva de la API: **http://localhost:5298/swagger**
   - Peticiones de prueba: `backend/TurnoFacil.API/TurnoFacil.http`

> Las pantallas se abren desde la dirección de la API, no haciendo doble clic en los `.html`. Usan módulos de JavaScript y llaman a `/api/...` en esa misma dirección.

## Programación Orientada a Objetos

| Concepto | Dónde |
|---|---|
| Herencia | `Cliente : Persona` y `Profesional : Persona` (`Entities/`) |
| Clase abstracta | `Persona`, con los métodos abstractos `ValidarDatosPropios()` y `ObtenerDescripcion()` |
| Interfaz propia | `IGestorTurnos` (`Business/Interfaces/`), implementada por `TurnoService` y usada por `TurnosController` |
| Encapsulamiento | Setters privados; el estado del turno solo cambia con `Confirmar()`, `Cancelar()`, `Finalizar()` y `Reprogramar()` |
| Polimorfismo | `ValidadorPersona.Validar(Persona)` y `PersonaDto(Persona)`: el mismo código ejecuta la versión de Cliente o de Profesional |

## Endpoints

| Recurso | Métodos |
|---|---|
| `/api/clientes` | `GET` (`?busqueda=`), `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| `/api/profesionales` | `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| `/api/turnos` | `GET` (`?fecha=&profesionalId=&estado=`), `GET /{id}`, `POST`, `PUT /{id}` (reprogramar), `PUT /{id}/estado`, `DELETE /{id}` |
| `/api/dashboard` | `GET` |

Códigos: 200, 201 (con `Location`), 204, 400 (datos inválidos), 404 (no existe), 409 (horario ocupado, DNI repetido, o borrado con turnos asociados).

## Documentación

- [Planificación técnica](backend/docs/01-planificacion.md), con la sección 18 de ajustes durante el desarrollo
- [Documento de pruebas](backend/docs/02-pruebas.md): 231 comprobaciones automáticas y pasos para verificar con SQL Server
- [Consultas LINQ explicadas](backend/docs/consultas-linq.md)
- [Verificación de la base (SQL)](backend/docs/sql/01-verificacion-esquema.sql)
- [Registro de prompts](PROMPTS.md)
