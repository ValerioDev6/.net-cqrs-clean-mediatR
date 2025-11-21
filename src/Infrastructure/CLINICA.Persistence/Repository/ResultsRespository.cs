using System.Data;
using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Persistence.Repository;

public class ResultsRespository : IResulsRespository
{
    private readonly ApplicationDbContext _context;

    public ResultsRespository(ApplicationDbContext context)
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

    public async Task EditResult(Result result)
    {
        var connection = _context.CreateConnection;
        var sql = @"UPDATE Results
                        SET TakeExamId = @TakeExamId
                        WHERE ResultId = @ResultId";

        var parameters = new DynamicParameters();
        parameters.Add("TakeExamId", result.TakeExamId);
        parameters.Add("ResultId", result.ResultId);

        await connection.ExecuteAsync(sql, param: parameters);
    }

    public async Task EditResultDetail(ResultDetail resultDetail)
    {
        var connection = _context.CreateConnection;
        var sql = @"UPDATE ResultDetail
                        SET ResultFile = @ResultFile,
                            TakeExamDetailId = @TakeExamDetailId
                        WHERE ResultDetailId = @ResultDetailId";

        var parameters = new DynamicParameters();
        parameters.Add("ResultFile", resultDetail.ResultFile);
        parameters.Add("TakeExamDetailId", resultDetail.TakeExamDetailId);
        parameters.Add("ResultDetailId", resultDetail.ResultDetailId);

        await connection.ExecuteAsync(sql, param: parameters);
    }

    public async Task<IEnumerable<GetAllResultsResponseDto>> GetAllResultsAsync(string storeProcedure, object parameters)
    {
        var connection = _context.CreateConnection;
        var objParam = new DynamicParameters(parameters);
        var takeExams = await connection.QueryAsync<GetAllResultsResponseDto>(storeProcedure, param: objParam);
        return takeExams;
    }

    public async Task<Result?> GetResultById(int resultId)
    {
        var connection = _context.CreateConnection;
        var sql = @"SELECT ResultId, TakeExamId
                        FROM Results WHERE ResultId = @ResultId";

        var parameters = new DynamicParameters();
        parameters.Add("ResultId", resultId);

        var result = await connection.QuerySingleOrDefaultAsync<Result>(sql, param: parameters);
        return result;
    }

    public async Task<IEnumerable<ResultDetail>> GetResultDetailByResultId(int resultId)
    {
        var connection = _context.CreateConnection;
        var sql = @"SELECT ResultDetailId, ResultId, ResultFile, TakeExamDetailId
                        FROM ResultDetail WHERE ResultId = @ResultId";

        var parameters = new DynamicParameters();
        parameters.Add("ResultId", resultId);

        var resultDetail = await connection.QueryAsync<ResultDetail>(sql, param: parameters);
        return resultDetail;
    }

    public async Task<ResultDetail?> GetResultFile(int resultId, int resultDetailId)
    {
        var connection = _context.CreateConnection;
        var sql = @"SELECT ResultDetailId, ResultId, ResultFile, TakeExamDetailId
                        FROM ResultDetail WHERE ResultDetailId = @ResultDetailId
                        AND ResultId = @ResultId";

        var parameters = new DynamicParameters();
        parameters.Add("ResultId", resultId);
        parameters.Add("ResultDetailId", resultDetailId);

        var resultFile = await connection.QuerySingleOrDefaultAsync<ResultDetail>(sql, param: parameters);
        return resultFile;
    }

    public async Task<Result> RegisterResult(Result result)
    {
        var connection = _context.CreateConnection;
        var sql = @"INSERT INTO Results(TakeExamId, State, AuditCreateDate)
                        VALUES (@TakeExamId, @State, @AuditCreateDate)
                        SELECT CAST(SCOPE_IDENTITY() AS INT)";

        var parameters = new DynamicParameters();
        parameters.Add("TakeExamId", result.TakeExamId);
        parameters.Add("State", 1);
        parameters.Add("AuditCreateDate", DateTime.Now);

        var resultId = await connection
            .QueryFirstOrDefaultAsync<int>(sql, param: parameters);
        result.ResultId = resultId;
        return result;
    }

    public async Task RegisterResultDetail(ResultDetail resultDetail)
    {
        var connection = _context.CreateConnection;
        var sql = @"INSERT INTO ResultDetail(ResultId, ResultFile, TakeExamDetailId)
                        VALUES(@ResultId, @ResultFile, @TakeExamDetailId)";

        var parameters = new DynamicParameters();
        parameters.Add("ResultId", resultDetail.ResultId);
        parameters.Add("ResultFile", resultDetail.ResultFile);
        parameters.Add("TakeExamDetailId", resultDetail.TakeExamDetailId);

        await connection.ExecuteAsync(sql, param: parameters);
    }
}
