
using AutoMapper;
using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Application.UseCases.Results.Command.CreateCommad;
using CLINICA.Application.UseCases.Results.Command.UpdateCommand;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.UseCases.Mappings;

public class ResultMappingProfile : Profile
{
    public ResultMappingProfile()
    {
        CreateMap<Result, GetResultByIdResponseDto>()
               .ReverseMap();

        CreateMap<ResultDetail, GetResultDetailByResultIdResponseDto>()
            .ReverseMap();

         CreateMap<CreateResultCommand, Result>()
            .ForMember(dest => dest.ResultDetails, opt => opt.Ignore());
        CreateMap<UpdateResultCommand, Result>();
        CreateMap<UpdateResultDetailCommand, ResultDetail>();
    }
}
