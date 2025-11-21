using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.DeleteCommand;

public class DeleteExamCommand: IRequest<BaseResponse<bool>>
{
    public int ExamId { get; set; }
}