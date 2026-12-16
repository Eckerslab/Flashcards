using Microsoft.Extensions.Options;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Provides extension methods to register the API clients with the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    ///     Registers the typed API clients. Their <see cref="HttpClient" /> instances come from
    ///     <see cref="IHttpClientFactory" />, which reuses and renews the underlying connections. The settings are
    ///     validated when the application starts, so a missing or invalid base address stops the start.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <param name="configuration">The configuration that contains the <see cref="FlashcardsApiOptions" />.</param>
    /// <returns>The same service collection, so that further calls can be chained.</returns>
    public static IServiceCollection AddFlashcardsApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<FlashcardsApiOptions>()
            .Bind(configuration.GetSection(FlashcardsApiOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<IBoxApiClient, BoxApiClient>(ConfigureApiClient);
        services.AddHttpClient<ICardApiClient, CardApiClient>(ConfigureApiClient);
        services.AddHttpClient<IStudyApiClient, StudyApiClient>(ConfigureApiClient);

        return services;
    }

    /// <summary>
    ///     Applies the base address and the timeout from the settings to a client of the API.
    /// </summary>
    /// <param name="serviceProvider">The provider to resolve the settings from.</param>
    /// <param name="httpClient">The client to configure.</param>
    private static void ConfigureApiClient(IServiceProvider serviceProvider, HttpClient httpClient)
    {
        FlashcardsApiOptions options = serviceProvider.GetRequiredService<IOptions<FlashcardsApiOptions>>().Value;
        httpClient.BaseAddress = options.BaseAddress;
        httpClient.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
    }
}
