namespace ExamenProcomerBackend.Application.Profesores.DTOs;

public sealed record ProfesorDto(int Id, string Nombre, string Correo, int Edad, decimal Salario, DateTime FechaCreacion);
