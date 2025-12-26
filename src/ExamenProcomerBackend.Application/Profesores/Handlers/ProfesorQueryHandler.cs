using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Profesores.DTOs;
using ExamenProcomerBackend.Application.Profesores.Queries;

namespace ExamenProcomerBackend.Application.Profesores.Handlers;

public class ProfesorQueryHandler : IProfesorQuery
{
    private readonly IProfesorQueryRepository _queryRepo;

    public ProfesorQueryHandler(IProfesorQueryRepository queryRepo) => _queryRepo = queryRepo;

    public virtual async Task<OperationResult<ProfesorDto>> ObtenerPorIdAsync(ObtenerProfesorPorIdQuery query, CancellationToken ct)
    {
        if (query.Id <= 0) return OperationResult<ProfesorDto>.Fail("Id inválido.");

        var p = await _queryRepo.ObtenerPorIdAsync(query.Id, ct);
        if (p is null) return OperationResult<ProfesorDto>.Fail("No encontrado.");

        return OperationResult<ProfesorDto>.Ok(new ProfesorDto(p.Id, p.Nombre, p.Correo, p.Edad, p.Salario, p.FechaCreacion));
    }

    public virtual async Task<OperationResult<IReadOnlyList<ProfesorDto>>> ListarAsync(ListarProfesoresQuery query, CancellationToken ct)
    {
        var page = query.Page <= 0 ? 1 : query.Page;
        var size = query.PageSize is <= 0 or > 100 ? 10 : query.PageSize;

        var list = await _queryRepo.ListarAsync(page, size, ct);
        var dto = list.Select(p => new ProfesorDto(p.Id, p.Nombre, p.Correo, p.Edad, p.Salario, p.FechaCreacion)).ToList();
        return OperationResult<IReadOnlyList<ProfesorDto>>.Ok(dto);
    }
}
