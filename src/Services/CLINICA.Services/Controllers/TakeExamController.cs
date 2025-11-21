using CLINICA.Application.UseCases.TakeExam.Command.ChangeStateCommand;
using CLINICA.Application.UseCases.TakeExam.Command.CreateCommand;
using CLINICA.Application.UseCases.TakeExam.Command.UpdateCommand;
using CLINICA.Application.UseCases.TakeExam.Queries.GetAll;
using CLINICA.Application.UseCases.TakeExam.Queries.GetByIdQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CLINICA.Services.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TakeExamController : ControllerBase
{
    private readonly IMediator _mediator;

    public TakeExamController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTakeExamsQuery request)
    {
        var query = await _mediator.Send(request);
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> TakeExamById([FromRoute] int id)
    {
        var response = await _mediator.Send(new GetTakeExamByIdQuery() { TakeExamId = id });
        return Ok(response);
    }
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateTakeExamCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    //   [HasPermission(Permission.EditTakeExam)]
    [HttpPut("Edit")]
    public async Task<IActionResult> EditTakeExam([FromBody] UpdateTakeExamCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    //   [HasPermission(Permission.ChangeStateTakeExam)]
    [HttpPut("ChangeState")]
    public async Task<IActionResult> ChangeStateTakeExam([FromBody] ChangeTakeExamCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

}
