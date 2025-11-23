using AutoMapper;
using CLINICA.Application.Dtos.Analysis.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Queries.GetAllQuery;

public class GetAllAnalysisHandler
    : IRequestHandler<
        GetAllAnalysisQuery,
        BasePaginationResponse<IEnumerable<GetAllAnalysisResponseDto>>
    >
{
    private readonly IMapper _mapper;

    //    private readonly IAnalysisRepository _analysisRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllAnalysisHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BasePaginationResponse<IEnumerable<GetAllAnalysisResponseDto>>> Handle(
        GetAllAnalysisQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BasePaginationResponse<IEnumerable<GetAllAnalysisResponseDto>>();

        try
        {
            var count = await _unitOfWork.Analysis.CountAsync(TB.Analysis);
            var analysis = await _unitOfWork.Analysis.GetAllWithPaginationAsync(
                SP.uspAnalysisList,
                request
            );
            if (analysis is not null)
            {
                response.IsSuccess = true;
                response.PageNumber = request.PageNumber;
                response.TotalPages = (int)Math.Ceiling(count / (double)request.PageSize);
                response.TotalCount = count;
                response.Data = _mapper.Map<IEnumerable<GetAllAnalysisResponseDto>>(analysis);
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
