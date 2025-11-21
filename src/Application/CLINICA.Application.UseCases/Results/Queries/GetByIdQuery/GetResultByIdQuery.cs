using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Results.Queries.GetByIdQuery;

public class GetResultByIdQuery: IRequest<BaseResponse<GetResultByIdResponseDto>>
{
    public int ResultId { get; set; }
}
