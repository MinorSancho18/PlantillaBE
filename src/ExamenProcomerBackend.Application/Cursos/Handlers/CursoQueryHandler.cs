using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Cursos.DTOs;
using ExamenProcomerBackend.Application.Cursos.Queries;

namespace ExamenProcomerBackend.Application.Cursos.Handlers;

public class CursoQueryHandler : ICursoQuery
{
    private readonly ICursoQueryRepository _queryRepo;

    public CursoQueryHandler(ICursoQueryRepository queryRepo) => _queryRepo = queryRepo;

    public virtual async Task<OperationResult<CursoDto?>> ObtenerPorIdAsync(ObtenerCursoPorIdQuery query, CancellationToken ct)
    {
        if (query.Id <= 0) return OperationResult<CursoDto?>.Fail("Id inválido.");

        var c = await _queryRepo.ObtenerPorIdAsync(query.Id, ct);
        if (c is null) return OperationResult<CursoDto?>.Fail("No encontrado.");

        return OperationResult<CursoDto?>.Ok(new CursoDto(c.Id, c.Nombre, c.FechaInicio, c.FechaFin, c.Codigo, c.Activo, c.IdProfesor, c.FechaCreacion));
    }

    public virtual async Task<OperationResult<IReadOnlyList<CursoDto>>> ListarAsync(ListarCursosQuery query, CancellationToken ct)
    {
        var page = query.Page <= 0 ? 1 : query.Page;
        var size = query.PageSize is <= 0 or > 100 ? 10 : query.PageSize;

        var list = await _queryRepo.ListarAsync(query.IdProfesor, page, size, ct);
        var dto = list.Select(c => new CursoDto(c.Id, c.Nombre, c.FechaInicio, c.FechaFin, c.Codigo, c.Activo, c.IdProfesor, c.FechaCreacion)).ToList();
        return OperationResult<IReadOnlyList<CursoDto>>.Ok(dto);
    }
}
