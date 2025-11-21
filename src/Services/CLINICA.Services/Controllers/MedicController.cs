using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINICA.Application.UseCases.Medics.Command.ChangeState;
using CLINICA.Application.UseCases.Medics.Command.CreateCommand;
using CLINICA.Application.UseCases.Medics.Command.DeleteCommand;
using CLINICA.Application.UseCases.Medics.Command.UpdateCommand;
using CLINICA.Application.UseCases.Medics.Queries.GetAll;
using CLINICA.Application.UseCases.Medics.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CLINICA.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MedicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllMedicsQuery request)
        {
            var query = await _mediator.Send(request);
            return Ok(query);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var response = await _mediator.Send(new GetMedicByIdQuery() { MedicId = id });
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateMedicCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateMedicCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await _mediator.Send(new DeleteMedicCommand() { MedicId = id });
            return Ok(response);
        }
        [HttpPut("ChangeState")]
        public async Task<IActionResult> ChangeState([FromBody] ChangeStateMedicCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
    }
}