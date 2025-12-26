namespace ExamenProcomerBackend.Application.Profesores.Commands;

public sealed record CrearProfesorCommand(string Nombre, string Correo, int Edad, decimal Salario);
