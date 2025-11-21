using CLINICA.Application.Dtos.Analysis.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Queries.GetByIdQuery;

public class GetAnalysisByIdQuery : IRequest<BaseResponse<GetAnalysisByIdResponseDto>>
{
    public int AnalysisId { get; set; }
}