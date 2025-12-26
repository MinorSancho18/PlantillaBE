using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class ProfesorCommandRepository : IProfesorCommandRepository
{
    private readonly DapperContext _ctx;

    public ProfesorCommandRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<int> CrearAsync(Profesor profesor, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            commandText: ProfesorSql.Insert,
            parameters: new { profesor.Nombre, Correo = profesor.Correo, profesor.Edad, profesor.Salario, profesor.FechaCreacion },
            cancellationToken: ct));
    }

    public async Task<bool> ActualizarAsync(Profesor profesor, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var rows = await conn.ExecuteAsync(new CommandDefinition(
            commandText: ProfesorSql.Update,
            parameters: new { profesor.Id, profesor.Nombre, Correo = profesor.Correo, profesor.Edad, profesor.Salario },
            cancellationToken: ct));
        return rows > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var rows = await conn.ExecuteAsync(new CommandDefinition(
            commandText: ProfesorSql.SoftDelete,
            parameters: new { Id = id },
            cancellationToken: ct));
        return rows > 0;
    }
}
