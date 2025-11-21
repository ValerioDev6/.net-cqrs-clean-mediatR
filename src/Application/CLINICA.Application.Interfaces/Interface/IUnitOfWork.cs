using System.Transactions;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IUnitOfWork : IDisposable
{
       IGenericRepository<Analysis> Analysis { get; }
       IGenericRepository<Exams> Exams { get; }
       IGenericRepository<Patient> Patients { get; }
       IGenericRepository<Medic> Medics { get; }
       IGenericRepository<TakeExam> TakeExams { get; }
       IGenericRepository<Result> Results { get; }

       TransactionScope BeginTransaction();

}