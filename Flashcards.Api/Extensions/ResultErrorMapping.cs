using Flashcards.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Api.Extensions;

/// <summary>
///     Maps the errors of application results to <see cref="ProblemDetails" /> responses. This is the only place
///     that decides which status code and title an error gets, so a new <see cref="ResultError" /> only changes
///     this class.
/// </summary>
public static class ResultErrorMapping
{
    /// <summary>
    ///     Creates the problem details response for an application error.
    /// </summary>
    /// <param name="controller">The controller that answers the request.</param>
    /// <param name="error">The reason why the operation did not succeed.</param>
    /// <returns>
    ///     404 for <see cref="ResultError.NotFound" /> and 409 for <see cref="ResultError.NotDue" />, each as
    ///     problem details.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown for <see cref="ResultError.None" /> or an unknown error, because a successful result has no
    ///     error response.
    /// </exception>
    public static ObjectResult ToProblem(this ControllerBase controller, ResultError error)
    {
        return error switch
        {
            ResultError.NotFound => controller.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "The resource was not found.",
                detail: "The requested resource does not exist or belongs to another user."),
            ResultError.NotDue => controller.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "The card is not due yet.",
                detail: "Only cards that are due today or overdue can be answered."),
            _ => throw new InvalidOperationException($"The result error {error} has no problem response.")
        };
    }
}
