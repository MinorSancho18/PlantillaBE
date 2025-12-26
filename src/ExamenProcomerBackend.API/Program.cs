using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using ExamenProcomerBackend.API.Endpoints;
using ExamenProcomerBackend.Application.Interfaces;
// Removed Usuarios/Proyectos application usings (artifacts deleted)
using ExamenProcomerBackend.Application.Profesores.Handlers;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Profesores.Validators;
using ExamenProcomerBackend.Application.Cursos.Handlers;
using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Application.Cursos.Validators;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ✅ Minimal API (NO Controllers)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = builder.Configuration["Swagger:Title"] ?? "ExamenProcomerBackend API", Version = "v1" });
});

var cs = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");

// Infrastructure
builder.Services.AddSingleton(new DapperContext(cs));
builder.Services.AddScoped<IProfesorCommandRepository, ProfesorCommandRepository>();
builder.Services.AddScoped<IProfesorQueryRepository, ProfesorQueryRepository>();
builder.Services.AddScoped<ICursoCommandRepository, CursoCommandRepository>();
builder.Services.AddScoped<ICursoQueryRepository, CursoQueryRepository>();

// Validators
builder.Services.AddScoped<IValidator<CrearProfesorCommand>, CrearProfesorCommandValidator>();
builder.Services.AddScoped<IValidator<ActualizarProfesorCommand>, ActualizarProfesorCommandValidator>();
builder.Services.AddScoped<IValidator<CrearCursoCommand>, CrearCursoCommandValidator>();
builder.Services.AddScoped<IValidator<ActualizarCursoCommand>, ActualizarCursoCommandValidator>();
builder.Services.AddScoped<IValidator<CambiarEstadoCursoCommand>, CambiarEstadoCursoCommandValidator>();

// Handlers (concretos)
builder.Services.AddScoped<ProfesorCommandHandler>();
builder.Services.AddScoped<ProfesorQueryHandler>();
builder.Services.AddScoped<CursoCommandHandler>();
builder.Services.AddScoped<CursoQueryHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new { status = "ok", solution = "ExamenProcomerBackend", utc = DateTime.UtcNow }));

app.MapProfesoresEndpoints();
app.MapCursosEndpoints();

app.Run();

public partial class Program { }
