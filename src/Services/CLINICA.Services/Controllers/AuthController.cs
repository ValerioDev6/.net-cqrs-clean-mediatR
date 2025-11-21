
using MediatR;

namespace CLINICA.Services.Controllers;

public class AuthController
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    
}
