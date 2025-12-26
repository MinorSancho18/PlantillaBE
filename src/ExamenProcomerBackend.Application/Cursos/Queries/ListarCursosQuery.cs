namespace ExamenProcomerBackend.Application.Cursos.Queries;

public sealed record ListarCursosQuery(int? IdProfesor = null, int Page = 1, int PageSize = 10);
