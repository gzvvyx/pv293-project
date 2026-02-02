using FluentValidation;

namespace License.Features.NotifyCustomerAboutLicenseExpiration;

public class NotifyCustomerAboutLicenseExpirationCommandValidator
    : AbstractValidator<NotifyCustomerAboutLicenseExpirationCommand>
{
    public NotifyCustomerAboutLicenseExpirationCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");

        RuleFor(x => x.LicenseId).NotEmpty().WithMessage("LicenseId is required.");
    }
}
