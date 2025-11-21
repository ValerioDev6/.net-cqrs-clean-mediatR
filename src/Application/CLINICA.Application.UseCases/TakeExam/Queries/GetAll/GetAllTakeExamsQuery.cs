using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Queries.GetAll;

public class GetAllTakeExamsQuery: IRequest<BasePaginationResponse<IEnumerable<GetAllTakeExamsResponseDto>>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;  

}
