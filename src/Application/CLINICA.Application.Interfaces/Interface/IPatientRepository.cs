using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.Interfaces.Interface;

public interface IPatientRepository : IGenericRepository<Patient>
{
    Task<IEnumerable<GetAllPatientsResponseDto>> PatientsList(
        string storeProcedure,
        object parameter
    );
}
