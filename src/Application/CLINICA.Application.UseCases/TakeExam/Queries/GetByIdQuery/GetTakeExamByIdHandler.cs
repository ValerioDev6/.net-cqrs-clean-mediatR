
using AutoMapper;
using CLINICA.Application.Dtos.TakeExam.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.TakeExam.Queries.GetByIdQuery;

public class GetTakeExamByIdHandler : IRequestHandler<GetTakeExamByIdQuery, BaseResponse<GetTakeExamByIdResponseDto>>
{
    private readonly ITakeExamRespository _takeExamRespository;
    private readonly IMapper _mapper;

    public GetTakeExamByIdHandler(IMapper mapper,ITakeExamRespository takeExamRespository)
    {
        _mapper = mapper;
        _takeExamRespository = takeExamRespository;
    }

    public async Task<BaseResponse<GetTakeExamByIdResponseDto>> Handle(GetTakeExamByIdQuery request, CancellationToken cancellationToken)
    {   
        var response = new BaseResponse<GetTakeExamByIdResponseDto>();
        try
        {
            var takeExams = await _takeExamRespository.GetTakeExamById(request.TakeExamId);
            takeExams!.TakeExamDetails = await _takeExamRespository.GetTakeExamDetailByTakeExamId(request.TakeExamId);
            response.IsSuccess = true;
            response.Data = _mapper.Map<GetTakeExamByIdResponseDto>(takeExams);
            response.Message = " Consulta exitosa";
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
