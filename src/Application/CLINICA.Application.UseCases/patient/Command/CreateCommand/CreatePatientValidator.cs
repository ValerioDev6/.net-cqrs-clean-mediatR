using FluentValidation;

namespace CLINICA.Application.UseCases.patient.Command.CreateCommand;

public class CreatePatientValidator : AbstractValidator<CreatePatientCommand>
{
    public CreatePatientValidator()
    {
        RuleFor(x => x.Names)
            .NotNull().WithMessage("El campo nombre no puede ser nulo")
            .NotEmpty().WithMessage("El campo nombre es requerido")
            .MinimumLength(5).WithMessage("El campo nombre debe tener mas de 5 caracteres");
        RuleFor(x => x.LastName)
            .NotNull().WithMessage("El campo lastName no puede ser nulo")
            .NotEmpty().WithMessage("El campo lastName es requerido");
        RuleFor(x => x.MotherMaidenName)
            .NotNull().WithMessage("El campo motherMaidenName no puede ser nulo")
            .NotEmpty().WithMessage("El campo motherMaidenName es requerido");
        RuleFor(x => x.Phone)
            .NotNull().WithMessage("El campo telefono no puede ser nulo")
            .NotEmpty().WithMessage("El campo telefono es requerido");
        RuleFor(x => x.DocumentNumber)
            .NotNull().WithMessage("El campo document no puede ser nulo")
            .NotEmpty().WithMessage("El campo document es requerido");
        RuleFor(x => x.DocumentTypeId)
            .NotNull().WithMessage("El campo tipo de documento  no puede ser nulo")
            .NotEmpty().WithMessage("El campo tipo de documento es requerido");
        RuleFor(x => x.TypeAgeId)
            .NotNull().WithMessage("El campo tipo de edad no puede ser nulo")
            .NotEmpty().WithMessage("El campo tipo de edad es requerido");
        RuleFor(x => x.Age)
            .NotNull().WithMessage("El campo edad no puede ser nulo")
            .NotEmpty().WithMessage("El campo edad es requerido");
        RuleFor(x => x.GenderId)
            .NotNull().WithMessage("El campo gender no puede ser nulo")
            .NotEmpty().WithMessage("El campo gender id es requerido");
    }
}