using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Common;

namespace ExamenProcomerBackend.Application.Profesores;

public interface IProfesorCommand
{
    Task<OperationResult<int>> CrearAsync(CrearProfesorCommand command, CancellationToken ct);
    Task<OperationResult> ActualizarAsync(ActualizarProfesorCommand command, CancellationToken ct);
    Task<OperationResult> EliminarLogicoAsync(EliminarProfesorCommand command, CancellationToken ct);
}
