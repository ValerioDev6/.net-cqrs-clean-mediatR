using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.UpdateCommand;

public class UpdateExamCommand: IRequest<BaseResponse<bool>>
{
    public int ExamId { get; set; }
    public int AnalysisId { get; set; }
    public string Name { get; set; } = string.Empty;
}