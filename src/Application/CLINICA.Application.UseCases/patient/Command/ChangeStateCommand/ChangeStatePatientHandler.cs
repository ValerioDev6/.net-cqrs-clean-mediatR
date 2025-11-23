using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.ChangeStateCommand;

public class ChangeStatePatientHandler
    : IRequestHandler<ChangeStatePatientCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ChangeStatePatientHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(
        ChangeStatePatientCommand request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<bool>();
        try
        {
            var patient = _mapper.Map<Patient>(request);
            var parameters = new { patient.PatientId, patient.State };

            response.Data = await _unitOfWork.Patient.ExecAsync(
                SP.uspPatientChangeState,
                parameters
            );
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se actualizo el estado correctamente!!!";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
