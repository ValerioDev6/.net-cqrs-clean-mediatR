using CLINICA.Application.UseCases.Results.Command.CreateCommad;
using CLINICA.Application.UseCases.Results.Command.UpdateCommand;
using CLINICA.Application.UseCases.Results.Queries.GetAllQuery;
using CLINICA.Application.UseCases.Results.Queries.GetByIdQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CLINICA.Services.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResultController : ControllerBase
{
    private readonly IMediator _mediator;

    public ResultController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllResultQuery request)
    {
        var query = await _mediator.Send(request);
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ResultById([FromRoute] int id)
    {
        var response = await _mediator.Send(new GetResultByIdQuery() { ResultId = id });
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> RegisterResult([FromForm] CreateResultCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPut("Edit")]
    public async Task<IActionResult> EditResult([FromForm] UpdateResultCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }
}
