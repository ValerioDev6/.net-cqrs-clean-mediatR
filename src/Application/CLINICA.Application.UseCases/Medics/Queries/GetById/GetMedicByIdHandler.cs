using AutoMapper;
using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Queries.GetById;

public class GetMedicByIdHandler
    : IRequestHandler<GetMedicByIdQuery, BaseResponse<GetMedicByIdResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetMedicByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<GetMedicByIdResponseDto>> Handle(
        GetMedicByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<GetMedicByIdResponseDto>();
        try
        {
            var medit = await _unitOfWork.Medic.GetByIdAsync(SP.uspMedicById, request);
            if (medit == null)
            {
                response.IsSuccess = false;
                response.Message = "No se encontrom el id del medico";
                return response;
            }
            response.IsSuccess = true;
            response.Data = _mapper.Map<GetMedicByIdResponseDto>(medit);
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
