namespace ExamenProcomerBackend.Application.Profesores.Commands;

public sealed record ActualizarProfesorCommand(int Id, string Nombre, string Correo, int Edad, decimal Salario);
