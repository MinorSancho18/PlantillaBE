using FluentAssertions;
using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Application.Cursos.Validators;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Tests.Cursos;

public class ActualizarCursoCommandValidatorTests
{
    [Fact]
    public async Task Debe_fallar_si_id_es_cero()
    {
        var cursoRepo = new FakeCursoQueryRepository();
        var profesorRepo = new FakeProfesorQueryRepository();
        var v = new ActualizarCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new ActualizarCursoCommand(0, "Test", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "MA01", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("Id"));
    }

    [Fact]
    public async Task Debe_fallar_si_codigo_ya_existe_en_otro_curso()
    {
        var cursoRepo = new FakeCursoQueryRepository
        {
            ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Curso?>(new Curso { Id = 1, Codigo = "OLD1" }),
            CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(true)
        };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new ActualizarCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new ActualizarCursoCommand(1, "Test", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "NEW1", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("código", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Debe_pasar_si_codigo_es_el_mismo()
    {
        var cursoRepo = new FakeCursoQueryRepository
        {
            ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Curso?>(new Curso { Id = 1, Codigo = "MA01" }),
            CodigoExisteAsyncImpl = (c, ct) => Task.FromResult(false)
        };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new ActualizarCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new ActualizarCursoCommand(1, "Test actualizado", new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), "MA01", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Debe_fallar_si_fecha_fin_menor_que_inicio()
    {
        var cursoRepo = new FakeCursoQueryRepository
        {
            ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Curso?>(new Curso { Id = 1, Codigo = "MA01" })
        };
        var profesorRepo = new FakeProfesorQueryRepository { ObtenerPorIdAsyncImpl = (id, ct) => Task.FromResult<Profesor?>(new Profesor { Id = 1 }) };
        var v = new ActualizarCursoCommandValidator(cursoRepo, profesorRepo);

        var cmd = new ActualizarCursoCommand(1, "Test", new DateTime(2025, 6, 30), new DateTime(2025, 1, 1), "MA01", 1);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("fecha", StringComparison.OrdinalIgnoreCase));
    }
}
