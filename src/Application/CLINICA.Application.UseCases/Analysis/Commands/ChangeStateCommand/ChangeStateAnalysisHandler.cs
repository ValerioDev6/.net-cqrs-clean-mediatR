using System.Net.NetworkInformation;
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;

using AnalysisEntity = CLINICA.Domain.Entities.Analysis; 
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Analysis.Commands.ChangeStateCommand;

public class ChangeStateAnalysisHandler:IRequestHandler<ChangeStateAnalysisCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork  _unitOfWork;
    private readonly IMapper _mapper;
    
    public ChangeStateAnalysisHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<bool>> Handle(ChangeStateAnalysisCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        try
        {

            var analysis = _mapper.Map<AnalysisEntity>(request);

            var parameters = new { analysis.AnalysisId, analysis.State };
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspAnalysisChangeState, parameters);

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