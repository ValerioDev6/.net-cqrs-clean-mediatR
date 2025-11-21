using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.ChangeStateCommand;

public class ChangeStateExamCommand: IRequest<BaseResponse<bool>>
{
    public int ExamId { get; set; }
    public int State { get; set; }

}