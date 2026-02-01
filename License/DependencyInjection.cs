using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace License;

public static class DependencyInjection
{
    public static IServiceCollection AddLicenseModule(this IServiceCollection services)
    {
        services.AddMediatR(config =>
            config.RegisterServicesFromAssemblyContaining<LicenseAssemblyMarker>()
        );

        services.AddValidatorsFromAssemblyContaining<LicenseAssemblyMarker>();

        return services;
    }
}
