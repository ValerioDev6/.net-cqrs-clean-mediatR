using AutoMapper;
using CLINICA.Application.Dtos.Exams.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Exam.Queries.GetById;

public class GetExamHandler
    : IRequestHandler<GetExamByIdQuery, BaseResponse<GetByIdExamResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetExamHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<GetByIdExamResponseDto>> Handle(
        GetExamByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<GetByIdExamResponseDto>();
        try
        {
            var exam = await _unitOfWork.Exam.GetByIdAsync(SP.uspExamById, request);

            if (exam == null)
            {
                response.IsSuccess = false;
                response.Message = "No se encontrom el id del examen";
                return response;
            }
            response.IsSuccess = true;
            response.Data = _mapper.Map<GetByIdExamResponseDto>(exam);
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }

        return response;
    }
}
