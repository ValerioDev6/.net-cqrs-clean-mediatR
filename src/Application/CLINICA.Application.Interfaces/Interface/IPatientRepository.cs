using CLINICA.Application.Dtos.Patient.Response;

namespace CLINICA.Application.Interfaces.Interface;

public interface IPatientRepository
{
    Task<IEnumerable<GetAllPatientsResponseDto>> PatientsList(string storeProcedure, object parameter);
}