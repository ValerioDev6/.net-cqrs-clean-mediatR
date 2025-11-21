using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Queries.GetAll;

public class GetAllMedicsQuery : IRequest<BasePaginationResponse<IEnumerable<GetAllMedicsResponseDto>>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
