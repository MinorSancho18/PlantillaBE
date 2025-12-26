using FluentValidation;
using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Cursos.Handlers;

public class CursoCommandHandler : ICursoCommand
{
    private readonly ICursoCommandRepository _commandRepo;
    private readonly IValidator<CrearCursoCommand> _crearValidator;
    private readonly IValidator<ActualizarCursoCommand> _actualizarValidator;
    private readonly IValidator<CambiarEstadoCursoCommand> _cambiarEstadoValidator;

    public CursoCommandHandler(
        ICursoCommandRepository commandRepo,
        IValidator<CrearCursoCommand> crearValidator,
        IValidator<ActualizarCursoCommand> actualizarValidator,
        IValidator<CambiarEstadoCursoCommand> cambiarEstadoValidator)
    {
        _commandRepo = commandRepo;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
        _cambiarEstadoValidator = cambiarEstadoValidator;
    }

    public virtual async Task<OperationResult<int>> CrearAsync(CrearCursoCommand command, CancellationToken ct)
    {
        var vr = await _crearValidator.ValidateAsync(command, ct);
        if (!vr.IsValid) return OperationResult<int>.Fail(string.Join(" | ", vr.Errors.Select(e => e.ErrorMessage)));

        var entity = new Curso
        {
            Nombre = command.Nombre.Trim(),
            FechaInicio = command.FechaInicio,
            FechaFin = command.FechaFin,
            Codigo = command.Codigo.Trim().ToUpperInvariant(),
            Activo = true,
            IdProfesor = command.IdProfesor,
            FechaCreacion = DateTime.UtcNow
        };

        var id = await _commandRepo.CrearAsync(entity, ct);
        return OperationResult<int>.Ok(id);
    }

    public virtual async Task<OperationResult<bool>> ActualizarAsync(ActualizarCursoCommand command, CancellationToken ct)
    {
        var vr = await _actualizarValidator.ValidateAsync(command, ct);
        if (!vr.IsValid) return OperationResult<bool>.Fail(string.Join(" | ", vr.Errors.Select(e => e.ErrorMessage)));

        var entity = new Curso
        {
            Id = command.Id,
            Nombre = command.Nombre.Trim(),
            FechaInicio = command.FechaInicio,
            FechaFin = command.FechaFin,
            Codigo = command.Codigo.Trim().ToUpperInvariant(),
            IdProfesor = command.IdProfesor
        };

        var ok = await _commandRepo.ActualizarAsync(entity, ct);
        return ok ? OperationResult<bool>.Ok(true) : OperationResult<bool>.Fail("No se pudo actualizar (curso no encontrado).");
    }

    public virtual async Task<OperationResult<bool>> EliminarLogicoAsync(EliminarCursoCommand command, CancellationToken ct)
    {
        if (command.Id <= 0) return OperationResult<bool>.Fail("Id inválido.");

        var ok = await _commandRepo.EliminarLogicoAsync(command.Id, ct);
        return ok ? OperationResult<bool>.Ok(true) : OperationResult<bool>.Fail("No se pudo eliminar (curso no encontrado).");
    }

    public virtual async Task<OperationResult<bool>> CambiarEstadoAsync(CambiarEstadoCursoCommand command, CancellationToken ct)
    {
        var vr = await _cambiarEstadoValidator.ValidateAsync(command, ct);
        if (!vr.IsValid) return OperationResult<bool>.Fail(string.Join(" | ", vr.Errors.Select(e => e.ErrorMessage)));

        var ok = await _commandRepo.CambiarEstadoAsync(command.Id, command.Activo, ct);
        return ok ? OperationResult<bool>.Ok(true) : OperationResult<bool>.Fail("No se pudo cambiar el estado (curso no encontrado).");
    }
}
