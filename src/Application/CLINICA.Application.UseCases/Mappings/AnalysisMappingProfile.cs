using AutoMapper;

using CLINICA.Application.Dtos.Analysis.Response;
using CLINICA.Application.UseCases.Analysis.Commands.ChangeStateCommand;
using CLINICA.Application.UseCases.Analysis.Commands.CreateCommand;
using CLINICA.Application.UseCases.Analysis.Commands.UpdateCommand;
using AnalysisEntity = CLINICA.Domain.Entities.Analysis;

namespace CLINICA.Application.UseCases.Mappings;

public class AnalysisMappingProfile : Profile
{
    public AnalysisMappingProfile()
    {
        CreateMap<AnalysisEntity, GetAllAnalysisResponseDto>()
                .ForMember(x => x.StateAnalysis, x => x.MapFrom(y => y.State == 1 ? "ACTIVO" : "INACTIVO"))
                .ReverseMap();
        CreateMap<AnalysisEntity, GetAnalysisByIdResponseDto>()
            .ReverseMap();

        CreateMap<CreateAnalysisCommand, AnalysisEntity>();
        CreateMap<UpdateAnalysisCommand, AnalysisEntity>();
        CreateMap<ChangeStateAnalysisCommand, AnalysisEntity>();
    }

}