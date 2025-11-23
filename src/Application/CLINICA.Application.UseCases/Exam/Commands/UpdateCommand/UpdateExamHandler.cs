using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.UpdateCommand;

public class UpdateExamHandler : IRequestHandler<UpdateExamCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateExamHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<bool>> Handle(
        UpdateExamCommand request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<bool>();

        try
        {
            var exman = _mapper.Map<Exams>(request);
            var parameters = new
            {
                exman.Name,
                exman.AnalysisId,
                exman.ExamId,
            };
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspExamEdit, parameters);
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Examen actulizado exitosamente.";
            }
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}
