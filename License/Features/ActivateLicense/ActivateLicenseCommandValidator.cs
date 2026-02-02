using FluentValidation;

namespace License.Features.ActivateLicense;

public class ActivateLicenseCommandValidator : AbstractValidator<ActivateLicenseCommand>
{
    public ActivateLicenseCommandValidator()
    {
        RuleFor(x => x.LicenseId).NotEmpty().WithMessage("LicenseId is required.");
    }
}
