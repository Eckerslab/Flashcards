using Flashcards.Web.ApiClients;
using Flashcards.Web.Tests.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Flashcards.Web.Tests.Pages;

/// <summary>
///     Starts the web application in memory with its real pipeline, but replaces the API clients with a
///     <see cref="FakeBoxApiClient" />, a <see cref="FakeCardApiClient" /> and a <see cref="FakeStudyApiClient" />, so
///     the pages can be rendered without a running API.
/// </summary>
public class WebPagesFactory : WebApplicationFactory<Program>
{
    /// <summary>
    ///     Gets the fake client that the application uses instead of the real box client.
    /// </summary>
    public FakeBoxApiClient BoxApiClient { get; } = new();

    /// <summary>
    ///     Gets the fake client that the application uses instead of the real card client.
    /// </summary>
    public FakeCardApiClient CardApiClient { get; } = new();

    /// <summary>
    ///     Gets the fake client that the application uses instead of the real study client.
    /// </summary>
    public FakeStudyApiClient StudyApiClient { get; } = new();

    /// <summary>
    ///     Replaces the registered API clients with <see cref="BoxApiClient" />, <see cref="CardApiClient" /> and
    ///     <see cref="StudyApiClient" />.
    /// </summary>
    /// <param name="builder">The builder of the web host under test.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IBoxApiClient>(BoxApiClient);
            services.AddSingleton<ICardApiClient>(CardApiClient);
            services.AddSingleton<IStudyApiClient>(StudyApiClient);
        });
    }
}
