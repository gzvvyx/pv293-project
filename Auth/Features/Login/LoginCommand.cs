using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.Login;

public static class LoginConstants
{
    public const string BasketIdClaimType = "basket_id";
}

public record LoginCommand(string Email, string Password) : ICommand<Result<LoginResponse>>;
