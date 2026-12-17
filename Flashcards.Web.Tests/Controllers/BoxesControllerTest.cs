using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;
using Flashcards.Web.Controllers;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Contains unit tests for <see cref="BoxesController" />. A fake client plays the API, so the tests check how the
///     controller turns the results of the API into views, redirects and 404 responses.
/// </summary>
public class BoxesControllerTest
{
    /// <summary>
    ///     The identifier of the box used in the tests.
    /// </summary>
    private static readonly Guid BoxId = Guid.Parse("4f6c1f9e-3a0b-4c55-9d1e-2b7a8c9d0e1f");

    /// <summary>
    ///     The fake API client used by the controller under test.
    /// </summary>
    private readonly FakeBoxApiClient boxApiClient = new();

    /// <summary>
    ///     Verifies that the list shows every box of the API and the confirmation left by the previous action.
    /// </summary>
    [Fact]
    public async Task Index_WithBoxesAndStatusMessage_ShowsBoxesAndMessage()
    {
        boxApiClient.Boxes = [CreateBox(BoxId, "Spanish"), CreateBox(Guid.NewGuid(), "Latin")];
        BoxesController controller = CreateController(new Dictionary<string, object>
        {
            [BoxesController.StatusMessageKey] = "Die Box wurde gelöscht."
        });

        IActionResult result = await controller.Index(CancellationToken.None);

        BoxListViewModel boxList = AssertViewModel<BoxListViewModel>(result);
        Assert.Equal(["Spanish", "Latin"], boxList.Boxes.Select(box => box.Name));
        Assert.Equal(BoxId, boxList.Boxes[0].Id);
        Assert.Equal("Die Box wurde gelöscht.", boxList.StatusMessage);
    }

    /// <summary>
    ///     Verifies that an invalid form is shown again without calling the API.
    /// </summary>
    [Fact]
    public async Task Create_WithInvalidModelState_ShowsFormWithoutCallingApi()
    {
        BoxesController controller = CreateController();
        controller.ModelState.AddModelError(nameof(BoxFormViewModel.Name), "Bitte gib einen Namen ein.");
        BoxFormViewModel form = new() { Name = string.Empty };

        IActionResult result = await controller.Create(form, CancellationToken.None);

        Assert.Same(form, AssertViewModel<BoxFormViewModel>(result));
        Assert.Equal(0, boxApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that a field error of the API appears at the matching form field.
    /// </summary>
    [Fact]
    public async Task Create_WithApiValidationError_ShowsErrorAtNameField()
    {
        boxApiClient.CreateResult = ApiResult<BoxDto>.Validation(new Dictionary<string, string[]>
        {
            ["Name"] = ["The Name field is required."]
        });
        BoxesController controller = CreateController();

        IActionResult result = await controller.Create(new BoxFormViewModel { Name = "Spanish" },
            CancellationToken.None);

        AssertViewModel<BoxFormViewModel>(result);
        Assert.Equal("The Name field is required.",
            Assert.Single(controller.ModelState[nameof(BoxFormViewModel.Name)]!.Errors).ErrorMessage);
    }

    /// <summary>
    ///     Verifies that a created box leads back to the list with a confirmation, and that the name of the form is
    ///     sent to the API.
    /// </summary>
    [Fact]
    public async Task Create_WithValidForm_RedirectsToIndexWithMessage()
    {
        boxApiClient.CreateResult = ApiResult<BoxDto>.Success(CreateBox(BoxId, "Spanish"));
        BoxesController controller = CreateController();

        IActionResult result = await controller.Create(new BoxFormViewModel { Name = "Spanish" },
            CancellationToken.None);

        AssertRedirectToIndex(result);
        Assert.Equal("Spanish", boxApiClient.LastRequest?.Name);
        Assert.Equal("Die Box „Spanish“ wurde angelegt.", controller.TempData[BoxesController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that the rename form of an unknown or foreign box answers with 404.
    /// </summary>
    [Fact]
    public async Task RenameGet_WithUnknownBox_ReturnsNotFound()
    {
        BoxesController controller = CreateController();

        IActionResult result = await controller.Rename(BoxId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that the rename form is prefilled with the current name of the box.
    /// </summary>
    [Fact]
    public async Task RenameGet_WithExistingBox_ShowsCurrentName()
    {
        boxApiClient.GetResult = ApiResult<BoxDto>.Success(CreateBox(BoxId, "Spanish"));
        BoxesController controller = CreateController();

        IActionResult result = await controller.Rename(BoxId, CancellationToken.None);

        BoxFormViewModel form = AssertViewModel<BoxFormViewModel>(result);
        Assert.Equal(BoxId, form.Id);
        Assert.Equal("Spanish", form.Name);
    }

    /// <summary>
    ///     Verifies that renaming an unknown or foreign box answers with 404.
    /// </summary>
    [Fact]
    public async Task RenamePost_WithUnknownBox_ReturnsNotFound()
    {
        BoxesController controller = CreateController();

        IActionResult result = await controller.Rename(BoxId, new BoxFormViewModel { Name = "Latin" },
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that a renamed box leads back to the list with a confirmation, and that the identifier of the
    ///     route is sent to the API.
    /// </summary>
    [Fact]
    public async Task RenamePost_WithValidForm_RedirectsToIndexWithMessage()
    {
        boxApiClient.RenameResult = ApiResult.Success();
        BoxesController controller = CreateController();

        IActionResult result = await controller.Rename(BoxId, new BoxFormViewModel { Name = "Latin" },
            CancellationToken.None);

        AssertRedirectToIndex(result);
        Assert.Equal(BoxId, boxApiClient.LastId);
        Assert.Equal("Latin", boxApiClient.LastRequest?.Name);
        Assert.Equal("Die Box heißt jetzt „Latin“.", controller.TempData[BoxesController.StatusMessageKey]);
    }

    /// <summary>
    ///     Verifies that an invalid rename form is shown again with the identifier of the route, so the form posts to
    ///     the right box.
    /// </summary>
    [Fact]
    public async Task RenamePost_WithInvalidModelState_ShowsFormWithRouteId()
    {
        BoxesController controller = CreateController();
        controller.ModelState.AddModelError(nameof(BoxFormViewModel.Name), "Bitte gib einen Namen ein.");

        IActionResult result = await controller.Rename(BoxId, new BoxFormViewModel { Name = string.Empty },
            CancellationToken.None);

        Assert.Equal(BoxId, AssertViewModel<BoxFormViewModel>(result).Id);
        Assert.Equal(0, boxApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that the confirmation page of an unknown or foreign box answers with 404.
    /// </summary>
    [Fact]
    public async Task DeleteGet_WithUnknownBox_ReturnsNotFound()
    {
        BoxesController controller = CreateController();

        IActionResult result = await controller.Delete(BoxId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that the confirmation page names the box and deletes nothing before the user confirms.
    /// </summary>
    [Fact]
    public async Task DeleteGet_WithExistingBox_ShowsConfirmationWithoutDeleting()
    {
        boxApiClient.GetResult = ApiResult<BoxDto>.Success(CreateBox(BoxId, "Spanish"));
        BoxesController controller = CreateController();

        IActionResult result = await controller.Delete(BoxId, CancellationToken.None);

        BoxDeleteViewModel confirmation = AssertViewModel<BoxDeleteViewModel>(result);
        Assert.Equal(BoxId, confirmation.Id);
        Assert.Equal("Spanish", confirmation.Name);
        Assert.Equal(0, boxApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that deleting an unknown or foreign box answers with 404.
    /// </summary>
    [Fact]
    public async Task DeletePost_WithUnknownBox_ReturnsNotFound()
    {
        BoxesController controller = CreateController();

        IActionResult result = await controller.DeleteConfirmed(BoxId, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    /// <summary>
    ///     Verifies that a deleted box leads back to the list with a confirmation.
    /// </summary>
    [Fact]
    public async Task DeletePost_WithExistingBox_RedirectsToIndexWithMessage()
    {
        boxApiClient.DeleteResult = ApiResult.Success();
        BoxesController controller = CreateController();

        IActionResult result = await controller.DeleteConfirmed(BoxId, CancellationToken.None);

        AssertRedirectToIndex(result);
        Assert.Equal(BoxId, boxApiClient.LastId);
        Assert.Equal("Die Box wurde gelöscht.", controller.TempData[BoxesController.StatusMessageKey]);
    }

    /// <summary>
    ///     Creates the controller under test with temp data that starts with the given values.
    /// </summary>
    /// <param name="tempDataValues">The values the temp data starts with, or <c>null</c> for empty temp data.</param>
    /// <returns>The controller under test.</returns>
    private BoxesController CreateController(Dictionary<string, object>? tempDataValues = null)
    {
        DefaultHttpContext httpContext = new();
        return new BoxesController(boxApiClient)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext,
                new StubTempDataProvider(tempDataValues ?? new Dictionary<string, object>()))
        };
    }

    /// <summary>
    ///     Creates a box as the API returns it.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="name">The display name of the box.</param>
    /// <returns>The box.</returns>
    private static BoxDto CreateBox(Guid id, string name)
    {
        return new BoxDto { Id = id, Name = name };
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
    ///     Asserts that the result redirects to the box list.
    /// </summary>
    /// <param name="result">The result of the action.</param>
    private static void AssertRedirectToIndex(IActionResult result)
    {
        RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(BoxesController.Index), redirect.ActionName);
        Assert.Null(redirect.ControllerName);
    }
}
