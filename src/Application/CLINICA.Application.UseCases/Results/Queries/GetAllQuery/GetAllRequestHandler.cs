
using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Results.Queries.GetAllQuery;

public class GetAllRequestHandler : IRequestHandler<GetAllResultQuery, BasePaginationResponse<IEnumerable<GetAllResultsResponseDto>>>
{
    private readonly IResulsRespository _resulsRespository;

    public GetAllRequestHandler(IResulsRespository resulsRespository)
    {
        _resulsRespository = resulsRespository;
    }

    public async Task<BasePaginationResponse<IEnumerable<GetAllResultsResponseDto>>> Handle(GetAllResultQuery request, CancellationToken cancellationToken)
    {   
        var response = new BasePaginationResponse<IEnumerable<GetAllResultsResponseDto>>();

        try
        {
            var count = await _resulsRespository.CountAsync(TB.TakeExam);
            var results = await _resulsRespository.GetAllResultsAsync(SP.uspResultsList, request);

            if (results is not null)
            {
                response.IsSuccess = true;
                response.PageNumber = request.PageNumber;
                response.TotalPages = (int)Math.Ceiling(count / (double)request.PageSize);
                response.TotalCount = count;
                response.Data = results;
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
