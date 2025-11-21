using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands.UpdateCommand;

public class UpdateAnalysisCommand : IRequest<BaseResponse<bool>>
{
  public int AnalysisId { get; set; }
  public string Name { get; set; } = string.Empty;
}