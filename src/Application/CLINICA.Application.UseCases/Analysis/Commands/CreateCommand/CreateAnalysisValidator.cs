using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace CLINICA.Application.UseCases.Analysis.Commands.CreateCommand
{
    public class CreateAnalysisValidator : AbstractValidator<CreateAnalysisCommand>
    {
        public CreateAnalysisValidator()
        {
            RuleFor(x => x.Name)
              .NotNull().WithMessage("El campo nombre no puede ser nulo")
              .NotEmpty().WithMessage("El campo nombre es requerido")
              .MinimumLength(5).WithMessage("El campo nombre debe tener mas de 5 caracteres");
        }
    }
}