namespace ExamenProcomerBackend.Application.Cursos.Commands;

public sealed record ActualizarCursoCommand(int Id, string Nombre, DateTime FechaInicio, DateTime FechaFin, string Codigo, int IdProfesor);
