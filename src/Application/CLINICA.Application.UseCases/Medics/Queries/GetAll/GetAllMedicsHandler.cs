using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Queries.GetAll;

public class GetAllMedicsHandler
    : IRequestHandler<
        GetAllMedicsQuery,
        BasePaginationResponse<IEnumerable<GetAllMedicsResponseDto>>
    >
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllMedicsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BasePaginationResponse<IEnumerable<GetAllMedicsResponseDto>>> Handle(
        GetAllMedicsQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BasePaginationResponse<IEnumerable<GetAllMedicsResponseDto>>();
        try
        {
            var count = await _unitOfWork.Medic.CountAsync(TB.Medics);
            var medics = await _unitOfWork.Medic.GetListMedics(SP.uspMedicsList, request);
            if (medics != null)
            {
                response.IsSuccess = true;
                response.PageNumber = request.PageNumber;
                response.TotalPages = (int)Math.Ceiling(count / (double)request.PageSize);
                response.TotalCount = count;
                response.Data = medics;
                response.Message = "Consulta exitosa!!";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
