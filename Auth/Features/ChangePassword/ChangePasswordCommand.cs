using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.ChangePassword;

public record ChangePasswordCommand(
    Guid UserId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword
) : ICommand<Result>;
