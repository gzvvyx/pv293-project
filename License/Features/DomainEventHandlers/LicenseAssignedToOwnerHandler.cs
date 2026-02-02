using License.Domain.Enums;
using License.Features.GenerateKey;
using License.Features.ObtainKey;
using MediatR;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.DomainEvents;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.DomainEventHandlers;

public class LicenseAssignedToOwnerHandler(
    IMediator mediator,
    IRepository<Domain.Aggregates.License> licenseRepository
) : IDomainEventHandler<LicenseAssignedToOwner>
{
    public async Task Handle(
        LicenseAssignedToOwner notification,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(notification.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(
                nameof(Domain.Aggregates.License),
                notification.LicenseId
            );

        if (license.LicenseType == LicenseType.Internal)
            await mediator.Send(
                new GenerateKeyCommand { LicenseId = notification.LicenseId },
                cancellationToken
            );
        else
            await mediator.Send(
                new ObtainKeyCommand { LicenseId = notification.LicenseId },
                cancellationToken
            );
    }
}
