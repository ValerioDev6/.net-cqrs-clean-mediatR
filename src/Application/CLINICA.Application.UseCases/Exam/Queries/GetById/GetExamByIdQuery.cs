using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Queries.GetById;

public class GetExamByIdQuery : IRequest<BaseResponse<GetByIdExamResponseDto>>
{
    public int ExamId { get; set; }
}
