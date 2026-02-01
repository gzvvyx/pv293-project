using Shared.Core.Domain;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.AssignLicensesToOwner;

public class AssignLicensesToOwnerCommand : ICommand<AssignLicensesToOwnerResponse>
{
    public required List<Guid> LicenseIds { get; set; } = new();
}

public class AssignLicensesToCurrentUserCommandHandler(
    ICurrentUser currentUser,
    IRepository<Domain.Aggregates.License> licenseRepository
) : ICommandHandler<AssignLicensesToOwnerCommand, AssignLicensesToOwnerResponse>
{
    public async Task<AssignLicensesToOwnerResponse> Handle(
        AssignLicensesToOwnerCommand request,
        CancellationToken cancellationToken
    )
    {
        foreach (var licenseId in request.LicenseIds)
        {
            var license = await licenseRepository.GetByIdAsync(licenseId);
            if (license == null)
                throw new EntityNotFoundException(nameof(Domain.Aggregates.License), licenseId);
            license.AssignOwner(currentUser.UserId);
        }

        var response = new AssignLicensesToOwnerResponse(request.LicenseIds);
        return response;
    }
}
