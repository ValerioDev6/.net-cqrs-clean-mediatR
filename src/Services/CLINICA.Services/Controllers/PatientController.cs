using CLINICA.Application.Dtos.Patient.Request;
using CLINICA.Application.UseCases.patient.Command.ChangeStateCommand;
using CLINICA.Application.UseCases.patient.Command.CreateCommand;
using CLINICA.Application.UseCases.patient.Command.DeleteCommand;
using CLINICA.Application.UseCases.patient.Command.UpdateCommand;
using CLINICA.Application.UseCases.patient.Queries.GetAll;
using CLINICA.Application.UseCases.patient.Queries.GetById;
using CLINICA.Infrastructure.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CLINICA.Services.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HasPermission(Permission.VerPacientes)]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllPatientsQuery request)
    {
        var query = await _mediator.Send(request);
        return Ok(query);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreatePatientCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdatePatientRequest request
    )
    {
        var command = new UpdatePatientCommand
        {
            PatientId = id,
            Names = request.Names,
            LastName = request.LastName,
            MotherMaidenName = request.MotherMaidenName,
            Phone = request.Phone,
            DocumentTypeId = request.DocumentTypeId,
            DocumentNumber = request.DocumentNumber,
            TypeAgeId = request.TypeAgeId,
            Age = request.Age,
            GenderId = request.GenderId,
        };

        var response = await _mediator.Send(command);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var response = await _mediator.Send(new GetPatientByIdQuery() { PatientId = id });
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var response = await _mediator.Send(new DeletePatientCommand() { PatientId = id });
        return Ok(response);
    }

    [HttpPut("ChangeState")]
    public async Task<IActionResult> ChangeState([FromBody] ChangeStatePatientCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }
}
