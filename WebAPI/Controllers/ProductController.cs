using Application.Product.Commands;
using Application.Product.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetAllProducts(IMediator mediator)
    {
        var query = new GetAllProductsQuery();
        var products = await mediator.Send(query);
        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult> CreateProduct(
        [FromBody] CreateProductCommand command,
        IMediator mediator
    )
    {
        var id = await mediator.Send(command);
        return Ok(id);
    }
}
