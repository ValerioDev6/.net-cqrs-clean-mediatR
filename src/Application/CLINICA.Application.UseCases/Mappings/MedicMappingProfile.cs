using AutoMapper;
using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Application.UseCases.Medics.Command.ChangeState;
using CLINICA.Application.UseCases.Medics.Command.CreateCommand;
using CLINICA.Application.UseCases.Medics.Command.UpdateCommand;
using MedicEntity = CLINICA.Domain.Entities.Medic;
namespace CLINICA.Application.UseCases.Mappings;

public class MedicMappingProfile : Profile
{
  public MedicMappingProfile()
  {
     CreateMap<MedicEntity, GetMedicByIdResponseDto>()
            .ReverseMap();
    CreateMap<CreateMedicCommand, MedicEntity>();
    CreateMap<UpdateMedicCommand, MedicEntity>();
    CreateMap<ChangeStateMedicCommand, MedicEntity>();

  }
}
