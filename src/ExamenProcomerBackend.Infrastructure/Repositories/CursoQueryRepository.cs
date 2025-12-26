using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class CursoQueryRepository : ICursoQueryRepository
{
    private readonly DapperContext _ctx;

    public CursoQueryRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<Curso?> ObtenerPorIdAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Curso>(new CommandDefinition(
            commandText: CursoSql.GetById,
            parameters: new { Id = id },
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Curso>> ListarAsync(int? idProfesor, int page, int pageSize, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var offset = (page - 1) * pageSize;

        var result = await conn.QueryAsync<Curso>(new CommandDefinition(
            commandText: CursoSql.ListPaged,
            parameters: new { IdProfesor = idProfesor, Offset = offset, PageSize = pageSize },
            cancellationToken: ct));

        return result.ToList();
    }

    public async Task<bool> CodigoExisteAsync(string codigo, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var exists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            commandText: CursoSql.CodigoExists,
            parameters: new { Codigo = codigo },
            cancellationToken: ct));

        return exists == 1;
    }
}
