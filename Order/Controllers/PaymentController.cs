using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Features.Payments;

namespace Order.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    [HttpPost("{orderId}/request")]
    public async Task<ActionResult> RequestPayment([FromRoute] Guid orderId, IMediator mediator)
    {
        var session = await mediator.Send(new RequestPaymentCommand { OrderId = orderId });
        return Ok(session);
    }

    [HttpPost("webhook")]
    public async Task<ActionResult> Webhook(
        [FromBody] PaymentWebhookCommand command,
        IMediator mediator
    )
    {
        await mediator.Send(command);
        return NoContent();
    }
}
