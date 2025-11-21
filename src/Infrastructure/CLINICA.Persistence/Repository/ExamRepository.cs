using System.Data;
using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Persistence.Repository;

public class ExamRepository: IExamRepository
{
    private readonly ApplicationDbContext _context;

    public ExamRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CountAsync(string tableName)
    {
        using var connection = _context.CreateConnection;
        var query = $"SELECT COUNT(1) FROM {tableName}";

        var count = await connection.ExecuteScalarAsync<int>(query, commandType: CommandType.Text);
        return count;
    }


    public async Task<IEnumerable<GetAllExamsResponseDto>> ListExams(string storeProcedure, object parameter)
    {
       using var connection = _context.CreateConnection;
        var objParam = new DynamicParameters(parameter);
        var exam = await connection.QueryAsync<GetAllExamsResponseDto>(storeProcedure, param: objParam, commandType: CommandType.StoredProcedure);
        
        return exam;
    }
}