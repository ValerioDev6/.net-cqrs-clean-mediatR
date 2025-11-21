using CLINICA.Application.Dtos.Analysis.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Queries.GetAllQuery;

public class GetAllAnalysisQuery : IRequest<BasePaginationResponse<IEnumerable<GetAllAnalysisResponseDto>>>
{
  public int PageNumber { get; set; } = 1;
  public int PageSize { get; set; } = 10;
}