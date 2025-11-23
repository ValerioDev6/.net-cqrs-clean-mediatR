using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Infrastructure.Authentication;

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _context;

    public PermissionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HashSet<string>> GetPermissionAsync(int userId)
    {
        // var permissions = _context
        //     .User.Include(ur => ur.Role)
        //         .ThenInclude(r => r.Permissions)
        //     .Where(ur => ur.UserId == userId)
        //     .SelectMany(ur => ur.Role.Permissions.Select(p => p.Name))
        //     .ToHashSet();

        using var connection = _context.CreateConnection;
        var query =
            @"
            SELECT 
	            p.Name
            FROM Users u
            INNER JOIN Roles r ON u.RoleId = r.RoleId
            INNER JOIN RolePermissions rp ON r.RoleId = rp.RoleId
            INNER JOIN Permissions p ON rp.PermissionId = p.PermissionId
            WHERE u.UserId = @UserId";

        var parameters = new DynamicParameters();
        parameters.Add("userId", userId);
        var result = await connection.QueryAsync<string>(query, parameters);
        var permissions = new HashSet<string>(result);
        return permissions;
    }
}
