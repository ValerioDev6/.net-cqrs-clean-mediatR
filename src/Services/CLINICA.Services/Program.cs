using CLINICA.Application.UseCases.Extensions;
using CLINICA.Infrastructure.Extensions;
using CLINICA.Persistence.Extensions;
using CLINICA.Services.Authentication;
using CLINICA.Services.Middlewares;
using Microsoft.Identity.Client.Extensibility;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Scalar
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();

// Reference a Persistence from infrastructure
builder.Services.AddInjectionPersistence();
builder.Services.AddInjectionInfrastructure(builder.Configuration);

// reference a Application Usecases
builder.Services.AddInjectionApplication();

// Authentication
builder.Services.AddAuthenticationExtension(builder.Configuration);

// para usar el httpAccesor
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(opt =>
    {
        opt.WithTitle("Clinica Clean Architecture - CQRS - Unit of Work - Patron Repository")
            .WithTheme(ScalarTheme.Mars)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
    app.MapOpenApi();
}

// Authentication
app.UseAuthentication();
app.UseAuthorization();

// middleware
app.AddMiddleware();

app.UseHttpsRedirection();

// archives statics
app.UseStaticFiles();
app.MapControllers();

app.Run();
