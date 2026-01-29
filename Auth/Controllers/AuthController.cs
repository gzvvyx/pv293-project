using Auth.Features.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("Login")]
    public async Task<ActionResult> Login(LoginCommand command, IMediator mediator)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }
}
