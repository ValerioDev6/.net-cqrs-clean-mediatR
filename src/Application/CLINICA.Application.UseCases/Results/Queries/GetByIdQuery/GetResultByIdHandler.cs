using AutoMapper;
using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Results.Queries.GetByIdQuery;

public class GetResultByIdHandler : IRequestHandler<GetResultByIdQuery, BaseResponse<GetResultByIdResponseDto>>
{
    private readonly IResulsRespository _resultRespository;
    private readonly IMapper _mapper;

    public GetResultByIdHandler(IResulsRespository resultRespository, IMapper mapper)
    {
        _resultRespository = resultRespository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<GetResultByIdResponseDto>> Handle(GetResultByIdQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<GetResultByIdResponseDto>();

        try
        {

            var results = await _resultRespository.GetResultById(request.ResultId);
            if (results == null)
            {
                response.IsSuccess = false;
                response.Message = "No se encontró el resultado";
                return response;
            }
            results.ResultDetails = await _resultRespository.GetResultDetailByResultId(request.ResultId);
            response.IsSuccess = true;
            response.Data = _mapper.Map<GetResultByIdResponseDto>(results);
            response.Message = "Consulta exitosa!";
        }
        catch (Exception ex)
        {

            response.Message = ex.Message;
        }

        return response;
    }
}
