using AutoMapper;
using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Queries.GetAllQuery;

public class GetAllExamHandler
    : IRequestHandler<GetAllExamQuery, BasePaginationResponse<IEnumerable<GetAllExamsResponseDto>>>
{
    private readonly IExamRepository _examRepository;

    public GetAllExamHandler(IExamRepository examRepository)
    {
        _examRepository = examRepository;
    }

    public async Task<BasePaginationResponse<IEnumerable<GetAllExamsResponseDto>>> Handle(
        GetAllExamQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BasePaginationResponse<IEnumerable<GetAllExamsResponseDto>>();
        try
        {
            var count = await _examRepository.CountAsync(TB.Exams);
            var exams = await _examRepository.ListExams(SP.uspExamList, request);

            if (exams is not null)
            {
                response.IsSuccess = true;
                response.PageNumber = request.PageNumber;
                response.TotalPages = (int)Math.Ceiling(count / (double)request.PageSize);
                response.TotalCount = count;
                response.Data = exams;
                response.Message = "Consulta exitosa";
            }
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}
