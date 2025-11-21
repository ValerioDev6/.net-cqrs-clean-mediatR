
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Command.ChangeStateCommand;

public class ChangeTakeExamCommand : IRequest<BaseResponse<bool>>
{
    public int TakeExamId { get; set; }
    public int State { get; set; }
}
