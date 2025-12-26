using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Application.Cursos.Handlers;
using ExamenProcomerBackend.Application.Cursos.Queries;

namespace ExamenProcomerBackend.API.Endpoints;

public static class CursosEndpoints
{
    public static RouteGroupBuilder MapCursosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cursos").WithTags("Cursos");

        group.MapPost("/", async (CrearCursoCommand cmd, CursoCommandHandler handler, CancellationToken ct) =>
        {
            var r = await handler.CrearAsync(cmd, ct);
            return r.Success
                ? Results.Created($"/api/cursos/{r.Data}", new { id = r.Data })
                : Results.BadRequest(new { error = r.Error });
        });

        group.MapPut("/{id:int}", async (int id, ActualizarCursoCommand body, CursoCommandHandler handler, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await handler.ActualizarAsync(cmd, ct);
            return r.Success ? Results.Ok() : Results.BadRequest(new { error = r.Error });
        });

        group.MapDelete("/{id:int}", async (int id, CursoCommandHandler handler, CancellationToken ct) =>
        {
            var r = await handler.EliminarLogicoAsync(new EliminarCursoCommand(id), ct);
            return r.Success ? Results.Ok() : Results.NotFound(new { error = r.Error });
        });

        group.MapGet("/{id:int}", async (int id, CursoQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ObtenerPorIdAsync(new ObtenerCursoPorIdQuery(id), ct);
            return r.Success ? Results.Ok(r.Data) : Results.NotFound(new { error = r.Error });
        });

        group.MapGet("/", async (int? idProfesor, int page, int pageSize, CursoQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ListarAsync(new ListarCursosQuery(idProfesor, page, pageSize), ct);
            return r.Success ? Results.Ok(r.Data) : Results.BadRequest(new { error = r.Error });
        });

        group.MapPatch("/{id:int}/estado", async (int id, CambiarEstadoCursoCommand body, CursoCommandHandler handler, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var r = await handler.CambiarEstadoAsync(cmd, ct);
            return r.Success ? Results.Ok() : Results.BadRequest(new { error = r.Error });
        });

        return group;
    }
}
