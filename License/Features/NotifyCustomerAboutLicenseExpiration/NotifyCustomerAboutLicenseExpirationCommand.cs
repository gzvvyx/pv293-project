using Microsoft.Extensions.Logging;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.NotifyCustomerAboutLicenseExpiration;

public class NotifyCustomerAboutLicenseExpirationCommand
    : ICommand<NotifyCustomerAboutLicenseExpirationResponse>
{
    public required Guid CustomerId { get; set; }
    public required Guid LicenseId { get; set; }
}

public class NotifyCustomerAboutLicenseCommandHandler(
    IRepository<Domain.Aggregates.License> licenseRepository,
    ILogger<NotifyCustomerAboutLicenseCommandHandler> logger
)
    : ICommandHandler<
        NotifyCustomerAboutLicenseExpirationCommand,
        NotifyCustomerAboutLicenseExpirationResponse
    >
{
    public async Task<NotifyCustomerAboutLicenseExpirationResponse> Handle(
        NotifyCustomerAboutLicenseExpirationCommand request,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(nameof(Domain.Aggregates.License), request.LicenseId);

        logger.LogInformation(
            "Notifying customer {CustomerId} about license {LicenseId} expiration...",
            request.LicenseId,
            request.CustomerId
        );

        // Simulating email service, that would send notification email to customer.
        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

        logger.LogInformation("Email sent successfully!");

        license.RaiseCustomerNotifiedAboutLicenseExpiration();

        return await Task.FromResult(new NotifyCustomerAboutLicenseExpirationResponse());
    }
}
