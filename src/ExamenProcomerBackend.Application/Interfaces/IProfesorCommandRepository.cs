using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface IProfesorCommandRepository
{
    Task<int> CrearAsync(Profesor profesor, CancellationToken ct);
    Task<bool> ActualizarAsync(Profesor profesor, CancellationToken ct);
    Task<bool> EliminarLogicoAsync(int id, CancellationToken ct);
}
