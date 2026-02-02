using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.DeactivateLicense;

public class DeactivateLicenseCommand : ICommand<DeactivateLicenseResponse>
{
    public required Guid LicenseId { get; set; }
}

public class DeactivateLicenseCommandHandler(
    IRepository<Domain.Aggregates.License> licenseRepository
) : ICommandHandler<DeactivateLicenseCommand, DeactivateLicenseResponse>
{
    public async Task<DeactivateLicenseResponse> Handle(
        DeactivateLicenseCommand request,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(nameof(Domain.Aggregates.License), request.LicenseId);
        license.Deactivate();
        await licenseRepository.SaveChangesAsync(cancellationToken);

        var response = new DeactivateLicenseResponse(request.LicenseId);
        return response;
    }
}
