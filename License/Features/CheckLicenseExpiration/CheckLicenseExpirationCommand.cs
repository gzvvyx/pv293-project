using License.Features.DeactivateLicense;
using License.Features.NotifyCustomerAboutLicenseExpiration;
using MediatR;
using Shared.Core.Domain;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.CheckLicenseExpiration;

public class CheckLicenseExpirationCommand : ICommand<CheckLicenseExpirationResponse>
{
    public required Guid LicenseId { get; set; }
}

public class ExpireLicenseCommandHandler(
    IMediator mediator,
    IRepository<Domain.Aggregates.License> licenseRepository,
    ICurrentUser currentUser
) : ICommandHandler<CheckLicenseExpirationCommand, CheckLicenseExpirationResponse>
{
    public async Task<CheckLicenseExpirationResponse> Handle(
        CheckLicenseExpirationCommand request,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(nameof(Domain.Aggregates.License), request.LicenseId);
        var isExpired = license.IsExpired();
        if (isExpired)
        {
            await mediator.Send(
                new DeactivateLicenseCommand { LicenseId = request.LicenseId },
                cancellationToken
            );
            await mediator.Send(
                new NotifyCustomerAboutLicenseExpirationCommand
                {
                    LicenseId = request.LicenseId,
                    CustomerId = currentUser.UserId,
                },
                cancellationToken
            );
        }

        return new CheckLicenseExpirationResponse(isExpired);
    }
}
