using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.ChangeLastName;

public record ChangeLastNameCommand(Guid UserId, string NewLastName) : ICommand<Result>;
