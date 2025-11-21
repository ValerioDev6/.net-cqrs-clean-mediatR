using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Queries.GetAll;

public class GetAllPatientsQuery : IRequest<BasePaginationResponse<IEnumerable<GetAllPatientsResponseDto>>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}