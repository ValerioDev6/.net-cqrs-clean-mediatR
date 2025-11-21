using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;
using AnalysisEntity = CLINICA.Domain.Entities.Analysis;

namespace CLINICA.Application.UseCases.Analysis.Commands.UpdateCommand;

public class UpdateAnalysisHandler : IRequestHandler<UpdateAnalysisCommand, BaseResponse<bool>>
{
  private readonly IUnitOfWork _unitOfWork;
  private readonly IMapper _mapper;

  public UpdateAnalysisHandler( IMapper mapper, IUnitOfWork unitOfWork)
  {
    _mapper = mapper;
    _unitOfWork = unitOfWork;
  }

  public async Task<BaseResponse<bool>> Handle(UpdateAnalysisCommand request, CancellationToken cancellationToken)
  {
    var response = new BaseResponse<bool>();

    try
    {
      var analysis = _mapper.Map<AnalysisEntity>(request);
      var parameters = new { analysis.AnalysisId, analysis.Name };
      response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspAnalysisUpdate, parameters);
      if (response.Data)
      {
        response.IsSuccess = true;
        response.Message = GLOBAL_MESSAGES.MESSAGE_UPDATED;
      }
    }
    catch (Exception ex)
    {
      response.Message = ex.Message;
    }

    return response;
  }
}