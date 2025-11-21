using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;
using TakeExamEntity = CLINICA.Domain.Entities.TakeExam;
namespace CLINICA.Application.UseCases.TakeExam.Command.ChangeStateCommand;

public class ChangeTakeExamHandler : IRequestHandler<ChangeTakeExamCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITakeExamRespository _takeRespository;

    public ChangeTakeExamHandler(IUnitOfWork unitOfWork, IMapper mapper, ITakeExamRespository takeRespository)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _takeRespository = takeRespository;
    }

    public async Task<BaseResponse<bool>> Handle(ChangeTakeExamCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        try
        {
            var takeExam = _mapper.Map<TakeExamEntity>(request);
            response.Data = await _takeRespository.ChangeStateTakeExam(takeExam);

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se cambio el estado correctamente!";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
