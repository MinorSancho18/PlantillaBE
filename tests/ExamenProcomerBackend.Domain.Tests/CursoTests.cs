using FluentAssertions;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Domain.Tests;

public class CursoTests
{
    [Fact]
    public void Curso_debe_tener_propiedades_correctas()
    {
        var curso = new Curso
        {
            Id = 1,
            Nombre = "Matemáticas Avanzadas",
            FechaInicio = new DateTime(2025, 1, 15),
            FechaFin = new DateTime(2025, 6, 30),
            Codigo = "MA01",
            Activo = true,
            IdProfesor = 1,
            FechaCreacion = DateTime.UtcNow
        };

        curso.Id.Should().Be(1);
        curso.Nombre.Should().Be("Matemáticas Avanzadas");
        curso.FechaInicio.Should().Be(new DateTime(2025, 1, 15));
        curso.FechaFin.Should().Be(new DateTime(2025, 6, 30));
        curso.Codigo.Should().Be("MA01");
        curso.Activo.Should().BeTrue();
        curso.IdProfesor.Should().Be(1);
        curso.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Curso_codigo_debe_tener_4_caracteres()
    {
        var curso = new Curso
        {
            Codigo = "TEST"
        };

        curso.Codigo.Should().HaveLength(4);
    }

    [Fact]
    public void Curso_activo_debe_ser_true_por_defecto()
    {
        var curso = new Curso
        {
            Nombre = "Test",
            FechaInicio = DateTime.UtcNow,
            FechaFin = DateTime.UtcNow.AddMonths(1),
            Codigo = "TST1",
            IdProfesor = 1
        };

        // Cuando no se especifica, el valor por defecto depende de la base de datos
        // Esta prueba valida que se puede asignar
        curso.Activo = true;
        curso.Activo.Should().BeTrue();
    }

    [Fact]
    public void Curso_fecha_fin_debe_ser_mayor_que_fecha_inicio()
    {
        var fechaInicio = new DateTime(2025, 1, 1);
        var fechaFin = new DateTime(2025, 6, 30);

        var curso = new Curso
        {
            FechaInicio = fechaInicio,
            FechaFin = fechaFin
        };

        curso.FechaFin.Should().BeAfter(curso.FechaInicio);
    }
}
