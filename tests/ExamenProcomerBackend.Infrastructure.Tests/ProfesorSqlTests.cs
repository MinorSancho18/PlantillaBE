using FluentAssertions;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;
using Xunit;

namespace ExamenProcomerBackend.Infrastructure.Tests
{
    public class ProfesorSqlTests
    {
        [Fact]
        public void SqlConstants_ShouldContainTableAndColumns()
        {
            ProfesorSql.Insert.Should().NotBeNullOrWhiteSpace();
            ProfesorSql.Insert.Should().Contain("INSERT INTO dbo.Profesor");
            ProfesorSql.Insert.Should().Contain("Nombre");

            ProfesorSql.Update.Should().NotBeNullOrWhiteSpace();
            ProfesorSql.Update.Should().Contain("UPDATE dbo.Profesor");
            ProfesorSql.Update.Should().Contain("WHERE Id = @Id");

            ProfesorSql.GetById.Should().Contain("SELECT Id, Nombre, Correo, Edad, Salario, FechaCreacion");
            ProfesorSql.ListPaged.Should().Contain("OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY");
            ProfesorSql.EmailExists.Should().Contain("WHERE Correo = @Correo");
        }
    }
}
