// using System.Transactions;
// using CLINICA.Application.Interfaces.Interface;
// using CLINICA.Domain.Entities;
// using CLINICA.Persistence.Context;

// namespace CLINICA.Persistence.Repository;

// public class UnitOfWorkV1 :
// {
//     // private readonly ApplicationDbContext _context;

//     public IGenericRepository<Analysis> Analysis { get; }
//     public IGenericRepository<Exams> Exams { get; }
//     public IGenericRepository<Patient> Patients { get; }
//     public IGenericRepository<Medic> Medics { get; }

//     public IGenericRepository<TakeExam> TakeExams { get; }

//     public IGenericRepository<Result> Results { get; }

//     public IGenericRepository<User> Users { get; }

//     public UnitOfWorkV1(
//         IGenericRepository<Analysis> analysis,
//         IGenericRepository<Exams> exams,
//         IGenericRepository<Medic> medics,
//         IGenericRepository<Patient> patients,
//         IGenericRepository<TakeExam> takeExams,
//         IGenericRepository<Result> results,
//         IGenericRepository<User> users
//     )
//     {
//         Analysis = analysis;
//         Exams = exams;
//         Patients = patients;
//         Medics = medics;
//         TakeExams = takeExams;
//         Results = results;
//         Users = users;
//     }

//     public void Dispose()
//     {
//         GC.SuppressFinalize(this);
//     }

//     public TransactionScope BeginTransaction()
//     {
//         var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
//         return transaction;
//     }
// }
