using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface ICursoCommandRepository
{
    Task<int> CrearAsync(Curso curso, CancellationToken ct);
    Task<bool> ActualizarAsync(Curso curso, CancellationToken ct);
    Task<bool> EliminarLogicoAsync(int id, CancellationToken ct);
    Task<bool> CambiarEstadoAsync(int id, bool activo, CancellationToken ct);
}
