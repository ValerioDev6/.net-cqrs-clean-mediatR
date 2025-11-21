using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.Dtos.Medics.Response;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Queries.GetById;

public class GetMedicByIdQuery : IRequest<BaseResponse<GetMedicByIdResponseDto>>
{
    public int MedicId { get; set; }
}
