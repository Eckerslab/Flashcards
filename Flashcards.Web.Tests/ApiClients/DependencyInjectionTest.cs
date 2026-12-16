using Flashcards.Web.ApiClients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Flashcards.Web.Tests.ApiClients;

/// <summary>
///     Contains unit tests for <see cref="DependencyInjection.AddFlashcardsApi" />: the clients get their settings
///     from the configuration, and invalid settings are rejected.
/// </summary>
public class DependencyInjectionTest
{
    /// <summary>
    ///     Verifies that the client of the box endpoints gets the base address and the timeout from the configuration.
    /// </summary>
    [Fact]
    public void AddFlashcardsApi_WithValidSettings_ConfiguresClientFromConfiguration()
    {
        using ServiceProvider provider = BuildProvider("https://api.example.test/", "12");
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        HttpClient client = factory.CreateClient(nameof(IBoxApiClient));

        Assert.Equal(new Uri("https://api.example.test/"), client.BaseAddress);
        Assert.Equal(TimeSpan.FromSeconds(12), client.Timeout);
        Assert.NotNull(provider.GetRequiredService<IBoxApiClient>());
    }

    /// <summary>
    ///     Verifies that the client of the card endpoints gets the base address and the timeout from the
    ///     configuration.
    /// </summary>
    [Fact]
    public void AddFlashcardsApi_WithValidSettings_ConfiguresCardClientFromConfiguration()
    {
        using ServiceProvider provider = BuildProvider("https://api.example.test/", "12");
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        HttpClient client = factory.CreateClient(nameof(ICardApiClient));

        Assert.Equal(new Uri("https://api.example.test/"), client.BaseAddress);
        Assert.Equal(TimeSpan.FromSeconds(12), client.Timeout);
        Assert.NotNull(provider.GetRequiredService<ICardApiClient>());
    }

    /// <summary>
    ///     Verifies that the client of the study endpoints gets the base address and the timeout from the
    ///     configuration.
    /// </summary>
    [Fact]
    public void AddFlashcardsApi_WithValidSettings_ConfiguresStudyClientFromConfiguration()
    {
        using ServiceProvider provider = BuildProvider("https://api.example.test/", "12");
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        HttpClient client = factory.CreateClient(nameof(IStudyApiClient));

        Assert.Equal(new Uri("https://api.example.test/"), client.BaseAddress);
        Assert.Equal(TimeSpan.FromSeconds(12), client.Timeout);
        Assert.NotNull(provider.GetRequiredService<IStudyApiClient>());
    }

    /// <summary>
    ///     Verifies that invalid settings are rejected when they are read, which happens on start because of
    ///     <c>ValidateOnStart</c>.
    /// </summary>
    /// <param name="baseAddress">The configured base address, or <c>null</c> if it is missing.</param>
    /// <param name="timeoutSeconds">The configured timeout in seconds.</param>
    [Theory]
    [InlineData(null, "30")]
    [InlineData("https://api.example.test/api", "30")]
    [InlineData("https://api.example.test/", "0")]
    public void AddFlashcardsApi_WithInvalidSettings_ThrowsOptionsValidationException(string? baseAddress,
        string timeoutSeconds)
    {
        using ServiceProvider provider = BuildProvider(baseAddress, timeoutSeconds);

        Assert.Throws<OptionsValidationException>(() =>
            provider.GetRequiredService<IOptions<FlashcardsApiOptions>>().Value);
    }

    /// <summary>
    ///     Builds a service provider with the API clients and the given settings.
    /// </summary>
    /// <param name="baseAddress">The configured base address, or <c>null</c> to leave it out.</param>
    /// <param name="timeoutSeconds">The configured timeout in seconds.</param>
    /// <returns>The service provider.</returns>
    private static ServiceProvider BuildProvider(string? baseAddress, string timeoutSeconds)
    {
        Dictionary<string, string?> settings = new()
        {
            [$"{FlashcardsApiOptions.SectionName}:{nameof(FlashcardsApiOptions.TimeoutSeconds)}"] = timeoutSeconds
        };
        if (baseAddress is not null)
            settings[$"{FlashcardsApiOptions.SectionName}:{nameof(FlashcardsApiOptions.BaseAddress)}"] = baseAddress;

        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        ServiceCollection services = new();
        services.AddFlashcardsApi(configuration);
        return services.BuildServiceProvider();
    }
}
