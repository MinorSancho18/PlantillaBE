namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Profesor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int Edad { get; set; }
    public decimal Salario { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
