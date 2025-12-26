using FluentAssertions;
using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Profesores.Handlers;

namespace ExamenProcomerBackend.Application.Tests.Profesores;

public class ProfesorCommandHandlerTests
{
    [Fact]
    public async Task Crear_devuelve_id_correcto()
    {
        var repo = new FakeProfesorCommandRepository();
        repo.CrearAsyncImpl = (p, ct) => Task.FromResult(123);

        var validator = new FakeValidator<CrearProfesorCommand>();

        var handler = new ProfesorCommandHandler(repo, validator, new FakeValidator<ActualizarProfesorCommand>());

        var cmd = new CrearProfesorCommand("Ana", "ana@ejemplo.com", 30, 1000m);
        var r = await handler.CrearAsync(cmd, CancellationToken.None);

        r.Should().BeOfType<OperationResult<int>>();
        r.Success.Should().BeTrue();
        r.Data.Should().Be(123);
    }

    [Fact]
    public async Task Actualizar_devuelve_ok_si_repo_devuelve_true()
    {
        var repo = new FakeProfesorCommandRepository();
        repo.ActualizarAsyncImpl = (p, ct) => Task.FromResult(true);

        var handler = new ProfesorCommandHandler(repo, new FakeValidator<CrearProfesorCommand>(), new FakeValidator<ActualizarProfesorCommand>());

        var cmd = new ActualizarProfesorCommand(1, "Ana", "ana@ejemplo.com", 30, 1000m);
        var r = await handler.ActualizarAsync(cmd, CancellationToken.None);

        r.Should().BeOfType<OperationResult>();
        r.Success.Should().BeTrue();
    }
}
