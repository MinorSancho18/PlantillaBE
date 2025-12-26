using FluentAssertions;
using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Application.Cursos.Handlers;

namespace ExamenProcomerBackend.Application.Tests.Cursos;

public class CursoCommandHandlerTests
{
    [Fact]
    public async Task Crear_devuelve_id_correcto()
    {
        var repo = new FakeCursoCommandRepository();
        repo.CrearAsyncImpl = (c, ct) => Task.FromResult(100);

        var validator = new FakeValidator<CrearCursoCommand>();

        var handler = new CursoCommandHandler(repo, validator, new FakeValidator<ActualizarCursoCommand>(), new FakeValidator<CambiarEstadoCursoCommand>());

        var cmd = new CrearCursoCommand("Programación C#", new DateTime(2025, 2, 1), new DateTime(2025, 7, 15), "PC01", 1);
        var r = await handler.CrearAsync(cmd, CancellationToken.None);

        r.Should().BeOfType<OperationResult<int>>();
        r.Success.Should().BeTrue();
        r.Data.Should().Be(100);
    }

    [Fact]
    public async Task Actualizar_devuelve_ok_si_repo_devuelve_true()
    {
        var repo = new FakeCursoCommandRepository();
        repo.ActualizarAsyncImpl = (c, ct) => Task.FromResult(true);

        var handler = new CursoCommandHandler(repo, new FakeValidator<CrearCursoCommand>(), new FakeValidator<ActualizarCursoCommand>(), new FakeValidator<CambiarEstadoCursoCommand>());

        var cmd = new ActualizarCursoCommand(1, "Programación C#", new DateTime(2025, 2, 1), new DateTime(2025, 7, 15), "PC01", 1);
        var r = await handler.ActualizarAsync(cmd, CancellationToken.None);

        r.Should().BeOfType<OperationResult<bool>>();
        r.Success.Should().BeTrue();
    }

    [Fact]
    public async Task EliminarLogico_devuelve_ok_si_repo_devuelve_true()
    {
        var repo = new FakeCursoCommandRepository();
        repo.EliminarLogicoAsyncImpl = (id, ct) => Task.FromResult(true);

        var handler = new CursoCommandHandler(repo, new FakeValidator<CrearCursoCommand>(), new FakeValidator<ActualizarCursoCommand>(), new FakeValidator<CambiarEstadoCursoCommand>());

        var cmd = new EliminarCursoCommand(1);
        var r = await handler.EliminarLogicoAsync(cmd, CancellationToken.None);

        r.Should().BeOfType<OperationResult<bool>>();
        r.Success.Should().BeTrue();
    }

    [Fact]
    public async Task EliminarLogico_devuelve_error_si_id_invalido()
    {
        var repo = new FakeCursoCommandRepository();
        var handler = new CursoCommandHandler(repo, new FakeValidator<CrearCursoCommand>(), new FakeValidator<ActualizarCursoCommand>(), new FakeValidator<CambiarEstadoCursoCommand>());

        var cmd = new EliminarCursoCommand(0);
        var r = await handler.EliminarLogicoAsync(cmd, CancellationToken.None);

        r.Success.Should().BeFalse();
        r.Error.Should().Contain("Id inválido");
    }
}
