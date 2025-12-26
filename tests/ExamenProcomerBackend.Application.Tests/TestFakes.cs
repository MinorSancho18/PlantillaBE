using FluentValidation;
using FluentValidation.Results;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using System.Threading;

namespace ExamenProcomerBackend.Application.Tests;

public class FakeValidator<T> : AbstractValidator<T>
{
    private readonly ValidationResult _result;
    public FakeValidator() => _result = new ValidationResult();
    public FakeValidator(ValidationResult result) => _result = result;
    public override ValidationResult Validate(ValidationContext<T> context) => _result;
    public override Task<ValidationResult> ValidateAsync(ValidationContext<T> context, CancellationToken cancellation = default) => Task.FromResult(_result);
}

// Usuario/Proyecto fakes removed (artifacts deleted)

public class FakeProfesorCommandRepository : ExamenProcomerBackend.Application.Interfaces.IProfesorCommandRepository
{
    public Func<ExamenProcomerBackend.Domain.Entities.Profesor, CancellationToken, Task<int>>? CrearAsyncImpl { get; set; }
    public Func<ExamenProcomerBackend.Domain.Entities.Profesor, CancellationToken, Task<bool>>? ActualizarAsyncImpl { get; set; }
    public Func<int, CancellationToken, Task<bool>>? EliminarLogicoAsyncImpl { get; set; }

    public Task<int> CrearAsync(ExamenProcomerBackend.Domain.Entities.Profesor profesor, CancellationToken ct) => CrearAsyncImpl?.Invoke(profesor, ct) ?? Task.FromResult(0);
    public Task<bool> ActualizarAsync(ExamenProcomerBackend.Domain.Entities.Profesor profesor, CancellationToken ct) => ActualizarAsyncImpl?.Invoke(profesor, ct) ?? Task.FromResult(false);
    public Task<bool> EliminarLogicoAsync(int id, CancellationToken ct) => EliminarLogicoAsyncImpl?.Invoke(id, ct) ?? Task.FromResult(false);
}

public class FakeProfesorQueryRepository : ExamenProcomerBackend.Application.Interfaces.IProfesorQueryRepository
{
    public Func<int, CancellationToken, Task<ExamenProcomerBackend.Domain.Entities.Profesor?>>? ObtenerPorIdAsyncImpl { get; set; }
    public Func<int, int, CancellationToken, Task<IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Profesor>>>? ListarAsyncImpl { get; set; }
    public Func<string, int?, CancellationToken, Task<bool>>? EmailExisteAsyncImpl { get; set; }

    public Task<ExamenProcomerBackend.Domain.Entities.Profesor?> ObtenerPorIdAsync(int id, CancellationToken ct) => ObtenerPorIdAsyncImpl?.Invoke(id, ct) ?? Task.FromResult<ExamenProcomerBackend.Domain.Entities.Profesor?>(null);
    public Task<IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Profesor>> ListarAsync(int page, int pageSize, CancellationToken ct) => ListarAsyncImpl?.Invoke(page, pageSize, ct) ?? Task.FromResult((IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Profesor>)Array.Empty<ExamenProcomerBackend.Domain.Entities.Profesor>());
    public Task<bool> EmailExisteAsync(string correo, int? excluirId, CancellationToken ct) => EmailExisteAsyncImpl?.Invoke(correo, excluirId, ct) ?? Task.FromResult(false);
}

public class FakeCursoCommandRepository : ExamenProcomerBackend.Application.Interfaces.ICursoCommandRepository
{
    public Func<ExamenProcomerBackend.Domain.Entities.Curso, CancellationToken, Task<int>>? CrearAsyncImpl { get; set; }
    public Func<ExamenProcomerBackend.Domain.Entities.Curso, CancellationToken, Task<bool>>? ActualizarAsyncImpl { get; set; }
    public Func<int, CancellationToken, Task<bool>>? EliminarLogicoAsyncImpl { get; set; }
    public Func<int, bool, CancellationToken, Task<bool>>? CambiarEstadoAsyncImpl { get; set; }

    public Task<int> CrearAsync(ExamenProcomerBackend.Domain.Entities.Curso curso, CancellationToken ct) => CrearAsyncImpl?.Invoke(curso, ct) ?? Task.FromResult(0);
    public Task<bool> ActualizarAsync(ExamenProcomerBackend.Domain.Entities.Curso curso, CancellationToken ct) => ActualizarAsyncImpl?.Invoke(curso, ct) ?? Task.FromResult(false);
    public Task<bool> EliminarLogicoAsync(int id, CancellationToken ct) => EliminarLogicoAsyncImpl?.Invoke(id, ct) ?? Task.FromResult(false);
    public Task<bool> CambiarEstadoAsync(int id, bool activo, CancellationToken ct) => CambiarEstadoAsyncImpl?.Invoke(id, activo, ct) ?? Task.FromResult(false);
}

public class FakeCursoQueryRepository : ExamenProcomerBackend.Application.Interfaces.ICursoQueryRepository
{
    public Func<int, CancellationToken, Task<ExamenProcomerBackend.Domain.Entities.Curso?>>? ObtenerPorIdAsyncImpl { get; set; }
    public Func<int?, int, int, CancellationToken, Task<IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Curso>>>? ListarAsyncImpl { get; set; }
    public Func<string, CancellationToken, Task<bool>>? CodigoExisteAsyncImpl { get; set; }

    public Task<ExamenProcomerBackend.Domain.Entities.Curso?> ObtenerPorIdAsync(int id, CancellationToken ct) => ObtenerPorIdAsyncImpl?.Invoke(id, ct) ?? Task.FromResult<ExamenProcomerBackend.Domain.Entities.Curso?>(null);
    public Task<IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Curso>> ListarAsync(int? idProfesor, int page, int pageSize, CancellationToken ct) => ListarAsyncImpl?.Invoke(idProfesor, page, pageSize, ct) ?? Task.FromResult((IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Curso>)Array.Empty<ExamenProcomerBackend.Domain.Entities.Curso>());
    public Task<bool> CodigoExisteAsync(string codigo, CancellationToken ct) => CodigoExisteAsyncImpl?.Invoke(codigo, ct) ?? Task.FromResult(false);
}
