using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Persistence.Repository
{
    public class MedicRespository : GenericRepository<Medic>, IMedicRepository
    {
        private readonly ApplicationDbContext _context;

        public MedicRespository(ApplicationDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetAllMedicsResponseDto>> GetListMedics(
            string StoreProcedure,
            object parameter
        )
        {
            using var connection = _context.CreateConnection;
            var objParam = new DynamicParameters(parameter);
            var patients = await connection.QueryAsync<GetAllMedicsResponseDto>(
                StoreProcedure,
                param: objParam,
                commandType: CommandType.StoredProcedure
            );
            return patients;
        }
    }
}
