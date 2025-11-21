

using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Command.ChangeState;

public class ChangeStateMedicHandler : IRequestHandler<ChangeStateMedicCommand, BaseResponse<bool>>
{
  private readonly IUnitOfWork _unitOfWork;
  private readonly IMapper _mapper;

  public ChangeStateMedicHandler(IUnitOfWork unitOfWork, IMapper mapper)
  {
    _unitOfWork = unitOfWork;
    _mapper = mapper;
  }

  public async Task<BaseResponse<bool>> Handle(ChangeStateMedicCommand request, CancellationToken cancellationToken)
  {
    var response = new BaseResponse<bool>();
    try
    {

      var medic = _mapper.Map<Medic>(request);

      var parameters = new { medic.MedicId, medic.State };
      response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspMedicChangeState, parameters);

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