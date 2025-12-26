using FluentAssertions;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Profesores.Validators;

namespace ExamenProcomerBackend.Application.Tests.Profesores;

public class ActualizarProfesorCommandValidatorTests
{
    [Fact]
    public async Task Debe_fallar_si_id_invalido()
    {
        var repo = new FakeProfesorQueryRepository { EmailExisteAsyncImpl = (c, ex, ct) => Task.FromResult(false) };
        var v = new ActualizarProfesorCommandValidator(repo);

        var cmd = new ActualizarProfesorCommand(0, "Nombre", "a@b.com", 30, 100m);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("Id"));
    }

    [Fact]
    public async Task Debe_fallar_si_correo_duplicado_para_otro_id()
    {
        var repo = new FakeProfesorQueryRepository { EmailExisteAsyncImpl = (c, ex, ct) => Task.FromResult(true) };
        var v = new ActualizarProfesorCommandValidator(repo);

        var cmd = new ActualizarProfesorCommand(5, "Nombre", "dup@ejemplo.com", 30, 100m);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("correo", StringComparison.OrdinalIgnoreCase) || e.ErrorMessage.Contains("Correo"));
    }
}
