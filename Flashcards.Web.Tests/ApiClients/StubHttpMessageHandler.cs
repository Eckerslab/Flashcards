using System.Net;
using System.Text;

namespace Flashcards.Web.Tests.ApiClients;

/// <summary>
///     Answers every request with a fixed response and remembers the request, so API clients can be tested without a
///     network or a running API.
/// </summary>
/// <param name="statusCode">The status code of the response.</param>
/// <param name="json">The JSON body of the response, or <c>null</c> for a response without body.</param>
/// <param name="contentType">The media type of the JSON body.</param>
public class StubHttpMessageHandler(HttpStatusCode statusCode, string? json = null,
    string contentType = "application/json") : HttpMessageHandler
{
    /// <summary>
    ///     Gets the last request the handler received, or <c>null</c> if it received none.
    /// </summary>
    public HttpRequestMessage? LastRequest { get; private set; }

    /// <summary>
    ///     Gets the body of the last request, or <c>null</c> if it had none. It is read while the request is handled,
    ///     because the client disposes the request content afterwards.
    /// </summary>
    public string? LastRequestBody { get; private set; }

    /// <summary>
    ///     Creates a client that sends its requests to this handler, with the base address the API uses locally.
    /// </summary>
    /// <returns>A client that uses this handler.</returns>
    public HttpClient CreateClient()
    {
        return new HttpClient(this) { BaseAddress = new Uri("https://localhost:7239/") };
    }

    /// <summary>
    ///     Remembers the request and returns the configured response.
    /// </summary>
    /// <param name="request">The request sent by the client.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The configured response.</returns>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        LastRequest = request;
        LastRequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

        HttpResponseMessage response = new(statusCode) { RequestMessage = request };
        if (json is not null)
            response.Content = new StringContent(json, Encoding.UTF8, contentType);

        return response;
    }
}
