using MediatR;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Repositories;

namespace License.Features.CreateLicenses;

public class OrderPaidDomainEventHandler(IRepository<Domain.Aggregates.License> licenseRepository)
    : INotificationHandler<OrderPaid>
{
    public async Task Handle(OrderPaid notification, CancellationToken cancellationToken)
    {
        foreach (var item in notification.Items)
            for (var i = 0; i < item.Quantity; i++)
            {
                var license = Domain.Aggregates.License.Create(
                    null,
                    item.ProductId,
                    item.ProductName,
                    DateTime.UtcNow,
                    DateTime.UtcNow.AddYears(1)
                );

                if (notification.CustomerId.HasValue)
                    license.AssignOwner(notification.CustomerId.Value);

                licenseRepository.Add(license);
            }

        await licenseRepository.SaveChangesAsync(cancellationToken);
    }
}
