using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Command.ChangeState;

public class ChangeStateMedicCommand: IRequest<BaseResponse<bool>>
{
    public int MedicId { get; set; }
    public int State { get; set; }
}   
