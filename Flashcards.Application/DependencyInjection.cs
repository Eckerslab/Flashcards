using Flashcards.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Flashcards.Application;

/// <summary>
///     Provides extension methods to register the application services with the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the application services as scoped services, so that they share the request-scoped repositories.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same service collection, so that further calls can be chained.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<BoxService>();
        services.AddScoped<CardService>();
        services.AddScoped<StudyService>();

        return services;
    }
}
