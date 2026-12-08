using Flashcards.Application.Abstractions;
using Flashcards.Application.Common;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Services;

/// <summary>
///     Provides the use cases for studying the due cards of a user.
///     The learning level and the due date are calculated by <see cref="Card" />, not by this service.
/// </summary>
/// <param name="boxRepository">The repository used to check the ownership of a box.</param>
/// <param name="cardRepository">The repository used to load and save cards.</param>
public class StudyService(IBoxRepository boxRepository, ICardRepository cardRepository)
{
    /// <summary>
    /// Gets all cards of a box of a user that are due on the given date, including overdue cards, sorted by due date.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="today">The current date to compare the due dates with.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result that holds the due cards of the box, or <see cref="ResultError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    public async Task<Result<IReadOnlyList<Card>>> GetDueCardsAsync(Guid boxId, string userId, DateOnly today,
        CancellationToken cancellationToken = default)
    {
        Box? box = await boxRepository.GetOwnedAsync(boxId, userId, cancellationToken);
        if (box is null)
            return Result<IReadOnlyList<Card>>.NotFound();

        IReadOnlyList<Card> cards = await cardRepository.GetDueAsync(boxId, userId, today, cancellationToken);
        return Result<IReadOnlyList<Card>>.Success(cards);
    }

    /// <summary>
    /// Records an answer to a due card of a user and saves the new learning level and due date.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="isCorrect">Indicates whether the answer was correct.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="today">The current date, on which the answer was given.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result that holds the answered card with its new learning level and due date, <see cref="ResultError.NotFound" /> if the card does not exist or its box belongs to another user, or <see cref="ResultError.NotDue" /> if the card is not due on <paramref name="today" />.</returns>
    public async Task<Result<Card>> AnswerAsync(Guid cardId, bool isCorrect, string userId, DateOnly today,
        CancellationToken cancellationToken = default)
    {
        Card? card = await cardRepository.GetOwnedAsync(cardId, userId, cancellationToken);
        if (card is null)
            return Result<Card>.NotFound();

        if (!card.IsDue(today))
            return Result<Card>.NotDue();

        card.RecordAnswer(isCorrect, today);
        await cardRepository.UpdateAsync(card, cancellationToken);
        return Result<Card>.Success(card);
    }
}
