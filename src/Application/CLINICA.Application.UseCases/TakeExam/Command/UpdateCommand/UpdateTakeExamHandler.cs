using TakeExamEntity  = CLINICA.Domain.Entities.TakeExam;
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;
using CLINICA.Domain.Entities;

namespace CLINICA.Application.UseCases.TakeExam.Command.UpdateCommand;

public class UpdateTakeExamHandler : IRequestHandler<UpdateTakeExamCommand, BaseResponse<bool>>
{
    private readonly ITakeExamRespository _takeExamRespository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateTakeExamHandler(IUnitOfWork unitOfWork, ITakeExamRespository takeExamRespository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _takeExamRespository = takeExamRespository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<bool>> Handle(UpdateTakeExamCommand request, CancellationToken cancellationToken)
    {
         var response = new BaseResponse<bool>();

            using var transaction = _unitOfWork.BeginTransaction();

            try
            {
                var takeExam = _mapper.Map<TakeExamEntity>(request);
                await _takeExamRespository.EditTakeExam(takeExam);

                foreach (var detail in request.TakeExamDetails!)
                {
                    var editTakeExamDetail = new TakeExamDetail
                    {
                        ExamId = detail.ExamId,
                        AnalysisId = detail.AnalysisId,
                        TakeExamDetailId = detail.TakeExamDetailId,
                    };

                    await _takeExamRespository.EditTakeExamDetail(editTakeExamDetail);
                }

                transaction.Complete();
                response.IsSuccess = true;
                response.Message = "Se actualizo exitosamente";
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }

            return response;
    }
}
