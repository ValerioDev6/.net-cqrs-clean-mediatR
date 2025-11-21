using System.Reflection;
using CLINICA.Application.UseCases.Common.Behaviours;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CLINICA.Application.UseCases.Extensions;

public static class InjectionExtensions
{

  public static IServiceCollection AddInjectionApplication(this IServiceCollection services)
  {

    // services.AddMediatR(configuration =>
    // {
    //   configuration.RegisterServicesFromAssembly(typeof(InjectionExtensions).Assembly);
    // });

    services.AddMediatR(x => x.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
    services.AddAutoMapper(Assembly.GetExecutingAssembly());
    services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
    return services;
  }
}