using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Flashcards.Api.CurrentDate;

/// <summary>
///     Provides extension methods to register the current date with the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the system clock and the current date in Europe/Berlin as singleton services,
    /// because neither depends on the current request.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same service collection, so that further calls can be chained.</returns>
    public static IServiceCollection AddCurrentDate(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<ICurrentDate, BerlinCurrentDate>();

        return services;
    }
}
