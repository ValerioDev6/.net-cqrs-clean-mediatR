
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Command.CreateCommand;

public class CreateTakeExamCommand: IRequest<BaseResponse<bool>>
{
    public int PatientId { get; set; }
    public int MedicId { get; set; }
    public IEnumerable<CreateTakeExamDetailCommand>? TakeExamDetails {get; set;}
}

public class CreateTakeExamDetailCommand
{
    public int ExamId { get; set; }
    public int AnalysisId { get; set; }
}