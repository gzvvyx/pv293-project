using System.Security.Claims;
using Auth.Features.ChangeFirstName;
using Auth.Features.ChangeLastName;
using Auth.Features.ChangePassword;
using Auth.Features.Login;
using Auth.Features.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Core.Domain.Abstractions;

namespace Auth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await _sender.Send(command);

        if (result.HasError(out var error, out var response) && error is not null)
            return MapError(error);

        return Ok(response);
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password
        );
        var result = await _sender.Send(command);

        if (result.HasError(out var error, out var response) && error is not null)
            return MapError(error);

        return CreatedAtAction(nameof(Register), new { id = response?.Id }, response);
    }

    [HttpGet("GetCurrent_UserId")]
    public async Task<IActionResult> GetCurrentUser()
    {
        // Extract ID from JWT ClaimTypes.NameIdentifier
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        return Ok(userId);
    }

    [Authorize]
    [HttpPost("Change_Password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        // Extract ID from JWT ClaimTypes.NameIdentifier
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _sender.Send(
            new ChangePasswordCommand(
                userId,
                request.CurrentPassword,
                request.NewPassword,
                request.ConfirmNewPassword
            )
        );

        return result.HasError(out var error) ? MapError(error) : NoContent();
    }

    [Authorize]
    [HttpPost("Change_FirstName")]
    public async Task<IActionResult> ChangeFirstName([FromBody] ChangeFirstNameRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _sender.Send(new ChangeFirstNameCommand(userId, request.NewFirstName));

        return result.HasError(out var error) ? MapError(error) : NoContent();
    }

    [Authorize]
    [HttpPost("Change_LastName")]
    public async Task<IActionResult> ChangeLastName([FromBody] ChangeLastNameRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _sender.Send(new ChangeLastNameCommand(userId, request.NewLastName));

        return result.HasError(out var error) ? MapError(error) : NoContent();
    }

    private IActionResult MapError(Error error)
    {
        return error.Type switch
        {
            ErrorType.NotFound => NotFound(error),
            ErrorType.Validation => BadRequest(error),
            ErrorType.Unauthorized => Unauthorized(error),
            _ => StatusCode(500, error),
        };
    }
}
