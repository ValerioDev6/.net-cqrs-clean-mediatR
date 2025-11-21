using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Queries.GetAll;

public class GetAllTakeExamsHandler : IRequestHandler<GetAllTakeExamsQuery, BasePaginationResponse<IEnumerable<GetAllTakeExamsResponseDto>>>
{
    private readonly ITakeExamRespository _takeExamRespository;

    public GetAllTakeExamsHandler(ITakeExamRespository takeExamRespository)
    {
        _takeExamRespository = takeExamRespository;
    }

    public async Task<BasePaginationResponse<IEnumerable<GetAllTakeExamsResponseDto>>> Handle(GetAllTakeExamsQuery request, CancellationToken cancellationToken)
    {

        var response = new BasePaginationResponse<IEnumerable<GetAllTakeExamsResponseDto>>();

        try
        {
            var count = await _takeExamRespository.CountAsync(TB.Results);
            var takeExams = await _takeExamRespository.GetAllTakeExams(SP.uspTakeExamList, request);

            if (takeExams is not null)
            {
                response.IsSuccess = true;
                response.PageNumber = request.PageNumber;
                response.TotalPages = (int)Math.Ceiling(count / (double)request.PageSize);
                response.TotalCount = count;
                response.Data = takeExams;
                response.Message = "Consulta exitosa";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
