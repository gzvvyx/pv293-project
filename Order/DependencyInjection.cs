using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Order.Infrastructure.Payments;

namespace Order;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderModule(this IServiceCollection services)
    {
        services.AddMediatR(config =>
            config.RegisterServicesFromAssemblyContaining<OrderAssemblyMarker>()
        );

        services.AddValidatorsFromAssemblyContaining<OrderAssemblyMarker>();
        services.AddSingleton<IPaymentGateway, InMemoryPaymentGateway>();

        return services;
    }
}
