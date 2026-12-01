namespace Flashcards.Api.CurrentUser;

/// <summary>
///     Provides extension methods to register the current user with the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    ///     The configuration key of the fixed user id used in the Development environment.
    /// </summary>
    private const string DevelopmentUserIdKey = "Development:UserId";

    /// <summary>
    /// Registers the current user as a scoped service. Until authentication is set up, the user id
    /// comes from the configuration and the API only starts in the Development environment.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <param name="configuration">The configuration that contains the development user id.</param>
    /// <param name="environment">The environment the API runs in.</param>
    /// <returns>The same service collection, so that further calls can be chained.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the environment is not Development, or the development user id is missing or not a valid GUID.
    /// </exception>
    public static IServiceCollection AddCurrentUser(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
            throw new InvalidOperationException(
                $"Authentication is not configured yet. The API can only run in the Development environment (current: '{environment.EnvironmentName}').");

        string? configuredUserId = configuration[DevelopmentUserIdKey];
        if (!Guid.TryParse(configuredUserId, out Guid userId))
            throw new InvalidOperationException(
                $"'{DevelopmentUserIdKey}' in appsettings.Development.json must be a valid GUID.");

        string normalizedUserId = userId.ToString();
        services.AddScoped<ICurrentUser>(_ => new DevelopmentCurrentUser(normalizedUserId));

        return services;
    }
}
