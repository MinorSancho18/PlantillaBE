using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class CursoCommandRepository : ICursoCommandRepository
{
    private readonly DapperContext _ctx;

    public CursoCommandRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<int> CrearAsync(Curso curso, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            commandText: CursoSql.Insert,
            parameters: new
            {
                curso.Nombre,
                curso.FechaInicio,
                curso.FechaFin,
                curso.Codigo,
                curso.Activo,
                curso.IdProfesor,
                curso.FechaCreacion
            },
            cancellationToken: ct));
    }

    public async Task<bool> ActualizarAsync(Curso curso, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var rows = await conn.ExecuteAsync(new CommandDefinition(
            commandText: CursoSql.Update,
            parameters: new
            {
                curso.Id,
                curso.Nombre,
                curso.FechaInicio,
                curso.FechaFin,
                curso.Codigo,
                curso.IdProfesor
            },
            cancellationToken: ct));
        return rows > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var rows = await conn.ExecuteAsync(new CommandDefinition(
            commandText: CursoSql.SoftDelete,
            parameters: new { Id = id },
            cancellationToken: ct));
        return rows > 0;
    }

    public async Task<bool> CambiarEstadoAsync(int id, bool activo, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var rows = await conn.ExecuteAsync(new CommandDefinition(
            commandText: CursoSql.CambiarEstado,
            parameters: new { Id = id, Activo = activo },
            cancellationToken: ct));
        return rows > 0;
    }
}
