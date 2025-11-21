using System.Transactions;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;

namespace CLINICA.Persistence.Repository;

public class UnitOfWork : IUnitOfWork
{
    public IGenericRepository<Analysis> Analysis { get; }
    public IGenericRepository<Exams> Exams { get; }
    public IGenericRepository<Patient> Patients { get; }
    public IGenericRepository<Medic> Medics { get; }

    public IGenericRepository<TakeExam> TakeExams { get; }

    public IGenericRepository<Result> Results {get;}

    public UnitOfWork(IGenericRepository<Analysis> analysis,
                      IGenericRepository<Exams> exams,
                      IGenericRepository<Medic> medics,
                      IGenericRepository<Patient> patients,
                      IGenericRepository<TakeExam> takeExams,
                      IGenericRepository<Result> results
                     )
    {
        Analysis = analysis;
        Exams = exams;
        Patients = patients;
        Medics = medics;
        TakeExams = takeExams;
        Results = results;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public TransactionScope BeginTransaction()
    {
        var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        return transaction;
    }

}