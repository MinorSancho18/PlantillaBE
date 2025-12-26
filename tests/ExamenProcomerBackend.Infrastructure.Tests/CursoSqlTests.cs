using FluentAssertions;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;
using Xunit;

namespace ExamenProcomerBackend.Infrastructure.Tests;

public class CursoSqlTests
{
    [Fact]
    public void SqlConstants_ShouldContainTableAndColumns()
    {
        CursoSql.Insert.Should().NotBeNullOrWhiteSpace();
        CursoSql.Insert.Should().Contain("INSERT INTO dbo.Curso");
        CursoSql.Insert.Should().Contain("Nombre");
        CursoSql.Insert.Should().Contain("FechaInicio");
        CursoSql.Insert.Should().Contain("FechaFin");
        CursoSql.Insert.Should().Contain("Codigo");
        CursoSql.Insert.Should().Contain("IdProfesor");

        CursoSql.Update.Should().NotBeNullOrWhiteSpace();
        CursoSql.Update.Should().Contain("UPDATE dbo.Curso");
        CursoSql.Update.Should().Contain("WHERE Id = @Id");

        CursoSql.SoftDelete.Should().NotBeNullOrWhiteSpace();
        CursoSql.SoftDelete.Should().Contain("UPDATE dbo.Curso");
        CursoSql.SoftDelete.Should().Contain("SET Activo = 0");

        CursoSql.GetById.Should().Contain("SELECT Id, Nombre, FechaInicio, FechaFin, Codigo, Activo, IdProfesor, FechaCreacion");
        CursoSql.GetById.Should().Contain("WHERE Id = @Id");

        CursoSql.ListPaged.Should().Contain("OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY");
        CursoSql.ListPaged.Should().Contain("WHERE (@IdProfesor IS NULL OR IdProfesor = @IdProfesor)");

        CursoSql.CodigoExists.Should().Contain("WHERE Codigo = @Codigo");
    }
}
