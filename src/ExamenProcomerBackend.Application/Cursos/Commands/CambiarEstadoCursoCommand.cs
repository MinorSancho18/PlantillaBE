namespace ExamenProcomerBackend.Application.Cursos.Commands;

public sealed record CambiarEstadoCursoCommand(int Id, bool Activo);
