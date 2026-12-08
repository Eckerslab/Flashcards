namespace Flashcards.Api.ErrorHandling;

/// <summary>
///     Provides extension methods to register the uniform error responses of the API.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    ///     Registers the services that answer every error with <see cref="Microsoft.AspNetCore.Mvc.ProblemDetails" />:
    ///     the problem details service and the <see cref="GlobalExceptionHandler" /> for unexpected exceptions.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same service collection, so that further calls can be chained.</returns>
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }
}
