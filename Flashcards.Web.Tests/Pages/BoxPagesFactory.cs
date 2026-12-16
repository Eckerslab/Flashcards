using Flashcards.Web.ApiClients;
using Flashcards.Web.Tests.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Flashcards.Web.Tests.Pages;

/// <summary>
///     Starts the web application in memory with its real pipeline, but replaces the box client with a
///     <see cref="FakeBoxApiClient" />, so the pages can be rendered without a running API.
/// </summary>
public class BoxPagesFactory : WebApplicationFactory<Program>
{
    /// <summary>
    ///     Gets the fake client that the application uses instead of the real box client.
    /// </summary>
    public FakeBoxApiClient BoxApiClient { get; } = new();

    /// <summary>
    ///     Replaces the registered box client with <see cref="BoxApiClient" />.
    /// </summary>
    /// <param name="builder">The builder of the web host under test.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services => services.AddSingleton<IBoxApiClient>(BoxApiClient));
    }
}
