using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface ICursoQueryRepository
{
    Task<Curso?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Curso>> ListarAsync(int? idProfesor, int page, int pageSize, CancellationToken ct);
    Task<bool> CodigoExisteAsync(string codigo, CancellationToken ct);
}
