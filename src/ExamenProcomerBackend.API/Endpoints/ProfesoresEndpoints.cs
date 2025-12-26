using FluentValidation;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Profesores.Handlers;
using ExamenProcomerBackend.Application.Profesores.Queries;

namespace ExamenProcomerBackend.API.Endpoints;

public static class ProfesoresEndpoints
{
    public static RouteGroupBuilder MapProfesoresEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profesores").WithTags("Profesores");

        group.MapPost("/", async (CrearProfesorCommand cmd, IValidator<CrearProfesorCommand> validator, ProfesorCommandHandler handler, CancellationToken ct) =>
        {
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.BadRequest(new { errors = vr.Errors.Select(e => e.ErrorMessage) });

            var r = await handler.CrearAsync(cmd, ct);
            return r.Success
                ? Results.Created($"/api/profesores/{r.Data}", new { id = r.Data })
                : Results.BadRequest(new { error = r.Error });
        });

        group.MapPut("/{id:int}", async (int id, ActualizarProfesorCommand body, IValidator<ActualizarProfesorCommand> validator, ProfesorCommandHandler handler, CancellationToken ct) =>
        {
            var cmd = body with { Id = id };
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.BadRequest(new { errors = vr.Errors.Select(e => e.ErrorMessage) });

            var r = await handler.ActualizarAsync(cmd, ct);
            return r.Success ? Results.Ok() : Results.BadRequest(new { error = r.Error });
        });

        group.MapDelete("/{id:int}", async (int id, ProfesorCommandHandler handler, CancellationToken ct) =>
        {
            var r = await handler.EliminarLogicoAsync(new EliminarProfesorCommand(id), ct);
            return r.Success ? Results.Ok() : Results.NotFound(new { error = r.Error });
        });

        group.MapGet("/{id:int}", async (int id, ProfesorQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ObtenerPorIdAsync(new ObtenerProfesorPorIdQuery(id), ct);
            return r.Success ? Results.Ok(r.Data) : Results.NotFound(new { error = r.Error });
        });

        group.MapGet("/", async (int page, int pageSize, ProfesorQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ListarAsync(new ListarProfesoresQuery(page, pageSize), ct);
            return r.Success ? Results.Ok(r.Data) : Results.BadRequest(new { error = r.Error });
        });

        return group;
    }
}
