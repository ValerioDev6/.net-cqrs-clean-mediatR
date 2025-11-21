
using System.Data;
using CLINICA.Application.Dtos.TakeExam;
using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Persistence.Repository;

public class TakeExamRepository : ITakeExamRespository
{
    private readonly ApplicationDbContext _context;

    public TakeExamRepository(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<IEnumerable<GetAllTakeExamsResponseDto>> GetAllTakeExams(string storeProcedure, object parameters)
    {
        var connection = _context.CreateConnection;
        var objParam = new DynamicParameters(parameters);
        var takeExams = await connection.QueryAsync<GetAllTakeExamsResponseDto>(storeProcedure, param: objParam);
        return takeExams;
    }

    public async Task<int> CountAsync(string tableName)
    {

        using var connection = _context.CreateConnection;
        var query = $"SELECT COUNT(1) FROM {tableName}";
        var count = await connection.ExecuteScalarAsync<int>(query, commandType: CommandType.Text);
        return count;

    }

    public async Task<TakeExam?> GetTakeExamById(int id)
    {
        var connection = _context.CreateConnection;
        var sql = @"select TakeExamId, PatientId, MedicId  from TakeExam Where TakeExamId = @TakeExamId";
        var parameters = new DynamicParameters();
        parameters.Add("TakeExamId", id);
        var takeExam = await connection.QuerySingleOrDefaultAsync<TakeExam>(sql, param: parameters);
        return takeExam;
    }

    public async Task<IEnumerable<TakeExamDetail?>> GetTakeExamDetailByTakeExamId(int id)
    {
        var connection = _context.CreateConnection;
        var sql = @"select TakeExamDetailId, TakeExamId, ExamId, AnalysisId  from TakeExamDetail Where TakeExamId  = @TakeExamId";
        var parameters = new DynamicParameters();
        parameters.Add("TakeExamId", id);
        var takeExamDetail = await connection.QueryAsync<TakeExamDetail>(sql, param: parameters);
        return takeExamDetail;
    }

    public async Task<TakeExam> RegisterTakeExam(TakeExam takeExam)
    {
        var connection = _context.CreateConnection;
        var sql = @"INSERT INTO TakeExam(PatientId, MedicId, State, AuditCreateDate)
                        VALUES (@PatientId, @MedicId, @State, @AuditCreateDate)
                        SELECT CAST(SCOPE_IDENTITY() AS INT)";

        var parameters = new DynamicParameters();
        parameters.Add("PatientId", takeExam.PatientId);
        parameters.Add("MedicId", takeExam.MedicId);
        parameters.Add("State", 1);
        parameters.Add("AuditCreateDate", DateTime.Now);

        var takeExamId = await connection.QuerySingleOrDefaultAsync<int>(sql, param: parameters);
        takeExam.takeExamId = takeExamId;
        return takeExam;
    }

    public async Task RegisterTakeExamDetail(TakeExamDetail takeExamDetail)
    {
        var connection = _context.CreateConnection;
        var sql = @"INSERT INTO TakeExamDetail(TakeExamId, ExamId, AnalysisId)
                        VALUES (@TakeExamId, @ExamId, @AnalysisId)";

        var parameters = new DynamicParameters();
        parameters.Add("TakeExamId", takeExamDetail.TakeExamId);
        parameters.Add("ExamId", takeExamDetail.ExamId);
        parameters.Add("AnalysisId", takeExamDetail.AnalysisId);

        await connection.ExecuteAsync(sql, param: parameters);
    }

      public async Task EditTakeExam(TakeExam takeExam)
        {
            var connection = _context.CreateConnection;
            var sql = @"UPDATE TakeExam
                        SET PatientId = @PatientId,
                            MedicId = @MedicId
                        WHERE TakeExamId = @TakeExamId";

            var parameters = new DynamicParameters();
            parameters.Add("PatientId", takeExam.PatientId);
            parameters.Add("MedicId", takeExam.MedicId);
            parameters.Add("TakeExamId", takeExam.takeExamId);

            await connection.ExecuteAsync(sql, param: parameters);
        }

        public async Task EditTakeExamDetail(TakeExamDetail takeExamDetail)
        {
            var connection = _context.CreateConnection;
            var sql = @"UPDATE TakeExamDetail
                        SET ExamId = @ExamId,
                            AnalysisId = @AnalysisId
                        WHERE TakeExamDetailId = @TakeExamDetailId";

            var parameters = new DynamicParameters();
            parameters.Add("ExamId", takeExamDetail.ExamId);
            parameters.Add("AnalysisId", takeExamDetail.AnalysisId);
            parameters.Add("TakeExamDetailId", takeExamDetail.TakeExamDetailId);

            await connection.ExecuteAsync(sql, param: parameters);
        }

        public async Task<bool> ChangeStateTakeExam(TakeExam takeExam)
        {
            var connection = _context.CreateConnection;
            var sql = @"UPDATE TakeExam
                        SET State = @State
                        WHERE TakeExamId = @TakeExamId";

            var parameters = new DynamicParameters();
            parameters.Add("State", takeExam.State);
            parameters.Add("TakeExamId", takeExam.takeExamId);

            var recordsAffected = await connection.ExecuteAsync(sql, param: parameters);
            return recordsAffected > 0;
        }
}
