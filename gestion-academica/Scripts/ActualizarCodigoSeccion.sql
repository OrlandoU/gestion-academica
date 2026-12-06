ALTER TABLE dbo.Seccion
ALTER COLUMN CodigoSeccion VARCHAR(10) NULL;
GO

IF EXISTS
(
	SELECT 1
	FROM sys.key_constraints
	WHERE name = 'UQ_Seccion_Asignatura_Periodo_Codigo'
	  AND parent_object_id = OBJECT_ID('dbo.Seccion')
)
BEGIN
	ALTER TABLE dbo.Seccion
	DROP CONSTRAINT UQ_Seccion_Asignatura_Periodo_Codigo;
END;
GO

IF EXISTS
(
	SELECT 1
	FROM sys.indexes
	WHERE name = 'UQ_Seccion_Asignatura_Periodo_Codigo'
	  AND object_id = OBJECT_ID('dbo.Seccion')
)
BEGIN
	DROP INDEX UQ_Seccion_Asignatura_Periodo_Codigo ON dbo.Seccion;
END;
GO

CREATE UNIQUE INDEX UQ_Seccion_Asignatura_Periodo_Codigo
ON dbo.Seccion (IdAsignatura, IdPeriodo, CodigoSeccion)
WHERE CodigoSeccion IS NOT NULL;
GO
