using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace License.Features.ActivateLicense;

public class ActivateLicenseCommand : ICommand<ActivateLicenseResponse>
{
    public Guid LicenseId { get; set; }
}

public class ActivateLicenseCommandHandler(IRepository<Domain.Aggregates.License> licenseRepository) : ICommandHandler<ActivateLicenseCommand, ActivateLicenseResponse>
{
    public async Task<ActivateLicenseResponse> Handle(ActivateLicenseCommand request, CancellationToken cancellationToken)
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        license.Activate();

        return new ActivateLicenseResponse(license.Id);
    }
}
