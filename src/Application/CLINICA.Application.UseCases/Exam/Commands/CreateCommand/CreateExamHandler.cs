using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Commands.CreateCommand;

public class CreateExamHandler: IRequestHandler<CreateExamCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateExamHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<bool>> Handle(CreateExamCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        try
        {   
            
            var exam = _mapper.Map<Exams>(request);
            var parameters = new
            {
                exam.Name,
                exam.AnalysisId
            };
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspExamRegister, parameters);

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se registro correctamente";
            }

        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}