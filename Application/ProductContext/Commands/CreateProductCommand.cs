using Domain.Aggregates.Product;
using Domain.Common.CQRS;
using Domain.Repositories;
using Domain.ValueObjects.Money;

namespace Application.ProductContext.Commands;

public class CreateProductCommand : ICommand<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public required Money Price { get; set; }
}

public class CreateProductCommandHandler(IRepository<Product> productRepository)
    : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken
    )
    {
        var product = Product.Create(command.Name, command.Description, command.Price);

        productRepository.Add(product);

        return product.Id;
    }
}
