using System.Reflection;
using Flashcards.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Flashcards.Web.Tests.Conventions;

/// <summary>
///     Contains a convention test for the controllers of the web application. An action without an HTTP method
///     attribute accepts every method, including GET, and GET requests are never checked for an antiforgery token.
///     Requiring an explicit method keeps changing actions from being reachable by a simple link.
/// </summary>
public class HttpMethodConventionTest
{
    /// <summary>
    ///     Verifies that every action of every controller in the web application declares its HTTP methods.
    /// </summary>
    [Fact]
    public void EveryAction_DeclaresHttpMethod()
    {
        IEnumerable<MethodInfo> actions = typeof(HomeController).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(Controller).IsAssignableFrom(type))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(method => !method.IsSpecialName && method.GetCustomAttribute<NonActionAttribute>() is null);

        List<string> actionsWithoutHttpMethod = actions
            .Where(method => !method.GetCustomAttributes().OfType<IActionHttpMethodProvider>().Any())
            .Select(method => $"{method.DeclaringType?.Name}.{method.Name}")
            .ToList();

        Assert.Empty(actionsWithoutHttpMethod);
    }
}
