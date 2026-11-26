# TurnoFácil — Consultas LINQ

Explicación de las consultas de los repositorios (`backend/TurnoFacil.API/Data/Repositories`).
El SQL de cada ejemplo es **aproximado**: el SQL real se ve en la consola de la API al ejecutarla, porque EF Core registra cada comando que manda a SQL Server.

---

## Conceptos que se repiten

| Concepto | Qué hace | Dónde se usa |
|---|---|---|
| `IQueryable<T>` | Representa una consulta **todavía no ejecutada**. Se le pueden ir sumando `Where`, `OrderBy`, etc., y EF arma un único SQL al final. | En todas las consultas con filtros opcionales. |
| Ejecución diferida | La consulta recién va a la base con `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync` o `CountAsync`. | Todas. |
| `AsNoTracking()` | EF no guarda una copia para detectar cambios. Más liviano; se usa cuando los datos son solo para mostrar. | Listados, búsquedas, superposición, dashboard. |
| Con seguimiento (sin `AsNoTracking`) | EF recuerda los valores originales. Al llamar `SaveChangesAsync`, compara y genera un `UPDATE` solo con las columnas que cambiaron. | `ObtenerPorIdAsync` (para modificar y guardar). |
| `Include()` | Trae entidades relacionadas en la misma consulta (`JOIN`). | Turnos con su cliente y profesional. |
| `AnyAsync()` | Devuelve `true`/`false` con `EXISTS`, sin traer los registros. | Existencia, DNI repetido, turnos asociados. |
| `async` / `await` | La consulta no bloquea el hilo mientras SQL Server responde; la API puede atender otras peticiones. | Todas. |

---

## Clientes — `ClienteRepository`

### 1. Listado con búsqueda opcional — `ObtenerTodosAsync(busqueda)`

```csharp
IQueryable<Cliente> consulta = _context.Clientes.AsNoTracking();

if (!string.IsNullOrWhiteSpace(busqueda))
{
    string texto = busqueda.Trim();
    consulta = consulta.Where(c =>
        c.Nombre.Contains(texto) ||
        c.Apellido.Contains(texto) ||
        (c.Nombre + " " + c.Apellido).Contains(texto) ||
        c.Dni.Contains(texto));
}

return await consulta.OrderBy(c => c.Apellido).ThenBy(c => c.Nombre).ToListAsync();
```

```sql
SELECT * FROM Clientes c
WHERE c.Nombre LIKE '%pér%' OR c.Apellido LIKE '%pér%'
   OR (c.Nombre + ' ' + c.Apellido) LIKE '%pér%' OR c.Dni LIKE '%pér%'
ORDER BY c.Apellido, c.Nombre;
```

- **Filtro opcional:** si no hay texto, el `Where` no se agrega y se listan todos.
- **`Contains` → `LIKE '%texto%'`**: encuentra coincidencias parciales ("3011" encuentra el DNI 30111222).
- **Nombre completo:** permite buscar "Juan Pérez" aunque nombre y apellido estén en columnas separadas.
- **Mayúsculas:** la intercalación por defecto de SQL Server no distingue mayúsculas ("pérez" = "Pérez"), pero sí acentos ("perez" ≠ "Pérez").

### 2. DNI repetido — `ExisteDniAsync(dni, excluirId)`

```csharp
IQueryable<Cliente> consulta = _context.Clientes.Where(c => c.Dni == dniBuscado);
if (excluirId.HasValue)
    consulta = consulta.Where(c => c.Id != excluirId.Value);
return await consulta.AnyAsync();
```

```sql
SELECT CASE WHEN EXISTS (
    SELECT 1 FROM Clientes c WHERE c.Dni = '30111222' AND c.Id <> 5
) THEN 1 ELSE 0 END;
```

Al **modificar** el cliente 5 se excluye su propio Id. Si no, el sistema creería que "su" DNI ya lo tiene otro cliente.

### 3. Restricción de borrado — `TieneTurnosAsync(id)`

```csharp
return await _context.Turnos.AnyAsync(t => t.ClienteId == id);
```

Se consulta la tabla **Turnos** por la clave foránea. Si devuelve `true`, el servicio responde 409 antes de intentar el `DELETE`.

### 4. Otras

| Método | LINQ | SQL aproximado |
|---|---|---|
| `ObtenerPorIdAsync` | `FirstOrDefaultAsync(c => c.Id == id)` | `SELECT TOP(1) ... WHERE Id = @id` |
| `ExisteAsync` | `AnyAsync(c => c.Id == id)` | `EXISTS (... WHERE Id = @id)` |
| `ContarAsync` | `CountAsync()` | `SELECT COUNT(*) FROM Clientes` |

`ProfesionalRepository` repite las mismas consultas, salvo la búsqueda y el DNI.

---

## Turnos — `TurnoRepository`

### 5. Superposición de turnos — `BuscarSuperpuestoAsync` ★ la consulta principal

```csharp
TimeOnly desde = hora.AddMinutes(-Turno.DuracionMinutos);   // 10:00 → 09:00
TimeOnly hasta = hora.AddMinutes(Turno.DuracionMinutos);    // 10:00 → 11:00

IQueryable<Turno> consulta = _context.Turnos
    .AsNoTracking()
    .Where(t => t.ProfesionalId == profesionalId
             && t.Fecha == fecha
             && t.Estado != EstadoTurno.Cancelado
             && t.Hora > desde
             && t.Hora < hasta);

if (excluirTurnoId.HasValue)
    consulta = consulta.Where(t => t.Id != excluirTurnoId.Value);

return await consulta.OrderBy(t => t.Hora).FirstOrDefaultAsync();
```

```sql
SELECT TOP(1) * FROM Turnos t
WHERE t.ProfesionalId = 1
  AND t.Fecha = '2026-12-03'
  AND t.Estado <> 'Cancelado'
  AND t.Hora > '09:00:00' AND t.Hora < '11:00:00'
  AND t.Id <> 7                         -- solo al reprogramar
ORDER BY t.Hora;
```

**Por qué funciona:** como todos los turnos duran 60 minutos, dos turnos del mismo profesional en la misma fecha se superponen si sus horas de inicio están a menos de 60 minutos de distancia. Para un turno nuevo a las 10:00:

| Turno existente | ¿Está entre 09:00 y 11:00 (sin incluirlas)? | Resultado |
|---|---|---|
| 09:00 (termina 10:00) | No (es igual al límite) | Libre |
| 09:30 | Sí | Choca |
| 10:00 | Sí | Choca |
| 10:59 | Sí | Choca |
| 11:00 (empieza cuando termina el nuevo) | No | Libre |
| 10:00 pero **Cancelado** | Excluido por `Estado <> 'Cancelado'` | Libre (regla 8) |

**Decisiones de diseño:**
- Los límites se calculan **en C#** antes de la consulta. Así SQL Server solo compara valores simples y puede usar el índice `IX_Turnos_ProfesionalId_Fecha`.
- `excluirTurnoId`: al reprogramar, el turno no debe chocar consigo mismo (regla 9).
- Devuelve **el turno que choca** (con `FirstOrDefaultAsync`), no solo `true`/`false`. Así el mensaje de error puede decir "ya tiene un turno a las 09:30".
- El horario de atención 09:00–20:00 (decisión D4) garantiza que `AddMinutes` nunca cruce la medianoche.

### 6. Listado con filtros opcionales — `ObtenerFiltradosAsync(fecha, profesionalId, estado)`

```csharp
IQueryable<Turno> consulta = _context.Turnos
    .AsNoTracking()
    .Include(t => t.Cliente)
    .Include(t => t.Profesional);

if (fecha.HasValue)         consulta = consulta.Where(t => t.Fecha == fecha.Value);
if (profesionalId.HasValue) consulta = consulta.Where(t => t.ProfesionalId == profesionalId.Value);
if (estado.HasValue)        consulta = consulta.Where(t => t.Estado == estado.Value);

return await consulta.OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToListAsync();
```

```sql
SELECT t.*, c.*, p.*
FROM Turnos t
INNER JOIN Clientes c      ON t.ClienteId = c.Id
INNER JOIN Profesionales p ON t.ProfesionalId = p.Id
WHERE t.Fecha = '2026-12-03' AND t.ProfesionalId = 1 AND t.Estado = 'Pendiente'
ORDER BY t.Fecha, t.Hora;
```

- **Composición de consultas:** cada filtro suma un `AND` solo si llegó un valor. Con los tres en `null`, se listan todos los turnos.
- **`Include`:** trae el nombre del cliente y del profesional en la misma consulta. Sin `Include`, las propiedades `Cliente` y `Profesional` quedarían en `null`.
- **Enum como texto:** `t.Estado == EstadoTurno.Pendiente` se traduce a `= 'Pendiente'` gracias a la conversión configurada en `TurnoConfiguration`.

### 7. Dashboard

```csharp
// Turnos del día (sin cancelados)
_context.Turnos.CountAsync(t => t.Fecha == fecha && t.Estado != EstadoTurno.Cancelado);

// Pendientes o confirmados desde hoy
_context.Turnos.CountAsync(t => t.Estado == estado && t.Fecha >= desde);

// Próximos turnos
_context.Turnos.AsNoTracking()
    .Include(t => t.Cliente).Include(t => t.Profesional)
    .Where(t => (t.Estado == EstadoTurno.Pendiente || t.Estado == EstadoTurno.Confirmado)
             && (t.Fecha > fecha || (t.Fecha == fecha && t.Hora >= hora)))
    .OrderBy(t => t.Fecha).ThenBy(t => t.Hora)
    .Take(cantidad)
    .ToListAsync();
```

```sql
SELECT TOP(5) ... FROM Turnos t JOIN Clientes ... JOIN Profesionales ...
WHERE t.Estado IN ('Pendiente', 'Confirmado')
  AND (t.Fecha > '2026-12-03' OR (t.Fecha = '2026-12-03' AND t.Hora >= '10:30:00'))
ORDER BY t.Fecha, t.Hora;
```

- `CountAsync(condición)` → `SELECT COUNT(*) ... WHERE ...`: SQL Server cuenta sin traer filas.
- **"Próximo"** = un día posterior a hoy, o hoy desde la hora actual en adelante. Como fecha y hora están en columnas separadas, hace falta la condición con `OR`.
- `Take(5)` → `TOP(5)`: solo viajan 5 filas.

---

## Guardar, modificar y eliminar

| Método | Qué hace EF Core |
|---|---|
| `AgregarAsync` | `Add` marca la entidad como nueva → `SaveChangesAsync` ejecuta `INSERT` y completa el `Id` generado por SQL Server. |
| `GuardarCambiosAsync` | La entidad se obtuvo **con seguimiento**. El servicio la modifica con sus métodos (`Actualizar`, `Reprogramar`, `Cancelar`...) y `SaveChangesAsync` ejecuta un `UPDATE` solo con las columnas modificadas. |
| `EliminarAsync` | `Remove` marca la entidad para borrar → `SaveChangesAsync` ejecuta `DELETE`. |

Ejemplo de reprogramación:

```sql
UPDATE Turnos SET Fecha = '2026-12-04', Hora = '15:00:00' WHERE Id = 7;
```

---

## Verificación realizada

Las consultas de los tres repositorios se ejecutaron sobre datos de prueba en memoria (LINQ sobre listas, con un sustituto mínimo de EF Core) y pasaron 37 comprobaciones:

- Orden y búsqueda de clientes.
- DNI repetido con y sin exclusión.
- Turnos asociados y conteos.
- Los 11 casos de superposición de la tabla anterior.
- Los filtros solos y combinados.
- Los indicadores del dashboard.
- Guardar y eliminar.

La traducción a SQL y la diferencia de mayúsculas y acentos de SQL Server se verifican al probar los endpoints en la Etapa 6.
