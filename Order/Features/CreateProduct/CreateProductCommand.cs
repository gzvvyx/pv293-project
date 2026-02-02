using Order.Domain.Aggregates;
using Order.Domain.ValueObjects.Money;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace Order.Features.CreateProduct;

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
        await productRepository.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
