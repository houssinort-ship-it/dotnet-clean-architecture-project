using ApplicationLayer.Abstractions;
using ApplicationLayer.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer;

/// <summary>
/// Composition root for the application layer.
/// Keeps the presentation layer free of concrete use-case types.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
