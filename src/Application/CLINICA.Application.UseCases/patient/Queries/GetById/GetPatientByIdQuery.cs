using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Queries.GetById;

public class GetPatientByIdQuery:IRequest<BaseResponse<GetPatientByIdResponseDto>>
{

    public int PatientId { get; set; }
    
    
}