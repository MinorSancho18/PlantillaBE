using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Profesores.DTOs;
using ExamenProcomerBackend.Application.Profesores.Queries;

namespace ExamenProcomerBackend.Application.Profesores;

public interface IProfesorQuery
{
    Task<OperationResult<ProfesorDto>> ObtenerPorIdAsync(ObtenerProfesorPorIdQuery query, CancellationToken ct);
    Task<OperationResult<IReadOnlyList<ProfesorDto>>> ListarAsync(ListarProfesoresQuery query, CancellationToken ct);
}
