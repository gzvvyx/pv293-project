using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Features.CreateProduct;
using Order.Features.GetAllProducts;
using Order.Features.GetProductById;

namespace Order.Controllers;

[ApiController]
[Route("api")]
public class ProductController : ControllerBase
{
    [HttpGet("Products")]
    public async Task<ActionResult> GetAllProducts(IMediator mediator)
    {
        var query = new GetAllProductsQuery();
        var products = await mediator.Send(query);
        return Ok(products);
    }

    [HttpGet("Product/{id}")]
    public async Task<ActionResult> GetProductById(IMediator mediator, string id)
    {
        var query = new GetProductByIdQuery { ProductId = Guid.Parse(id) };
        var product = await mediator.Send(query);
        return Ok(product);
    }

    [HttpPost("Product")]
    public async Task<ActionResult> CreateProduct(
        [FromBody]
        CreateProductCommand command,
        IMediator mediator
    )
    {
        var id = await mediator.Send(command);
        return Ok(id);
    }
}
