using Application.Dtos;
using Ardalis.Specification;
using Domain.Common.CQRS;
using Domain.Repositories;
using DomainProduct = Domain.Aggregates.Product.Product;

namespace Application.Product.Queries;

public class GetAllProductsQuery : IQuery<List<ProductDto>> { }

public class GetAllProductsQueryHandler(IRepository<DomainProduct> productRepository)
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

    private sealed class GetAllProductsSpecification : Specification<DomainProduct, ProductDto>
    {
        public GetAllProductsSpecification()
        {
            Query.Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
            });
        }
    }
}
