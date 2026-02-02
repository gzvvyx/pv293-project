using Shared.Core.Domain.CQRS;

namespace License.Features.RenewLicense;

public class RenewLicenseCommand : ICommand<RenewLicenseResponse> { }

public class RenewLicenseCommandHandler : ICommandHandler<RenewLicenseCommand, RenewLicenseResponse>
{
    public Task<RenewLicenseResponse> Handle(
        RenewLicenseCommand request,
        CancellationToken cancellationToken
    )
    {
        // Implementation logic to renew the license goes here.
        throw new NotImplementedException();
    }
}
