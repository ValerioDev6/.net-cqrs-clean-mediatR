using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.Dtos.Medics.Response;

namespace CLINICA.Application.Interfaces.Interface
{
    public interface IMedicRepository
    {
        Task<IEnumerable<GetAllMedicsResponseDto>> GetListMedics(string StoreProcedure, object parameter);

    }
}