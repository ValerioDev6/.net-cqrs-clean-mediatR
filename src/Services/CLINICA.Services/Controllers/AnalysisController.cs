using CLINICA.Application.UseCases.Analysis.Commands;
using CLINICA.Application.UseCases.Analysis.Commands.ChangeStateCommand;
using CLINICA.Application.UseCases.Analysis.Commands.CreateCommand;
using CLINICA.Application.UseCases.Analysis.Commands.UpdateCommand;
using CLINICA.Application.UseCases.Analysis.Queries.GetAllQuery;
using CLINICA.Application.UseCases.Analysis.Queries.GetByIdQuery;
using CLINICA.Infrastructure.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CLINICA.Services.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AnalysisController : ControllerBase
{
    private readonly IMediator _mediator;

    public AnalysisController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllAnalysisQuery query)
    {
        var response = await _mediator.Send(query);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _mediator.Send(new GetAnalysisByIdQuery() { AnalysisId = id });
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateAnalysisCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateAnalysisCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new DeletedAnalysisCommand() { AnalysisId = id });
        return Ok(response);
    }

    [HttpPut("ChangeState")]
    public async Task<IActionResult> ChangeState([FromBody] ChangeStateAnalysisCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }
}
