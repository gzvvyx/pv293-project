using FluentValidation;

namespace License.Features.AssignLicensesToOwner;

public class AssignLicensesToOwnerCommandValidator : AbstractValidator<AssignLicensesToOwnerCommand>
{
    public AssignLicensesToOwnerCommandValidator()
    {
        RuleFor(x => x.LicenseIds)
            .NotNull()
            .WithMessage("LicenseIds cannot be null.")
            .NotEmpty()
            .WithMessage("At least one LicenseId must be provided.");

        RuleForEach(x => x.LicenseIds).NotEmpty().WithMessage("LicenseId cannot be empty.");
    }
}
