using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;
using Flashcards.Web.Controllers;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Contains unit tests for <see cref="LearnController" />. Fake clients play the API, so the tests check how the
///     controller turns the results of the API into views, redirects and error responses.
/// </summary>
public class LearnControllerTest
{
    /// <summary>
    ///     The identifier of the box used in the tests.
    /// </summary>
    private static readonly Guid BoxId = Guid.Parse("4f6c1f9e-3a0b-4c55-9d1e-2b7a8c9d0e1f");

    /// <summary>
    ///     The first due card of the box.
    /// </summary>
    private static readonly CardDto First = CreateCard("hola", "hallo");

    /// <summary>
    ///     The second due card of the box.
    /// </summary>
    private static readonly CardDto Second = CreateCard("adiós", "tschüss");

    /// <summary>
    ///     The fake box client used by the controller under test.
    /// </summary>
    private readonly FakeBoxApiClient boxApiClient = new();

    /// <summary>
    ///     The fake study client used by the controller under test.
    /// </summary>
    private readonly FakeStudyApiClient studyApiClient = new();

    /// <summary>
    ///     Verifies that the study page of an unknown or foreign box answers with 404 without asking for due cards.
    /// </summary>
    [Fact]
    public async Task Index_WithUnknownBox_ReturnsNotFoundWithoutLoadingDueCards()
    {
        LearnController controller = CreateController();

        IActionResult result = await controller.Index(BoxId, null, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(0, studyApiClient.GetDueCardsCallCount);
    }

    /// <summary>
    ///     Verifies that the page shows the completion view, that is no card, if no card is due.
    /// </summary>
    [Fact]
    public async Task Index_WithoutDueCards_ShowsNoCard()
    {
        ArrangeBox();
        LearnController controller = CreateController();

        IActionResult result = await controller.Index(BoxId, null, CancellationToken.None);

        LearnViewModel learn = AssertViewModel<LearnViewModel>(result);
        Assert.Equal("Spanish", learn.BoxName);
        Assert.Null(learn.Card);
        Assert.Equal(0, learn.DueCount);
    }

    /// <summary>
    ///     Verifies that a session starts with the first due card and shows the number of due cards and the feedback
    ///     on the previous answer.
    /// </summary>
    [Fact]
    public async Task Index_WithDueCards_ShowsFirstCardCountAndMessage()
    {
        ArrangeBox();
        studyApiClient.DueCardsResult = ApiResult<IReadOnlyList<CardDto>>.Success([First, Second]);
        LearnController controller = CreateController(new Dictionary<string, object>
        {
            [LearnController.StatusMessageKey] = LearnController.WrongAnswerMessage
        });

        IActionResult result = await controller.Index(BoxId, null, CancellationToken.None);

        LearnViewModel learn = AssertViewModel<LearnViewModel>(result);
        Assert.Equal(BoxId, learn.BoxId);
        Assert.NotNull(learn.Card);
        Assert.Equal(First.Id, learn.Card.Id);
        Assert.Equal("hola", learn.Card.Question);
        Assert.Equal("hallo", learn.Card.Answer);
        Assert.Equal(2, learn.DueCount);
        Assert.Equal(LearnController.WrongAnswerMessage, learn.StatusMessage);
    }

    /// <summary>
    ///     Verifies that the card after the card answered last is shown, so a wrongly answered card does not come
    ///     back immediately.
    /// </summary>
    [Fact]
    public async Task Index_WithPreviousCard_ShowsFollowingCard()
    {
        ArrangeBox();
        studyApiClient.DueCardsResult = ApiResult<IReadOnlyList<CardDto>>.Success([First, Second]);
        LearnController controller = CreateController();

        IActionResult result = await controller.Index(BoxId, First.Id, CancellationToken.None);

        LearnViewModel learn = AssertViewModel<LearnViewModel>(result);
        Assert.Equal(Second.Id, learn.Card?.Id);
    }

    /// <summary>
    ///     Verifies that a correct answer is sent to the API and redirects back to the study page with the answered
    ///     card and the next due date as feedback.
    /// </summary>
    [Fact]
    public async Task Answer_Correct_RecordsAnswerAndRedirectsWithNextDueDate()
    {
        studyApiClient.AnswerResult = ApiResult<CardDto>.Success(new CardDto
        {
            Id = First.Id,
            BoxId = BoxId,
            DueDate = new DateOnly(2026, 12, 17)
        });
        LearnController controller = CreateController();

        IActionResult result = await controller.Answer(BoxId, CreateForm(First.Id, true), CancellationToken.None);

        AssertRedirectToLearn(result, First.Id);
        Assert.Equal(First.Id, studyApiClient.LastCardId);
        Assert.True(studyApiClient.LastIsCorrect);
        Assert.Equal("Gewusst. Nächste Wiederholung am 17.12.2026.",
            controller.TempData[LearnController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that a wrong answer is sent to the API and announces that the card comes back today.
    /// </summary>
    [Fact]
    public async Task Answer_Wrong_RecordsAnswerAndAnnouncesRepetition()
    {
        studyApiClient.AnswerResult = ApiResult<CardDto>.Success(First);
        LearnController controller = CreateController();

        IActionResult result = await controller.Answer(BoxId, CreateForm(First.Id, false), CancellationToken.None);

        AssertRedirectToLearn(result, First.Id);
        Assert.False(studyApiClient.LastIsCorrect);
        Assert.Equal(LearnController.WrongAnswerMessage, controller.TempData[LearnController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that an answer to a card that is no longer due, for example after a double click, leads back to
    ///     the study page with a hint instead of an error.
    /// </summary>
    [Fact]
    public async Task Answer_WithCardNotDue_RedirectsWithHint()
    {
        studyApiClient.AnswerResult = ApiResult<CardDto>.Conflict();
        LearnController controller = CreateController();

        IActionResult result = await controller.Answer(BoxId, CreateForm(First.Id, true), CancellationToken.None);

        AssertRedirectToLearn(result, First.Id);
        Assert.Equal(LearnController.NotDueMessage, controller.TempData[LearnController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that an answer to an unknown or foreign card answers with 404.
    /// </summary>
    [Fact]
    public async Task Answer_WithUnknownCard_ReturnsNotFound()
    {
        LearnController controller = CreateController();

        IActionResult result = await controller.Answer(BoxId, CreateForm(First.Id, true), CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that an incomplete form is rejected with 400 and never recorded as an answer, because a missing
    ///     value must not count as a wrong answer.
    /// </summary>
    [Fact]
    public async Task Answer_WithoutIsCorrect_ReturnsBadRequestWithoutCallingApi()
    {
        LearnController controller = CreateController();
        controller.ModelState.AddModelError(nameof(AnswerFormViewModel.IsCorrect), "required");

        IActionResult result = await controller.Answer(BoxId, new AnswerFormViewModel { CardId = First.Id },
            CancellationToken.None);

        Assert.IsType<BadRequestResult>(result);
        Assert.Equal(0, studyApiClient.AnswerCallCount);
    }

    /// <summary>
    ///     Lets the fake box client return the test box named "Spanish".
    /// </summary>
    private void ArrangeBox()
    {
        boxApiClient.GetResult = ApiResult<BoxDto>.Success(new BoxDto { Id = BoxId, Name = "Spanish" });
    }

    /// <summary>
    ///     Creates the controller under test with temp data that starts with the given values.
    /// </summary>
    /// <param name="tempDataValues">The values the temp data starts with, or <c>null</c> for empty temp data.</param>
    /// <returns>The controller under test.</returns>
    private LearnController CreateController(Dictionary<string, object>? tempDataValues = null)
    {
        DefaultHttpContext httpContext = new();
        return new LearnController(boxApiClient, studyApiClient)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext,
                new StubTempDataProvider(tempDataValues ?? new Dictionary<string, object>()))
        };
    }

    /// <summary>
    ///     Creates a due card of the test box as the API returns it.
    /// </summary>
    /// <param name="question">The question of the card.</param>
    /// <param name="answer">The answer of the card.</param>
    /// <returns>The card.</returns>
    private static CardDto CreateCard(string question, string answer)
    {
        return new CardDto
        {
            Id = Guid.NewGuid(),
            BoxId = BoxId,
            Question = question,
            Answer = answer,
            DueDate = new DateOnly(2026, 12, 16)
        };
    }

    /// <summary>
    ///     Creates a submitted answer form.
    /// </summary>
    /// <param name="cardId">The unique identifier of the answered card.</param>
    /// <param name="isCorrect">Whether the card was answered correctly.</param>
    /// <returns>The submitted form.</returns>
    private static AnswerFormViewModel CreateForm(Guid cardId, bool isCorrect)
    {
        return new AnswerFormViewModel { CardId = cardId, IsCorrect = isCorrect };
    }

    /// <summary>
    ///     Asserts that the result is a view and returns its view model.
    /// </summary>
    /// <typeparam name="TViewModel">The expected type of the view model.</typeparam>
    /// <param name="result">The result of the action.</param>
    /// <returns>The view model of the view.</returns>
    private static TViewModel AssertViewModel<TViewModel>(IActionResult result)
    {
        ViewResult view = Assert.IsType<ViewResult>(result);
        return Assert.IsType<TViewModel>(view.Model);
    }

    /// <summary>
    ///     Asserts that the result redirects to the study page of the test box, after the given card.
    /// </summary>
    /// <param name="result">The result of the action.</param>
    /// <param name="previousCardId">The unique identifier of the card answered last.</param>
    private static void AssertRedirectToLearn(IActionResult result, Guid previousCardId)
    {
        RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(LearnController.Index), redirect.ActionName);
        Assert.Null(redirect.ControllerName);
        Assert.Equal(BoxId, redirect.RouteValues?["boxId"]);
        Assert.Equal(previousCardId, redirect.RouteValues?["after"]);
    }
}
