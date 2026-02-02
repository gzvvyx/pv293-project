using FluentValidation;

namespace License.Features.DeactivateLicense;

public class DeactivateLicenseCommandValidator : AbstractValidator<DeactivateLicenseCommand>
{
    public DeactivateLicenseCommandValidator()
    {
        RuleFor(x => x.LicenseId).NotEmpty().WithMessage("LicenseId is required.");
    }
}
