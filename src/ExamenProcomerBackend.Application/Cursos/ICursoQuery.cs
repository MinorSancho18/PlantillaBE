using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Cursos.DTOs;
using ExamenProcomerBackend.Application.Cursos.Queries;

namespace ExamenProcomerBackend.Application.Cursos;

public interface ICursoQuery
{
    Task<OperationResult<CursoDto?>> ObtenerPorIdAsync(ObtenerCursoPorIdQuery query, CancellationToken ct);
    Task<OperationResult<IReadOnlyList<CursoDto>>> ListarAsync(ListarCursosQuery query, CancellationToken ct);
}
