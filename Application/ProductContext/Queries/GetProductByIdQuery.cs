using Application.Dtos;
using Domain.Aggregates.Product;
using Domain.Common.CQRS;
using Domain.Repositories;

namespace Application.ProductContext.Queries;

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
