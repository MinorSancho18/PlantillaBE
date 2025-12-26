namespace ExamenProcomerBackend.Application.Cursos;

public interface ICursoCommand
{
    Task<Common.OperationResult<int>> CrearAsync(Commands.CrearCursoCommand command, CancellationToken ct);
    Task<Common.OperationResult<bool>> ActualizarAsync(Commands.ActualizarCursoCommand command, CancellationToken ct);
    Task<Common.OperationResult<bool>> EliminarLogicoAsync(Commands.EliminarCursoCommand command, CancellationToken ct);
    Task<Common.OperationResult<bool>> CambiarEstadoAsync(Commands.CambiarEstadoCursoCommand command, CancellationToken ct);
}
