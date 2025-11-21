using CLINICA.Application.Interfaces.Interface;
using CLINICA.Persistence.Context;
using CLINICA.Persistence.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace CLINICA.Persistence.Extensions;

public static class InjectionExtensions
{
    public static IServiceCollection AddInjectionPersistence(this IServiceCollection services)
    {
        services.AddSingleton<ApplicationDbContext>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAnalysisRepository, AnalysisRepository>();
        services.AddScoped<IExamRepository, ExamRepository>();
        services.AddScoped<IPatientRepository, PatientRespository>();
        services.AddScoped<IMedicRepository, MedicRespository>();
        services.AddScoped<ITakeExamRespository, TakeExamRepository>();
        services.AddScoped<IResulsRespository, ResultsRespository>();

        return services;
    }
}