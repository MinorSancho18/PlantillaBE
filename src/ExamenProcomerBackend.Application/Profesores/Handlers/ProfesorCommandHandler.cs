using FluentValidation;
using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Profesores.Handlers;

public class ProfesorCommandHandler : IProfesorCommand
{
    private readonly IProfesorCommandRepository _commandRepo;
    private readonly IValidator<CrearProfesorCommand> _crearValidator;
    private readonly IValidator<ActualizarProfesorCommand> _actualizarValidator;

    public ProfesorCommandHandler(
        IProfesorCommandRepository commandRepo,
        IValidator<CrearProfesorCommand> crearValidator,
        IValidator<ActualizarProfesorCommand> actualizarValidator)
    {
        _commandRepo = commandRepo;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
    }

    public virtual async Task<OperationResult<int>> CrearAsync(CrearProfesorCommand command, CancellationToken ct)
    {
        var vr = await _crearValidator.ValidateAsync(command, ct);
        if (!vr.IsValid) return OperationResult<int>.Fail(string.Join(" | ", vr.Errors.Select(e => e.ErrorMessage)));

        var entity = new Profesor
        {
            Nombre = command.Nombre.Trim(),
            Correo = command.Correo.Trim(),
            Edad = command.Edad,
            Salario = command.Salario,
            FechaCreacion = DateTime.UtcNow
        };

        var id = await _commandRepo.CrearAsync(entity, ct);
        return OperationResult<int>.Ok(id);
    }

    public virtual async Task<OperationResult> ActualizarAsync(ActualizarProfesorCommand command, CancellationToken ct)
    {
        var vr = await _actualizarValidator.ValidateAsync(command, ct);
        if (!vr.IsValid) return OperationResult.Fail(string.Join(" | ", vr.Errors.Select(e => e.ErrorMessage)));

        var entity = new Profesor
        {
            Id = command.Id,
            Nombre = command.Nombre.Trim(),
            Correo = command.Correo.Trim(),
            Edad = command.Edad,
            Salario = command.Salario
        };

        var ok = await _commandRepo.ActualizarAsync(entity, ct);
        return ok ? OperationResult.Ok() : OperationResult.Fail("No se pudo actualizar (profesor no encontrado).");
    }

    public virtual async Task<OperationResult> EliminarLogicoAsync(EliminarProfesorCommand command, CancellationToken ct)
    {
        if (command.Id <= 0) return OperationResult.Fail("Id inválido.");

        var ok = await _commandRepo.EliminarLogicoAsync(command.Id, ct);
        return ok ? OperationResult.Ok() : OperationResult.Fail("No se pudo eliminar (profesor no encontrado).");
    }
}
