using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface
{
    public interface IMedicRepository : IGenericRepository<Medic>
    {
        Task<IEnumerable<GetAllMedicsResponseDto>> GetListMedics(
            string StoreProcedure,
            object parameter
        );
    }
}
