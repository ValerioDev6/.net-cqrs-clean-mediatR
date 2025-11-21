using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IUserRepository
{
    Task<User> GetUserByEmailAsync(string procedure, string email);
}
