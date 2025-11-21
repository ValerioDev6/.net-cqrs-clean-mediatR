
using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Queries.GetByIdQuery;

public class GetTakeExamByIdQuery : IRequest<BaseResponse<GetTakeExamByIdResponseDto>>
{
    public int TakeExamId { get; set; }
}
