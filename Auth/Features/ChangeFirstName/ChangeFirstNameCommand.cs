using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.ChangeFirstName;

public record ChangeFirstNameCommand(Guid UserId, string NewFirstName) : ICommand<Result>;
