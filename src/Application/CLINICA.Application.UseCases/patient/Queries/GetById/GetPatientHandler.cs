using AutoMapper;
using CLINICA.Application.Dtos.Patient.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Queries.GetById;

public class GetPatientHandler
    : IRequestHandler<GetPatientByIdQuery, BaseResponse<GetPatientByIdResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetPatientHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<GetPatientByIdResponseDto>> Handle(
        GetPatientByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<GetPatientByIdResponseDto>();
        try
        {
            var patient = await _unitOfWork.Patient.GetByIdAsync(SP.uspPatientById, request);
            if (patient == null)
            {
                response.IsSuccess = false;
                response.Message = "No se encontrom el id del paciente";
                return response;
            }
            response.IsSuccess = true;
            response.Data = _mapper.Map<GetPatientByIdResponseDto>(patient);
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}
