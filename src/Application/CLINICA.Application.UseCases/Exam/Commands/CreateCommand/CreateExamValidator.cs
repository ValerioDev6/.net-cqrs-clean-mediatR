using FluentValidation;

namespace CLINICA.Application.UseCases.Exam.Commands.CreateCommand;

public class CreateExamValidator: AbstractValidator<CreateExamCommand>
{
    public  CreateExamValidator()
    {
        RuleFor(x => x.Name)
            .NotNull().WithMessage("El campo nombre no puede ser nulo")
            .NotEmpty().WithMessage("El campo nombre es requerido")
            .MinimumLength(5).WithMessage("El campo nombre debe tener mas de 5 caracteres");
        RuleFor(x => x.AnalysisId)
            .NotNull().WithMessage("El campo nombre no puede ser nulo")
            .NotEmpty().WithMessage("El campo analysis id es requerido");
    }
    
}