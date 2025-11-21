using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Command.UpdateCommand;

public class UpdateTakeExamCommand : IRequest<BaseResponse<bool>>
{

    public int TakeExamId { get; set; }
    public int PatientId { get; set; }
    public int MedicId { get; set; }
    public IEnumerable<UpdateTakeExamDetailCommand>? TakeExamDetails { get; set; }

}
public class UpdateTakeExamDetailCommand
{
    public int TakeExamDetailId { get; set; }
    public int ExamId { get; set; }
    public int AnalysisId { get; set; }
}