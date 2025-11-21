using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.ChangeStateCommand;

public class ChangeStatePatientCommand : IRequest<BaseResponse<bool>>
{
    public int PatientId { get; set; }
    public int State { get; set; }

}
