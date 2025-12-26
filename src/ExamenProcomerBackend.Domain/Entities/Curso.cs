namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Curso
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public int IdProfesor { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
