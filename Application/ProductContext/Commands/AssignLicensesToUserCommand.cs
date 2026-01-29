using Domain.Aggregates.License;
using Domain.Common.CQRS;
using Domain.Repositories;

namespace Application.ProductContext.Commands;

public class AssignLicensesToUserCommand : ICommand
{
    public Guid UserId { get; set; }
    public List<Guid> LicenseIds { get; set; } = [];
}

public class AssignLicensesToUserCommandHandler(IRepository<License> licenseRepository)
    : ICommandHandler<AssignLicensesToUserCommand>
{
    public async Task Handle(
        AssignLicensesToUserCommand command,
        CancellationToken cancellationToken
    )
    {
        var licenses = await licenseRepository.FindAsync(l => command.LicenseIds.Contains(l.Id));

        foreach (var license in licenses)
            license.AssignOwner(command.UserId);

        // TODO: Implement license assignment logic
        // - Validate user exists
        // - Validate licenses are available (not already assigned)
        // - Assign licenses to user
    }
}
