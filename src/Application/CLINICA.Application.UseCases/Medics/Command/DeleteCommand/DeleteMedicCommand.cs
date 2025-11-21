
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Command.DeleteCommand;

public class DeleteMedicCommand: IRequest<BaseResponse<bool>>
{
    public int MedicId { get; set; }
}
