using FluentAssertions;
using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Application.Cursos.Validators;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Tests.Cursos;

public class CrearCursoCommandValidatorTests
{
    [Fact]
    public async Task Debe_fallar_si_codigo_ya_existe()
    {
        var cursoRepo = new FakeCursoQueryRepository { CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(true) };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new CrearCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new CrearCursoCommand("Test", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "MA01", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("código", StringComparison.OrdinalIgnoreCase) && e.ErrorMessage.Contains("existe"));
    }

    [Fact]
    public async Task Debe_fallar_si_codigo_no_tiene_4_caracteres()
    {
        var cursoRepo = new FakeCursoQueryRepository { CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(false) };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new CrearCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new CrearCursoCommand("Test", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "MA", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("4 caracteres"));
    }

    [Fact]
    public async Task Debe_fallar_si_fecha_fin_menor_que_fecha_inicio()
    {
        var cursoRepo = new FakeCursoQueryRepository { CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(false) };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new CrearCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new CrearCursoCommand("Test", new DateTime(2025, 6, 30), new DateTime(2025, 1, 1), "MA01", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("fecha", StringComparison.OrdinalIgnoreCase) && e.ErrorMessage.Contains("mayor"));
    }

    [Fact]
    public async Task Debe_fallar_si_profesor_no_existe()
    {
        var cursoRepo = new FakeCursoQueryRepository { CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(false) };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(null) };
        var v = new CrearCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new CrearCursoCommand("Test", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "MA01", 999);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("profesor", StringComparison.OrdinalIgnoreCase) && e.ErrorMessage.Contains("no existe"));
    }

    [Fact]
    public async Task Debe_pasar_si_datos_validos()
    {
        var cursoRepo = new FakeCursoQueryRepository { CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(false) };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new CrearCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new CrearCursoCommand("Programación C#", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "PC01", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeTrue();
    }
}
