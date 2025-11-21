
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using MediatR;
using TakeExamEntity = CLINICA.Domain.Entities.TakeExam;

namespace CLINICA.Application.UseCases.TakeExam.Command.CreateCommand;

public class CreateTakeExamHandler : IRequestHandler<CreateTakeExamCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITakeExamRespository _takeExamRespository;
    public CreateTakeExamHandler(IMapper mapper, IUnitOfWork unitOfWork, ITakeExamRespository takeExamRespository)
    {
        _takeExamRespository = takeExamRespository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(CreateTakeExamCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        using var transaction = _unitOfWork.BeginTransaction();
        try
        {
            var takeExam = _mapper.Map<TakeExamEntity>(request);
            var takeExamReg = await _takeExamRespository.RegisterTakeExam(takeExam);
            foreach (var detail in takeExamReg.TakeExamDetails)
            {
                var newTakeExamDetail = new TakeExamDetail
                {
                    TakeExamId = (int)takeExamReg.takeExamId!,
                    ExamId = detail!.ExamId,
                    AnalysisId = detail!.AnalysisId
                };
                await _takeExamRespository.RegisterTakeExamDetail(newTakeExamDetail);
            }

            transaction.Complete();
            response.IsSuccess = true;
            response.Message = "Se registro correctamente";
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
