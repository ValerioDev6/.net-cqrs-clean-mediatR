using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.CreateCommand;

public class CreateExamCommand: IRequest<BaseResponse<bool>>
{
    public string Name { get; set; } = string.Empty;
    public int AnalysisId { get; set; }
}