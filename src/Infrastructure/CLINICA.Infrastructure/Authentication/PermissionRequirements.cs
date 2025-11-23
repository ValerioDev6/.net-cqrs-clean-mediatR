using Microsoft.AspNetCore.Authorization;

namespace CLINICA.Infrastructure.Authentication;

public class PermissionRequirements : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirements(string permission)
    {
        Permission = permission;
    }
}
