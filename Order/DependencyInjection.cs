using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Order;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderModule(this IServiceCollection services)
    {
        services.AddMediatR(config =>
            config.RegisterServicesFromAssemblyContaining<OrderAssemblyMarker>()
        );

        services.AddValidatorsFromAssemblyContaining<OrderAssemblyMarker>();

        return services;
    }
}
