using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IExamRepository
{
    Task<IEnumerable<GetAllExamsResponseDto>> ListExams(string storeProcedure, object parameter);
    Task<int> CountAsync(string tableName);

}