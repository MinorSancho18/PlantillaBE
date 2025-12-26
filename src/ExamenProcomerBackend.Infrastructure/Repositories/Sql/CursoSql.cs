namespace ExamenProcomerBackend.Infrastructure.Repositories.Sql;

public static class CursoSql
{
    public const string Insert = @"
INSERT INTO dbo.Curso (Nombre, FechaInicio, FechaFin, Codigo, Activo, IdProfesor, FechaCreacion)
VALUES (@Nombre, @FechaInicio, @FechaFin, @Codigo, @Activo, @IdProfesor, @FechaCreacion);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

    public const string Update = @"
UPDATE dbo.Curso
SET Nombre = @Nombre,
    FechaInicio = @FechaInicio,
    FechaFin = @FechaFin,
    Codigo = @Codigo,
    IdProfesor = @IdProfesor
WHERE Id = @Id;";

    public const string SoftDelete = @"
UPDATE dbo.Curso
SET Activo = 0
WHERE Id = @Id;";

    public const string GetById = @"
SELECT Id, Nombre, FechaInicio, FechaFin, Codigo, Activo, IdProfesor, FechaCreacion
FROM dbo.Curso
WHERE Id = @Id;";

    public const string ListPaged = @"
SELECT Id, Nombre, FechaInicio, FechaFin, Codigo, Activo, IdProfesor, FechaCreacion
FROM dbo.Curso
WHERE (@IdProfesor IS NULL OR IdProfesor = @IdProfesor)
ORDER BY Id
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

    public const string CodigoExists = @"
SELECT CASE WHEN EXISTS(
    SELECT 1 FROM dbo.Curso
    WHERE Codigo = @Codigo
) THEN 1 ELSE 0 END;";

    public const string CambiarEstado = @"
UPDATE dbo.Curso
SET Activo = @Activo
WHERE Id = @Id;";
}
