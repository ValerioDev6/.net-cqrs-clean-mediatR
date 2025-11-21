using AutoMapper;
using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.UseCases.Exam.Commands.ChangeStateCommand;
using CLINICA.Application.UseCases.Exam.Commands.CreateCommand;
using CLINICA.Application.UseCases.Exam.Commands.UpdateCommand;
using ExamsEntity = CLINICA.Domain.Entities.Exams;

namespace CLINICA.Application.UseCases.Mappings;

public class ExamMappingProfile: Profile
{
    public ExamMappingProfile()
    {
         
        CreateMap<ExamsEntity, GetByIdExamResponseDto>()
            .ReverseMap();
        CreateMap<CreateExamCommand, ExamsEntity>();
        CreateMap<UpdateExamCommand, ExamsEntity>();
        CreateMap<ChangeStateExamCommand, ExamsEntity>();
    }
}