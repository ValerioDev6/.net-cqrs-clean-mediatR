using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
