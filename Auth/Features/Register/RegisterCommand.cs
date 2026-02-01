using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.Register;

public record RegisterCommand(string FirstName, string LastName, string Email, string Password)
    : ICommand<Result<RegisterResponse>>;
