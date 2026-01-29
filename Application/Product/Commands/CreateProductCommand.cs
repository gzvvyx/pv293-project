using Domain.Common.CQRS;
using Domain.Repositories;
using Domain.ValueObjects;
using DomainProduct = Domain.Aggregates.Product.Product;

namespace Application.Product.Commands;

public class CreateProductCommand : ICommand<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Money? Price { get; set; }
}

public class CreateProductCommandHandler(IRepository<DomainProduct> productRepository)
    : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken
    )
    {
        var product = DomainProduct.Create(command.Name, command.Description, command.Price);

        productRepository.Add(product);

        return product.Id;
    }
}
