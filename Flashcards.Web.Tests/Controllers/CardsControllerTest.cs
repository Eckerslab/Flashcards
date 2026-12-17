using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;
using Flashcards.Web.Controllers;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Contains unit tests for <see cref="CardsController" />. Fake clients play the API, so the tests check how the
///     controller turns the results of the API into views, redirects and 404 responses.
/// </summary>
public class CardsControllerTest
{
    /// <summary>
    ///     The identifier of the box used in the tests.
    /// </summary>
    private static readonly Guid BoxId = Guid.Parse("4f6c1f9e-3a0b-4c55-9d1e-2b7a8c9d0e1f");

    /// <summary>
    ///     The identifier of the card used in the tests.
    /// </summary>
    private static readonly Guid CardId = Guid.Parse("9b2d7c4a-1e3f-4a5b-8c6d-0e1f2a3b4c5d");

    /// <summary>
    ///     The fake box client used by the controller under test.
    /// </summary>
    private readonly FakeBoxApiClient boxApiClient = new();

    /// <summary>
    ///     The fake card client used by the controller under test.
    /// </summary>
    private readonly FakeCardApiClient cardApiClient = new();

    /// <summary>
    ///     Verifies that the list shows the name of the box, its cards and the confirmation of the previous action.
    /// </summary>
    [Fact]
    public async Task Index_WithCardsAndStatusMessage_ShowsBoxCardsAndMessage()
    {
        boxApiClient.GetResult = ApiResult<BoxDto>.Success(new BoxDto { Id = BoxId, Name = "Spanish" });
        cardApiClient.GetByBoxResult = ApiResult<IReadOnlyList<CardDto>>.Success([CreateCard("hola", "hallo")]);
        CardsController controller = CreateController(new Dictionary<string, object>
        {
            [CardsController.StatusMessageKey] = "Die Karte wurde gelöscht."
        });

        IActionResult result = await controller.Index(BoxId, CancellationToken.None);

        CardListViewModel cardList = AssertViewModel<CardListViewModel>(result);
        Assert.Equal(BoxId, cardList.BoxId);
        Assert.Equal("Spanish", cardList.BoxName);
        CardListItemViewModel card = Assert.Single(cardList.Cards);
        Assert.Equal(CardId, card.Id);
        Assert.Equal("hola", card.Question);
        Assert.Equal("hallo", card.Answer);
        Assert.Equal(new DateOnly(2026, 12, 16), card.DueDate);
        Assert.Equal("Die Karte wurde gelöscht.", cardList.StatusMessage);
    }

    /// <summary>
    ///     Verifies that the list of an unknown or foreign box answers with 404 without asking for its cards.
    /// </summary>
    [Fact]
    public async Task Index_WithUnknownBox_ReturnsNotFoundWithoutLoadingCards()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Index(BoxId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(0, cardApiClient.GetByBoxCallCount);
    }

    /// <summary>
    ///     Verifies that the create form of an unknown or foreign box answers with 404.
    /// </summary>
    [Fact]
    public async Task CreateGet_WithUnknownBox_ReturnsNotFound()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Create(BoxId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that the create form knows its box, so it posts to the right box.
    /// </summary>
    [Fact]
    public async Task CreateGet_WithExistingBox_ShowsEmptyFormOfBox()
    {
        boxApiClient.GetResult = ApiResult<BoxDto>.Success(new BoxDto { Id = BoxId, Name = "Spanish" });
        CardsController controller = CreateController();

        IActionResult result = await controller.Create(BoxId, CancellationToken.None);

        CardFormViewModel form = AssertViewModel<CardFormViewModel>(result);
        Assert.Equal(BoxId, form.BoxId);
        Assert.Equal(string.Empty, form.Question);
    }

    /// <summary>
    ///     Verifies that an invalid form is shown again without calling the API.
    /// </summary>
    [Fact]
    public async Task CreatePost_WithInvalidModelState_ShowsFormWithoutCallingApi()
    {
        CardsController controller = CreateController();
        controller.ModelState.AddModelError(nameof(CardFormViewModel.Question), "Bitte gib eine Frage ein.");
        CardFormViewModel form = new() { Question = string.Empty, Answer = "hallo" };

        IActionResult result = await controller.Create(BoxId, form, CancellationToken.None);

        Assert.Same(form, AssertViewModel<CardFormViewModel>(result));
        Assert.Equal(BoxId, form.BoxId);
        Assert.Equal(0, cardApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that field errors of the API appear at the matching form fields.
    /// </summary>
    [Fact]
    public async Task CreatePost_WithApiValidationError_ShowsErrorsAtFields()
    {
        cardApiClient.CreateResult = ApiResult<CardDto>.Validation(new Dictionary<string, string[]>
        {
            ["Question"] = ["The Question field is required."],
            ["Answer"] = ["The Answer field is required."]
        });
        CardsController controller = CreateController();

        IActionResult result = await controller.Create(BoxId,
            new CardFormViewModel { Question = "hola", Answer = "hallo" }, CancellationToken.None);

        AssertViewModel<CardFormViewModel>(result);
        Assert.Equal("The Question field is required.",
            Assert.Single(controller.ModelState[nameof(CardFormViewModel.Question)]!.Errors).ErrorMessage);
        Assert.Equal("The Answer field is required.",
            Assert.Single(controller.ModelState[nameof(CardFormViewModel.Answer)]!.Errors).ErrorMessage);
    }

    /// <summary>
    ///     Verifies that creating a card in an unknown or foreign box answers with 404.
    /// </summary>
    [Fact]
    public async Task CreatePost_WithUnknownBox_ReturnsNotFound()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Create(BoxId,
            new CardFormViewModel { Question = "hola", Answer = "hallo" }, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that a created card leads back to the card list of its box with a confirmation, and that the box
    ///     of the route and the texts of the form are sent to the API.
    /// </summary>
    [Fact]
    public async Task CreatePost_WithValidForm_RedirectsToCardListWithMessage()
    {
        cardApiClient.CreateResult = ApiResult<CardDto>.Success(CreateCard("hola", "hallo"));
        CardsController controller = CreateController();

        IActionResult result = await controller.Create(BoxId,
            new CardFormViewModel { Question = "hola", Answer = "hallo" }, CancellationToken.None);

        AssertRedirectToCardList(result, BoxId);
        Assert.Equal(BoxId, cardApiClient.LastId);
        Assert.Equal("hola", cardApiClient.LastRequest?.Question);
        Assert.Equal("hallo", cardApiClient.LastRequest?.Answer);
        Assert.Equal("Die Karte wurde angelegt.", controller.TempData[CardsController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that the edit form of an unknown or foreign card answers with 404.
    /// </summary>
    [Fact]
    public async Task EditGet_WithUnknownCard_ReturnsNotFound()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Edit(CardId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that the edit form is prefilled with the texts of the card and knows its box.
    /// </summary>
    [Fact]
    public async Task EditGet_WithExistingCard_ShowsCurrentTextsAndBox()
    {
        cardApiClient.GetResult = ApiResult<CardDto>.Success(CreateCard("hola", "hallo"));
        CardsController controller = CreateController();

        IActionResult result = await controller.Edit(CardId, CancellationToken.None);

        CardFormViewModel form = AssertViewModel<CardFormViewModel>(result);
        Assert.Equal(CardId, form.Id);
        Assert.Equal(BoxId, form.BoxId);
        Assert.Equal("hola", form.Question);
        Assert.Equal("hallo", form.Answer);
    }

    /// <summary>
    ///     Verifies that an invalid edit form is shown again with the identifier of the route, so the form posts to
    ///     the right card.
    /// </summary>
    [Fact]
    public async Task EditPost_WithInvalidModelState_ShowsFormWithRouteId()
    {
        CardsController controller = CreateController();
        controller.ModelState.AddModelError(nameof(CardFormViewModel.Answer), "Bitte gib eine Antwort ein.");

        IActionResult result = await controller.Edit(CardId,
            new CardFormViewModel { BoxId = BoxId, Question = "hola", Answer = string.Empty }, CancellationToken.None);

        Assert.Equal(CardId, AssertViewModel<CardFormViewModel>(result).Id);
        Assert.Equal(0, cardApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that editing an unknown or foreign card answers with 404.
    /// </summary>
    [Fact]
    public async Task EditPost_WithUnknownCard_ReturnsNotFound()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Edit(CardId,
            new CardFormViewModel { BoxId = BoxId, Question = "hola", Answer = "hallo" }, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that an edited card leads back to the card list of its box with a confirmation, and that the
    ///     identifier of the route is sent to the API.
    /// </summary>
    [Fact]
    public async Task EditPost_WithValidForm_RedirectsToCardListWithMessage()
    {
        cardApiClient.EditResult = ApiResult.Success();
        CardsController controller = CreateController();

        IActionResult result = await controller.Edit(CardId,
            new CardFormViewModel { BoxId = BoxId, Question = "adiós", Answer = "tschüss" }, CancellationToken.None);

        AssertRedirectToCardList(result, BoxId);
        Assert.Equal(CardId, cardApiClient.LastId);
        Assert.Equal("adiós", cardApiClient.LastRequest?.Question);
        Assert.Equal("Die Karte wurde gespeichert.", controller.TempData[CardsController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that the confirmation page of an unknown or foreign card answers with 404.
    /// </summary>
    [Fact]
    public async Task DeleteGet_WithUnknownCard_ReturnsNotFound()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Delete(CardId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that the confirmation page shows the card with its box and deletes nothing before the user
    ///     confirms.
    /// </summary>
    [Fact]
    public async Task DeleteGet_WithExistingCard_ShowsConfirmationWithoutDeleting()
    {
        cardApiClient.GetResult = ApiResult<CardDto>.Success(CreateCard("hola", "hallo"));
        CardsController controller = CreateController();

        IActionResult result = await controller.Delete(CardId, CancellationToken.None);

        CardDeleteViewModel confirmation = AssertViewModel<CardDeleteViewModel>(result);
        Assert.Equal(CardId, confirmation.Id);
        Assert.Equal(BoxId, confirmation.BoxId);
        Assert.Equal("hola", confirmation.Question);
        Assert.Equal("hallo", confirmation.Answer);
        Assert.Equal(0, cardApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that deleting an unknown or foreign card answers with 404.
    /// </summary>
    [Fact]
    public async Task DeletePost_WithUnknownCard_ReturnsNotFound()
    {
        CardsController controller = CreateController();

        IActionResult result = await controller.Delete(CardId, BoxId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that a deleted card leads back to the card list of its box with a confirmation.
    /// </summary>
    [Fact]
    public async Task DeletePost_WithExistingCard_RedirectsToCardListWithMessage()
    {
        cardApiClient.DeleteResult = ApiResult.Success();
        CardsController controller = CreateController();

        IActionResult result = await controller.Delete(CardId, BoxId, CancellationToken.None);

        AssertRedirectToCardList(result, BoxId);
        Assert.Equal(CardId, cardApiClient.LastId);
        Assert.Equal("Die Karte wurde gelöscht.", controller.TempData[CardsController.StatusMessageKey]);
    }

    /// <summary>
    ///     Creates the controller under test with temp data that starts with the given values.
    /// </summary>
    /// <param name="tempDataValues">The values the temp data starts with, or <c>null</c> for empty temp data.</param>
    /// <returns>The controller under test.</returns>
    private CardsController CreateController(Dictionary<string, object>? tempDataValues = null)
    {
        DefaultHttpContext httpContext = new();
        return new CardsController(boxApiClient, cardApiClient)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext,
                new StubTempDataProvider(tempDataValues ?? new Dictionary<string, object>()))
        };
    }

    /// <summary>
    ///     Creates a card of the test box as the API returns it.
    /// </summary>
    /// <param name="question">The question of the card.</param>
    /// <param name="answer">The answer of the card.</param>
    /// <returns>The card.</returns>
    private static CardDto CreateCard(string question, string answer)
    {
        return new CardDto
        {
            Id = CardId,
            BoxId = BoxId,
            Question = question,
            Answer = answer,
            DueDate = new DateOnly(2026, 12, 16)
        };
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
    ///     Asserts that the result redirects to the card list of the given box.
    /// </summary>
    /// <param name="result">The result of the action.</param>
    /// <param name="boxId">The unique identifier of the expected box.</param>
    private static void AssertRedirectToCardList(IActionResult result, Guid boxId)
    {
        RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(CardsController.Index), redirect.ActionName);
        Assert.Null(redirect.ControllerName);
        Assert.Equal(boxId, redirect.RouteValues?["boxId"]);
    }
}
