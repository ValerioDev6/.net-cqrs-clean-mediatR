using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands.DeleteCommand;

public class DeletedAnalysisHandler : IRequestHandler<DeletedAnalysisCommand, BaseResponse<bool>>
{
  private readonly IUnitOfWork  _unitOfWork;

  public DeletedAnalysisHandler(IUnitOfWork unitOfWork)
  {
    _unitOfWork = unitOfWork;
  }

  public async Task<BaseResponse<bool>> Handle(DeletedAnalysisCommand request, CancellationToken cancellationToken)
  {
    var response = new BaseResponse<bool>();

    try
    {
      response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspAnalysisRemove,new { request.AnalysisId});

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