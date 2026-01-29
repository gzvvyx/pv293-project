using Application.Dtos;
using Ardalis.Specification;
using Domain.Aggregates.Product;
using Domain.Common.CQRS;
using Domain.Repositories;

namespace Application.ProductContext.Queries;

public class GetAllProductsQuery : IQuery<List<ProductDto>> { }

public class GetAllProductsQueryHandler(IRepository<Product> productRepository)
    : IQueryHandler<GetAllProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(
        GetAllProductsQuery query,
        CancellationToken cancellationToken
    )
    {
        var specification = new GetAllProductsSpecification();
        var products = await productRepository.ListAsync(specification, cancellationToken);

        return products.ToList();
    }

    private sealed class GetAllProductsSpecification : Specification<Product, ProductDto>
    {
        public GetAllProductsSpecification()
        {
            Query
                .AsNoTracking()
                .Select(product => new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                });
        }
    }
}
