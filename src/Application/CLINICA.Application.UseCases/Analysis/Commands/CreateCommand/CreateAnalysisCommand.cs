

using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands.CreateCommand;

public class CreateAnalysisCommand : IRequest<BaseResponse<bool>>
{
  public string Name { get; set; } = string.Empty;
  
}