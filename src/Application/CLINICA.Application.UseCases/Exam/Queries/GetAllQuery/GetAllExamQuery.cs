using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Queries.GetAllQuery;

public class GetAllExamQuery : IRequest<BasePaginationResponse<IEnumerable<GetAllExamsResponseDto>>>
{
  public int PageNumber { get; set; } = 1;
  public int PageSize { get; set; } = 10;
}