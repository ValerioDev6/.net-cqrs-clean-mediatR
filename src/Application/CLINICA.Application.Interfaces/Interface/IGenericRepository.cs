namespace CLINICA.Application.Interfaces.Interface;

public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(string storeProcedure);
    Task<T?> GetById(string storeProcedure, object parameter);
    Task<bool> ExecAsync(string storeProcedure, object parameter);
    Task<IEnumerable<T>> GetAllWithPagination(string storeProcedure, object parameters);
    Task<int> CountAsync(string tableName);

}
