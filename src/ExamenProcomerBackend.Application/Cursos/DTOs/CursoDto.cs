namespace ExamenProcomerBackend.Application.Cursos.DTOs;

public sealed record CursoDto(int Id, string Nombre, DateTime FechaInicio, DateTime FechaFin, string Codigo, bool Activo, int IdProfesor, DateTime FechaCreacion);
