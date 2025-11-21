using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Queries.GetAll;

public class GetAllPatientsHandler : IRequestHandler<GetAllPatientsQuery, BasePaginationResponse<IEnumerable<GetAllPatientsResponseDto>>>
{
    private readonly IPatientRepository _patientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllPatientsHandler(IPatientRepository patientRepository, IUnitOfWork unitOfWork)
    {
        _patientRepository = patientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BasePaginationResponse<IEnumerable<GetAllPatientsResponseDto>>> Handle(GetAllPatientsQuery request, CancellationToken cancellationToken)
    {
        var response = new BasePaginationResponse<IEnumerable<GetAllPatientsResponseDto>>();
        try
        {
            var count = await _unitOfWork.Patients.CountAsync(TB.Patients);
            var patients = await _patientRepository.PatientsList(SP.uspPatientList, request);
            if (patients != null)
            {
                response.IsSuccess = true;
                response.PageNumber = request.PageNumber;
                response.TotalPages = (int)Math.Ceiling(count / (double)request.PageSize);
                response.TotalCount = count;
                response.Data = patients;
                response.Message = "Consulta exitosa!!";
            }
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}