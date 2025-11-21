using CLINICA.Application.Dtos.Exams.Request;
using CLINICA.Application.UseCases.Exam.Commands.ChangeStateCommand;
using CLINICA.Application.UseCases.Exam.Commands.CreateCommand;
using CLINICA.Application.UseCases.Exam.Commands.DeleteCommand;
using CLINICA.Application.UseCases.Exam.Commands.UpdateCommand;
using CLINICA.Application.UseCases.Exam.Queries.GetAllQuery;
using CLINICA.Application.UseCases.Exam.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CLINICA.Services.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamController:ControllerBase
{
    private readonly IMediator _mediator;

    public ExamController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllExamQuery request)
    {
        var query = await _mediator.Send(request);
        return Ok(query);
    }
    
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateExamCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _mediator.Send(new GetExamByIdQuery() { ExamId = id });
        return Ok(response);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id,[FromBody] UpdateExamRequest request)
    {
        var command = new UpdateExamCommand 
        { 
            ExamId = id,
            AnalysisId = request.AnalysisId,
            Name = request.Name
        };
        
        var response = await _mediator.Send(command);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    
    [HttpPatch("{id}/State")] 
    public async Task<IActionResult> ChangeState([FromRoute]int id, [FromBody] ChangeExamStateRequest request )
    {
        var command = new ChangeStateExamCommand { ExamId = id, State = request.State };
        var response = await _mediator.Send(command);
        return Ok(response);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new DeleteExamCommand() { ExamId = id });
        return Ok(response);
    }
}