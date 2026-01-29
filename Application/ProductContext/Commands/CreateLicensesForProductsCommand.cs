using Domain.Aggregates.License;
using Domain.Aggregates.Product;
using Domain.Common.CQRS;
using Domain.Repositories;

namespace Application.ProductContext.Commands;

public class CreateLicensesForProductsCommand : ICommand<List<Guid>>
{
    public List<Guid> ProductIds { get; set; } = [];
}

public class CreateLicenseForProductsCommandHandler(
    IRepository<Product> productRepository,
    IRepository<License> licenseRepository
) : ICommandHandler<CreateLicensesForProductsCommand, List<Guid>>
{
    public async Task<List<Guid>> Handle(
        CreateLicensesForProductsCommand command,
        CancellationToken cancellationToken
    )
    {
        var products = await productRepository.FindAsync(p => command.ProductIds.Contains(p.Id));

        var licenses = products
            .Select(product =>
                License.Create(product.Name, DateTime.UtcNow, DateTime.UtcNow.AddMonths(1))
            )
            .ToList();

        foreach (var license in licenses)
            licenseRepository.Add(license);

        return licenses.Select(l => l.Id).ToList();
    }
}
