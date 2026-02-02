using Auth.Domain.Aggregates;
using Microsoft.AspNetCore.Identity;
using Shared.Core.Domain.Abstractions;
using Shared.Core.Domain.CQRS;

namespace Auth.Features.ChangePassword;

public class ChangePasswordHandler(UserManager<ApplicationUser> userManager)
    : ICommandHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());

        if (user is null)
            return Result.Failure(Error.NotFound("User not found."));

        // Identity handles the hashing and verification of the current password
        var result = await userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword
        );

        if (!result.Succeeded)
        {
            var msg = result.Errors.FirstOrDefault()?.Description ?? "Change password failed.";
            return Result.Failure(Error.Validation(msg));
        }

        return Result.Success();
    }
}
