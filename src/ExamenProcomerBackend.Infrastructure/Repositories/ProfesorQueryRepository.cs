using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class ProfesorQueryRepository : IProfesorQueryRepository
{
    private readonly DapperContext _ctx;

    public ProfesorQueryRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Profesor>(new CommandDefinition(
            commandText: ProfesorSql.GetById,
            parameters: new { Id = id },
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Profesor>> ListarAsync(int page, int pageSize, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var offset = (page - 1) * pageSize;

        var result = await conn.QueryAsync<Profesor>(new CommandDefinition(
            commandText: ProfesorSql.ListPaged,
            parameters: new { Offset = offset, PageSize = pageSize },
            cancellationToken: ct));

        return result.ToList();
    }

    public async Task<bool> EmailExisteAsync(string correo, int? excluirId, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var exists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            commandText: ProfesorSql.EmailExists,
            parameters: new { Correo = correo, ExcluirId = excluirId },
            cancellationToken: ct));

        return exists == 1;
    }
}
