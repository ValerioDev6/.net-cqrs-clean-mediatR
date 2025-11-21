using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface ITakeExamRespository
{   
    Task<IEnumerable<GetAllTakeExamsResponseDto>> GetAllTakeExams(string storeProcedure, object parameters);
    Task<int> CountAsync(string tableName);

    Task<TakeExam?> GetTakeExamById(int id);
    Task<IEnumerable<TakeExamDetail?>> GetTakeExamDetailByTakeExamId(int id);
    Task<TakeExam> RegisterTakeExam(TakeExam takeExam);
    Task RegisterTakeExamDetail(TakeExamDetail takeExamDetail);
    Task EditTakeExam(TakeExam takeExam);
    Task EditTakeExamDetail(TakeExamDetail takeExamDetail);
    Task<bool> ChangeStateTakeExam(TakeExam takeExam);

}
