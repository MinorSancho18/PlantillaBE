using FluentAssertions;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Profesores.Validators;

namespace ExamenProcomerBackend.Application.Tests.Profesores;

public class CrearProfesorCommandValidatorTests
{
    [Fact]
    public async Task Debe_fallar_si_correo_ya_existe()
    {
        var repo = new FakeProfesorQueryRepository { EmailExisteAsyncImpl = (c, ex, ct) => Task.FromResult(true) };
        var v = new CrearProfesorCommandValidator(repo);

        var cmd = new CrearProfesorCommand("Ana", "ana@ejemplo.com", 30, 1000m);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("correo", StringComparison.OrdinalIgnoreCase) || e.ErrorMessage.Contains("Correo"));
    }

    [Fact]
    public async Task Debe_fallar_si_edad_fuera_rango()
    {
        var repo = new FakeProfesorQueryRepository { EmailExisteAsyncImpl = (c, ex, ct) => Task.FromResult(false) };
        var v = new CrearProfesorCommandValidator(repo);

        var cmd = new CrearProfesorCommand("Juan", "juan@ejemplo.com", 17, 1000m);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("Edad"));
    }

    [Fact]
    public async Task Debe_fallar_si_salario_invalido()
    {
        var repo = new FakeProfesorQueryRepository { EmailExisteAsyncImpl = (c, ex, ct) => Task.FromResult(false) };
        var v = new CrearProfesorCommandValidator(repo);

        var cmd = new CrearProfesorCommand("Luis", "luis@ejemplo.com", 30, 0m);
        var r = await v.ValidateAsync(cmd);

        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.ErrorMessage.Contains("Salario"));
    }
}
