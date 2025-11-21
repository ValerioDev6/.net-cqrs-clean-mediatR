using Microsoft.AspNetCore.Http;
namespace CLINICA.Application.Interfaces.Services;

public interface IFileStorage
{
    Task<string> SaveFile(string container, IFormFile file);
    Task<string> EditFile(string container, IFormFile file, string route);
}
