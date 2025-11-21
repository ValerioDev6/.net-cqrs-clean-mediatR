
namespace CLINICA.Application.UseCases.Common.Base
{
    public class BasePaginationResponse<T> : BaseGenericResponse<T>
    {
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public bool HashPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}