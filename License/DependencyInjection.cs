using FluentValidation;
using License.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace License;

public static class DependencyInjection
{
    public static IServiceCollection AddLicenseModule(this IServiceCollection services)
    {
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddMediatR(config =>
            config.RegisterServicesFromAssemblyContaining<LicenseAssemblyMarker>()
        );

        services.AddValidatorsFromAssemblyContaining<LicenseAssemblyMarker>();

        return services;
    }
}
