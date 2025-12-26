using FluentValidation;
using ExamenProcomerBackend.Application.Cursos.Commands;

namespace ExamenProcomerBackend.Application.Cursos.Validators;

public class CambiarEstadoCursoCommandValidator : AbstractValidator<CambiarEstadoCursoCommand>
{
    public CambiarEstadoCursoCommandValidator()
    {
        RuleFor(c => c.Id)
            .GreaterThan(0).WithMessage("Id debe ser mayor a 0.");
    }
}
