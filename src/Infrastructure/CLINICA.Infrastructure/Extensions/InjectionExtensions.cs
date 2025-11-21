
using CLINICA.Application.Interfaces.Services;
using CLINICA.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CLINICA.Infrastructure.Extensions;

public static class InjectionExtensions
{
    public static IServiceCollection AddInjectionInfrastructure(this IServiceCollection services)
    {
        services.AddTransient<IFileStorage, FileStorage>();
        return services;
    }

}
