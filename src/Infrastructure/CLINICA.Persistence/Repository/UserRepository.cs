using System.Data;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Persistence.Repository;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<User> GetUserByEmailAsync(string procedure, string email)
    {
        using var connection = _context.CreateConnection;
        var parameters = new DynamicParameters();
        parameters.Add("@Email", email);
        var user = await connection.QueryFirstOrDefaultAsync<User>(
            procedure,
            parameters,
            commandType: CommandType.StoredProcedure
        );
        return user!;
    }
}
