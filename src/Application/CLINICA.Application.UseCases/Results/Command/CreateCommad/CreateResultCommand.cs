
using CLINICA.Application.UseCases.Common.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CLINICA.Application.UseCases.Results.Command.CreateCommad;

public class CreateResultCommand : IRequest<BaseResponse<bool>>
{
    public int TakeExamId { get; set; }
    public IEnumerable<CreateResultDetailCommand> ResultDetails { get; set; } = null!;

}

public class CreateResultDetailCommand
{
    public IFormFile? ResultFile { get; set; }
    public int TakeExamDetailId { get; set; }

}

