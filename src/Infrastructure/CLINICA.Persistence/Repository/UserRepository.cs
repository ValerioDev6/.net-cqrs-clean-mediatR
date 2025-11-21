
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;

namespace CLINICA.Persistence.Repository;

public class UserRepository : IUserRepository
{
    public async Task<User> GetUserByEmailAsync(string procedure, string email)
    {
        throw new NotImplementedException();
    }
}
