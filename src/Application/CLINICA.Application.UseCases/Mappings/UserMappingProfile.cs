using AutoMapper;
using CLINICA.Application.UseCases.Users.Command.CreateCommand;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.UseCases.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<CreateUserCommand, User>();
    }
}
