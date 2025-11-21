using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands;

public class DeletedAnalysisCommand : IRequest<BaseResponse<bool>>
{
  public int AnalysisId { get; set; }
}