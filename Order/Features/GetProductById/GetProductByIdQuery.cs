using Order.Domain.Aggregates;
using Order.Dtos;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.GetProductById;

public class GetProductByIdQuery : IQuery<ProductDto>
{
    public required Guid ProductId { get; set; }
}

public class GetProductByIdQueryHandler(IRepository<Product> productRepository)
    : IQueryHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(
        GetProductByIdQuery query,
        CancellationToken cancellationToken
    )
    {
        var product = await productRepository.GetByIdAsync(query.ProductId);
        var productDto = new ProductDto
        {
            Id = product!.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
        };

        return productDto;
    }
}
