using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.RequestLicenseRenewal;

public class RequestLicenseRenewalCommand : ICommand<RequestLicenseRenewalResponse>
{
    public Guid LicenseId { get; set; }
}

public class RenewLicenseCommandHandler(IRepository<Domain.Aggregates.License> licenseRepository)
    : ICommandHandler<RequestLicenseRenewalCommand, RequestLicenseRenewalResponse>
{
    public async Task<RequestLicenseRenewalResponse> Handle(
        RequestLicenseRenewalCommand request,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(nameof(Domain.Aggregates.License), request.LicenseId);

        license.RaiseLicenseRenewalRequested();
        await licenseRepository.SaveChangesAsync(cancellationToken);
        return new RequestLicenseRenewalResponse();
    }
}
