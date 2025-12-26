namespace ExamenProcomerBackend.Infrastructure.Repositories.Sql;

public static class ProfesorSql
{
    public const string Insert = @"
INSERT INTO dbo.Profesor (Nombre, Correo, Edad, Salario, FechaCreacion)
VALUES (@Nombre, @Correo, @Edad, @Salario, @FechaCreacion);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

    public const string Update = @"
UPDATE dbo.Profesor
SET Nombre = @Nombre,
    Correo = @Correo,
    Edad = @Edad,
    Salario = @Salario
WHERE Id = @Id;";

    public const string SoftDelete = @"
        DELETE dbo.Profesor
        WHERE Id = @Id;";

    public const string GetById = @"
SELECT Id, Nombre, Correo, Edad, Salario, FechaCreacion
FROM dbo.Profesor
WHERE Id = @Id;";

    public const string ListPaged = @"
SELECT Id, Nombre, Correo, Edad, Salario, FechaCreacion
FROM dbo.Profesor
ORDER BY Id
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

    public const string EmailExists = @"
SELECT CASE WHEN EXISTS(
    SELECT 1 FROM dbo.Profesor
    WHERE Correo = @Correo AND (@ExcluirId IS NULL OR Id <> @ExcluirId)
) THEN 1 ELSE 0 END;";
}
