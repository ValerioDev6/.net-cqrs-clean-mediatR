using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.DeleteCommand;

public class DeleteExamHandler: IRequestHandler<DeleteExamCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteExamHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(DeleteExamCommand request, CancellationToken cancellationToken)
    {   
        var response = new BaseResponse<bool>();
        try
        {
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspExamRemove,new { request.ExamId});

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Eliminacion Exitosa!!!";
            }

        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }
        
        return response;
    }
}