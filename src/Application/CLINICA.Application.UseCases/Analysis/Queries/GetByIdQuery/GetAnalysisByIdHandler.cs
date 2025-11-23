using AutoMapper;
using CLINICA.Application.Dtos.Analysis.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Queries.GetByIdQuery;

public class GetAnalysisByIdHandler
    : IRequestHandler<GetAnalysisByIdQuery, BaseResponse<GetAnalysisByIdResponseDto>>
{
    private readonly IMapper _mapper;

    // private readonly IAnalysisRepository _analysisRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GetAnalysisByIdHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<GetAnalysisByIdResponseDto>> Handle(
        GetAnalysisByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<GetAnalysisByIdResponseDto>();
        try
        {
            var analysis = await _unitOfWork.Analysis.GetByIdAsync(
                SP.uspAnalysisById,
                new { request.AnalysisId }
            );
            if (analysis is null)
            {
                response.IsSuccess = false;
                response.Message = "No se encontro registro";
                return response;
            }

            response.IsSuccess = true;
            response.Data = _mapper.Map<GetAnalysisByIdResponseDto>(analysis);
            response.Message = "Consulta exitosa!!";
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}
