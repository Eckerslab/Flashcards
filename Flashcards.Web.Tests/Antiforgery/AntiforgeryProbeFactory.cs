using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Flashcards.Web.Tests.Antiforgery;

/// <summary>
///     Starts the web application in memory with its real configuration and adds the
///     <see cref="AntiforgeryProbeController" /> from the test assembly.
/// </summary>
public class AntiforgeryProbeFactory : WebApplicationFactory<Program>
{
    /// <summary>
    ///     Registers the test assembly as an additional application part, so MVC also discovers the probe controller.
    /// </summary>
    /// <param name="builder">The builder of the web host under test.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
            services.AddControllersWithViews()
                .AddApplicationPart(typeof(AntiforgeryProbeController).Assembly));
    }
}
