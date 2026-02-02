using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace License.Features.AssignLicensesToUser;

public class AssignLicensesToUserCommand : ICommand
{
    public Guid UserId { get; set; }
    public List<Guid> LicenseIds { get; set; } = [];
}

public class AssignLicensesToUserCommandHandler(
    IRepository<Domain.Aggregates.License> licenseRepository
) : ICommandHandler<AssignLicensesToUserCommand>
{
    public async Task Handle(
        AssignLicensesToUserCommand command,
        CancellationToken cancellationToken
    )
    {
        var licenses = await licenseRepository.FindAsync(l => command.LicenseIds.Contains(l.Id));

        foreach (var license in licenses)
            license.AssignOwner(command.UserId);

        await licenseRepository.SaveChangesAsync(cancellationToken);
    }
}
