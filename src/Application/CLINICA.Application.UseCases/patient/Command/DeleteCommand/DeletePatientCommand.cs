
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.DeleteCommand;

public class DeletePatientCommand: IRequest<BaseResponse<bool>>
{
    public int PatientId { get; set; }
}
