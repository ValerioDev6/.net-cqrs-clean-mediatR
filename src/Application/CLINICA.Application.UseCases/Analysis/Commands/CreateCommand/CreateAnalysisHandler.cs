
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using AnalysisEntity = CLINICA.Domain.Entities.Analysis;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands.CreateCommand;

public class CreateAnalysisHandler : IRequestHandler<CreateAnalysisCommand, BaseResponse<bool>>
{
  private readonly IUnitOfWork _unitOfWork;
  private readonly IMapper _mapper;

  public CreateAnalysisHandler(IMapper mapper, IUnitOfWork unitOfWork)
  {
    _mapper = mapper;
    _unitOfWork = unitOfWork;
  }

  public async Task<BaseResponse<bool>> Handle(CreateAnalysisCommand request, CancellationToken cancellationToken)
  {
    var response = new BaseResponse<bool>();
    try
    {
      var analysis = _mapper.Map<AnalysisEntity>(request);
      var parameters = new { analysis.Name };
      response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspAnalysisRegister, parameters);

      if (response.Data)
      {
        response.IsSuccess = true;
        response.Message = "Se registro correctamente";
      }
    }
    catch (Exception ex)
    {
      response.Message = ex.Message;
    }
    return response;
  }
}