using FluentValidation;

namespace License.Features.CheckLicenseExpiration;

public class CheckLicenseExpirationCommandValidator
    : AbstractValidator<CheckLicenseExpirationCommand>
{
    public CheckLicenseExpirationCommandValidator()
    {
        RuleFor(x => x.LicenseId).NotEmpty().WithMessage("LicenseId is required.");
    }
}
