using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.Features.Orders;

namespace Order.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    [HttpGet("{orderId}")]
    public async Task<ActionResult> GetOrder([FromRoute] Guid orderId, IMediator mediator)
    {
        var result = await mediator.Send(new GetOrderByIdQuery { OrderId = orderId });
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult> PlaceOrder(
        [FromBody] PlaceOrderCommand command,
        IMediator mediator
    )
    {
        // Set CustomerId from the authenticated user if not provided
        if (command.CustomerId == null)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdClaim, out var userId))
            {
                command.CustomerId = userId;
            }
        }

        var orderId = await mediator.Send(command);
        return Ok(orderId);
    }

    [HttpPost("{orderId}/mark-paid")]
    public async Task<ActionResult> MarkPaid([FromRoute] Guid orderId, IMediator mediator)
    {
        await mediator.Send(new MarkOrderAsPaidCommand { OrderId = orderId });
        return NoContent();
    }
}
