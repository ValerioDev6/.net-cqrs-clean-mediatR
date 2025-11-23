using System.Transactions;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Analysis> Analysis { get; }
    IExamRepository Exam { get; }
    IPatientRepository Patient { get; }
    IMedicRepository Medic { get; }
    ITakeExamRespository TakeExam { get; }
    IResulsRespository Result { get; }
    IUserRepository User { get; }
    TransactionScope BeginTransaction();
}
