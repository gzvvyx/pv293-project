using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Auth;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        services.AddMediatR(config =>
            config.RegisterServicesFromAssemblyContaining<AuthAssemblyMarker>()
        );
        services.AddValidatorsFromAssemblyContaining<AuthAssemblyMarker>();

        return services;
    }
}
