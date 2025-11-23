using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.DeleteCommand;

public class DeletePatientHandler : IRequestHandler<DeletePatientCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePatientHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(
        DeletePatientCommand request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<bool>();
        try
        {
            response.Data = await _unitOfWork.Patient.ExecAsync(
                SP.uspPatientRemove,
                new { request.PatientId }
            );
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Eliminacion exitosa";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
