/* =====================================================================
   TurnoFácil — Verificación de la base después de la migración inicial
   Etapa 2 · Se ejecuta en SSMS conectado a .\SQLEXPRESS

   Parte 1: muestra tablas, columnas, claves foráneas e índices.
   Parte 2: prueba las restricciones dentro de una transacción que al
            final se deshace (ROLLBACK). No queda ningún dato guardado.
            (Los Id autoincrementales sí avanzan: es normal que el primer
            cliente real tenga Id 2 si se ejecutó esta parte antes.)
   ===================================================================== */

USE TurnoFacilDb;
GO

/* ---------------------------------------------------------------------
   PARTE 1 — Estructura
   --------------------------------------------------------------------- */

-- 1.1 Tablas. Esperado: Clientes, Profesionales, Turnos y __EFMigrationsHistory.
--     No debe existir una tabla "Personas" (Persona es abstracta y no se mapea).
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- 1.2 Columnas, tipos, longitudes y si admiten NULL.
--     Esperado: Dni varchar(8), Telefono varchar(20), Email nvarchar(100) NULL,
--     Fecha date, Hora time(0), Estado varchar(20).
SELECT
    c.TABLE_NAME               AS Tabla,
    c.COLUMN_NAME              AS Columna,
    c.DATA_TYPE                AS Tipo,
    c.CHARACTER_MAXIMUM_LENGTH AS Longitud,
    c.DATETIME_PRECISION       AS Precision,
    c.IS_NULLABLE              AS AdmiteNull
FROM INFORMATION_SCHEMA.COLUMNS c
WHERE c.TABLE_NAME IN ('Clientes', 'Profesionales', 'Turnos')
ORDER BY c.TABLE_NAME, c.ORDINAL_POSITION;

-- 1.3 Claves foráneas. Esperado: dos FK desde Turnos.
--     AccionAlBorrar = NO_ACTION: así traduce SQL Server el DeleteBehavior.Restrict.
SELECT
    fk.name                                      AS ClaveForanea,
    OBJECT_NAME(fk.parent_object_id)             AS TablaHija,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS Columna,
    OBJECT_NAME(fk.referenced_object_id)         AS TablaPadre,
    fk.delete_referential_action_desc            AS AccionAlBorrar
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
ORDER BY fk.name;

-- 1.4 Índices. Esperado: IX_Clientes_Dni (único), IX_Turnos_ClienteId e
--     IX_Turnos_ProfesionalId_Fecha (compuesto), además de las claves primarias.
SELECT
    OBJECT_NAME(i.object_id) AS Tabla,
    i.name                   AS Indice,
    i.is_unique              AS EsUnico,
    i.is_primary_key         AS EsClavePrimaria,
    STRING_AGG(COL_NAME(ic.object_id, ic.column_id), ', ')
        WITHIN GROUP (ORDER BY ic.key_ordinal) AS Columnas
FROM sys.indexes i
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
WHERE OBJECT_NAME(i.object_id) IN ('Clientes', 'Profesionales', 'Turnos')
GROUP BY i.object_id, i.name, i.is_unique, i.is_primary_key
ORDER BY Tabla, Indice;
GO

/* ---------------------------------------------------------------------
   PARTE 2 — Restricciones (todo se deshace al final)
   --------------------------------------------------------------------- */

SET XACT_ABORT OFF;
BEGIN TRANSACTION;

DECLARE @clienteId INT, @profesionalId INT;

INSERT INTO Clientes (Nombre, Apellido, Dni, Telefono, Email)
VALUES ('Juan', 'Pérez', '30111222', '3515551234', NULL);
SET @clienteId = SCOPE_IDENTITY();

INSERT INTO Profesionales (Nombre, Apellido, Especialidad)
VALUES ('Ana', 'López', 'Colorista');
SET @profesionalId = SCOPE_IDENTITY();

INSERT INTO Turnos (ClienteId, ProfesionalId, Fecha, Hora, Estado)
VALUES (@clienteId, @profesionalId, '2026-12-03', '10:00', 'Pendiente');

PRINT 'OK: cliente, profesional y turno insertados.';

-- 2.1 DNI repetido → esperado: error 2601 (índice único).
BEGIN TRY
    INSERT INTO Clientes (Nombre, Apellido, Dni, Telefono)
    VALUES ('Otro', 'Cliente', '30111222', '3515550000');
    PRINT 'FALLA: se aceptó un DNI repetido.';
END TRY
BEGIN CATCH
    PRINT CONCAT('OK DNI único → error ', ERROR_NUMBER(), ': ', ERROR_MESSAGE());
END CATCH;

-- 2.2 Turno con un cliente inexistente → esperado: error 547 (clave foránea).
BEGIN TRY
    INSERT INTO Turnos (ClienteId, ProfesionalId, Fecha, Hora, Estado)
    VALUES (-1, @profesionalId, '2026-12-03', '12:00', 'Pendiente');
    PRINT 'FALLA: se aceptó un cliente inexistente.';
END TRY
BEGIN CATCH
    PRINT CONCAT('OK FK cliente → error ', ERROR_NUMBER());
END CATCH;

-- 2.3 Borrar un cliente con turnos → esperado: error 547 (Restrict).
BEGIN TRY
    DELETE FROM Clientes WHERE Id = @clienteId;
    PRINT 'FALLA: se borró un cliente con turnos.';
END TRY
BEGIN CATCH
    PRINT CONCAT('OK borrado restringido de cliente → error ', ERROR_NUMBER());
END CATCH;

-- 2.4 Borrar un profesional con turnos → esperado: error 547 (Restrict).
BEGIN TRY
    DELETE FROM Profesionales WHERE Id = @profesionalId;
    PRINT 'FALLA: se borró un profesional con turnos.';
END TRY
BEGIN CATCH
    PRINT CONCAT('OK borrado restringido de profesional → error ', ERROR_NUMBER());
END CATCH;

-- 2.5 Fecha y hora guardadas con el formato esperado.
SELECT Id, Fecha, Hora, Estado FROM Turnos WHERE ClienteId = @clienteId;

ROLLBACK TRANSACTION;
PRINT 'Transacción deshecha: la base quedó vacía como antes.';
GO
