using AutoMapper;
using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Application.UseCases.TakeExam.Command.ChangeStateCommand;
using CLINICA.Application.UseCases.TakeExam.Command.CreateCommand;
using CLINICA.Application.UseCases.TakeExam.Command.UpdateCommand;
using CLINICA.Domain.Entities;
using TakeEntity = CLINICA.Domain.Entities.TakeExam;

namespace CLINICA.Application.UseCases.Mappings;

public class TakeExamMappingProfile : Profile
{
    public TakeExamMappingProfile()
    {
        CreateMap<GetTakeExamByIdResponseDto, TakeEntity>().ReverseMap();
        CreateMap<GetTakeExamDetailByTakeExamIdResponseDto, TakeExamDetail>().ReverseMap();
        CreateMap<CreateTakeExamCommand, TakeEntity>();
        CreateMap<CreateTakeExamDetailCommand, TakeExamDetail>();
        CreateMap<UpdateTakeExamCommand, TakeExamDetail>();
        CreateMap<UpdateTakeExamDetailCommand, TakeExamDetail>();
        CreateMap<ChangeTakeExamCommand, TakeEntity>();
    }
}
