using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands.ChangeStateCommand;

public class ChangeStateAnalysisCommand: IRequest<BaseResponse<bool>>
{ 
    public int AnalysisId { get; set; }
    public int State { get; set; }
}