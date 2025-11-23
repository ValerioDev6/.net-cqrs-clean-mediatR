using System.Data;
using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Domain.Entities;
using CLINICA.Persistence.Context;
using Dapper;

namespace CLINICA.Persistence.Repository;

public class PatientRespository : GenericRepository<Patient>, IPatientRepository
{
    private readonly ApplicationDbContext _context;

    public PatientRespository(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetAllPatientsResponseDto>> PatientsList(
        string storeProcedure,
        object parameter
    )
    {
        using var connection = _context.CreateConnection;
        var objParam = new DynamicParameters(parameter);
        var patients = await connection.QueryAsync<GetAllPatientsResponseDto>(
            storeProcedure,
            param: objParam,
            commandType: CommandType.StoredProcedure
        );
        return patients;
    }
}
