
using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Results.Queries.GetAllQuery;

public class GetAllResultQuery: IRequest<BasePaginationResponse<IEnumerable<GetAllResultsResponseDto>>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
