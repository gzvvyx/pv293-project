using License.Domain.Enums;
using License.Features.GenerateKey;
using MediatR;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Repositories;

namespace License.Features.DomainEventHandlers;

public class LicenseAssignedToOwnerHandler(IMediator mediator, IRepository<Domain.Aggregates.License> licenseRepository)
    : IDomainEventHandler<LicenseAssignedToOwner>
{
    public async Task Handle(LicenseAssignedToOwner notification, CancellationToken cancellationToken)
    {
        var license = await licenseRepository.GetByIdAsync(notification.LicenseId);

        if (license.LicenseType == LicenseType.Internal)
        {
            await mediator.Send(new GenerateKeyCommand(), cancellationToken);
        }
        else
        {
            Console.WriteLine("calling external service");
        }
    }
}
