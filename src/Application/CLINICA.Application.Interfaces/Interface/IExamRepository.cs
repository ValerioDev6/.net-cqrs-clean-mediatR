using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IExamRepository : IGenericRepository<Exams>
{
    Task<IEnumerable<GetAllExamsResponseDto>> ListExams(string storeProcedure, object parameter);
}
