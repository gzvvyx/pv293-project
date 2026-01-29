using Shared.Core.Domain.CQRS;

namespace Order.Features.AssignLicensesToUser;

public class AssignLicensesToUserCommand : ICommand
{
    public Guid UserId { get; set; }
    public List<Guid> LicenseIds { get; set; } = [];
}

public class AssignLicensesToUserCommandHandler : ICommandHandler<AssignLicensesToUserCommand>
{
    public async Task Handle(
        AssignLicensesToUserCommand command,
        CancellationToken cancellationToken
    )
    {
    }
}
