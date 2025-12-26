using FluentValidation;
using ExamenProcomerBackend.Application.Cursos.Commands;
using ExamenProcomerBackend.Application.Interfaces;

namespace ExamenProcomerBackend.Application.Cursos.Validators;

public class CrearCursoCommandValidator : AbstractValidator<CrearCursoCommand>
{
    private readonly ICursoQueryRepository _queryRepo;
    private readonly IProfesorQueryRepository _profesorQueryRepo;

    public CrearCursoCommandValidator(ICursoQueryRepository queryRepo, IProfesorQueryRepository profesorQueryRepo)
    {
        _queryRepo = queryRepo;
        _profesorQueryRepo = profesorQueryRepo;

        RuleFor(c => c.Nombre)
            .NotEmpty().WithMessage("Nombre es requerido.")
            .MaximumLength(200).WithMessage("Nombre debe tener máximo 200 caracteres.");

        RuleFor(c => c.Codigo)
            .NotEmpty().WithMessage("Código es requerido.")
            .Length(4).WithMessage("Código debe tener exactamente 4 caracteres.")
            .MustAsync(async (codigo, ct) => !await _queryRepo.CodigoExisteAsync(codigo, ct))
            .WithMessage("El código ya existe.");

        RuleFor(c => c.FechaInicio)
            .NotEmpty().WithMessage("Fecha de inicio es requerida.")
            .GreaterThan(DateTime.MinValue).WithMessage("Fecha de inicio debe ser una fecha válida.");

        RuleFor(c => c.FechaFin)
            .NotEmpty().WithMessage("Fecha de fin es requerida.")
            .GreaterThan(DateTime.MinValue).WithMessage("Fecha de fin debe ser una fecha válida.")
            .GreaterThan(c => c.FechaInicio).WithMessage("Fecha de fin debe ser mayor a la fecha de inicio.");

        RuleFor(c => c.IdProfesor)
            .GreaterThan(0).WithMessage("IdProfesor debe ser mayor a 0.")
            .MustAsync(async (id, ct) => await _profesorQueryRepo.ObtenerPorIdAsync(id, ct) is not null)
            .WithMessage("El profesor especificado no existe.");
    }
}
