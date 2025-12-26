namespace ExamenProcomerBackend.Application.Cursos.Commands;

public sealed record CrearCursoCommand(string Nombre, DateTime FechaInicio, DateTime FechaFin, string Codigo, int IdProfesor);
