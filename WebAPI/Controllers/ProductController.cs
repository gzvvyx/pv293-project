using Application.ProductContext.Commands;
using Application.ProductContext.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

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

    [HttpPost("Product/CreateLicensesForProducts")]
    public async Task<ActionResult> CreateProduct(
        [FromBody]
        CreateLicensesForProductsCommand command,
        IMediator mediator
    )
    {
        var licenseIds = await mediator.Send(command);
        return Ok(licenseIds);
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
