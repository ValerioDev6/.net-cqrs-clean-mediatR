using CLINICA.Application.Dtos.Results.Response;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IResulsRespository
{
    Task<IEnumerable<GetAllResultsResponseDto>> GetAllResultsAsync(string storeProcedure, object parameters);
    Task<int> CountAsync(string tableName);
    Task<Result?> GetResultById(int resultId);
    Task<IEnumerable<ResultDetail>> GetResultDetailByResultId(int resultId);
    Task<Result> RegisterResult(Result result);
    Task RegisterResultDetail(ResultDetail resultDetail);
    Task EditResult(Result result);
    Task EditResultDetail(ResultDetail resultDetail);
    Task<ResultDetail?> GetResultFile(int resultId, int resultDetailId);
}
