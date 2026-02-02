using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Features.Basket;
using System.Security.Claims;

namespace Order.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketController : ControllerBase
{
    private const string BasketIdClaimType = "basket_id";

    [HttpGet("{basketId}")]
    public async Task<ActionResult> GetBasket([FromRoute] Guid basketId, IMediator mediator)
    {
        var result = await mediator.Send(new GetBasketByIdQuery { BasketId = basketId });
        return Ok(result);
    }

    [HttpGet("current-id")]
    public ActionResult GetCurrentBasketId()
    {
        var claimValue = User.FindFirst(BasketIdClaimType)?.Value;
        if (Guid.TryParse(claimValue, out var basketId))
            return Ok(new { basketId });

        return Ok(new { basketId = Guid.NewGuid() });
    }

    [HttpPost("{basketId}/items")]
    public async Task<ActionResult> AddItem(
        [FromRoute] Guid basketId,
        [FromBody] AddProductToBasketCommand command,
        IMediator mediator
    )
    {
        command.BasketId = basketId;
        var id = await mediator.Send(command);
        return Ok(id);
    }

    [HttpPut("{basketId}/items/{productId}")]
    public async Task<ActionResult> ChangeQuantity(
        [FromRoute] Guid basketId,
        [FromRoute] Guid productId,
        [FromBody] ChangeProductQuantityInBasketCommand command,
        IMediator mediator
    )
    {
        command.BasketId = basketId;
        command.ProductId = productId;
        await mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{basketId}/items/{productId}")]
    public async Task<ActionResult> RemoveItem(
        [FromRoute] Guid basketId,
        [FromRoute] Guid productId,
        IMediator mediator
    )
    {
        await mediator.Send(
            new RemoveProductFromBasketCommand { BasketId = basketId, ProductId = productId }
        );
        return NoContent();
    }
}
