using Shared.Core.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.Login;

public record LoginCommand(string Email, string Password) : ICommand<Result<LoginResponse>>;
