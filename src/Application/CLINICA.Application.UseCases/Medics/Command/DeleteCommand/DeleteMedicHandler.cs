
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Command.DeleteCommand;

public class DeleteMedicHandler : IRequestHandler<DeleteMedicCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMedicHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(DeleteMedicCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        try
        {
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspMedicRemove, new { request.MedicId });

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Eliminacion Exitosa!!!";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
