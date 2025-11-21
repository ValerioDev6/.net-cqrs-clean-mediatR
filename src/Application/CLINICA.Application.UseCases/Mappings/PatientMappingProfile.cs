using AutoMapper;
using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Application.UseCases.patient.Command.ChangeStateCommand;
using CLINICA.Application.UseCases.patient.Command.CreateCommand;
using CLINICA.Application.UseCases.patient.Command.UpdateCommand;
using PatientEntity = CLINICA.Domain.Entities.Patient;
namespace CLINICA.Application.UseCases.Mappings;

public class PatientMappingProfile:Profile
{
    public PatientMappingProfile()
    {
        CreateMap<PatientEntity, GetPatientByIdResponseDto>()
            .ReverseMap();
        CreateMap<CreatePatientCommand, PatientEntity>();
        CreateMap<UpdatePatientCommand, PatientEntity>();
        CreateMap<ChangeStatePatientCommand, PatientEntity>();

    }
}