using FluentValidation;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Profesores.Commands;

namespace ExamenProcomerBackend.Application.Profesores.Validators;

public sealed class ActualizarProfesorCommandValidator : AbstractValidator<ActualizarProfesorCommand>
{
    public ActualizarProfesorCommandValidator(IProfesorQueryRepository profesorQueryRepo)
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id inválido");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Nombre es requerido")
            .MaximumLength(200).WithMessage("Nombre no debe exceder 200 caracteres");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("Correo es requerido")
            .EmailAddress().WithMessage("Correo inválido")
            .MaximumLength(255).WithMessage("Correo no debe exceder 255 caracteres")
            .MustAsync(async (cmd, correo, ct) => !await profesorQueryRepo.EmailExisteAsync(correo, excluirId: cmd.Id, ct))
            .WithMessage("El correo ya existe.");

        RuleFor(x => x.Edad)
            .InclusiveBetween(18, 65).WithMessage("Edad debe estar entre 18 y 65 años");

        RuleFor(x => x.Salario)
            .GreaterThan(0).WithMessage("Salario debe ser mayor a 0")
            .LessThan(10000).WithMessage("Salario debe ser menor a 10000");
    }
}
