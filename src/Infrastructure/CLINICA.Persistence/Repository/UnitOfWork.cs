using System.Transactions;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;

namespace CLINICA.Persistence.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IGenericRepository<Analysis> Analysis { get; }

    public IExamRepository Exam { get; }

    public IPatientRepository Patient { get; }

    public IMedicRepository Medic { get; }

    public ITakeExamRespository TakeExam { get; }

    public IResulsRespository Result { get; }

    public IUserRepository User { get; }

    public UnitOfWork(ApplicationDbContext context, IGenericRepository<Analysis> analysis)
    {
        _context = context;
        Analysis = analysis;
        Exam = new ExamRepository(_context);
        Patient = new PatientRespository(_context);
        Medic = new MedicRespository(_context);
        TakeExam = new TakeExamRepository(_context);
        Result = new ResultsRespository(_context);
        User = new UserRepository(_context);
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
