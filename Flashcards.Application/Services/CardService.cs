using Flashcards.Application.Abstractions;
using Flashcards.Application.Common;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Services;

/// <summary>
///     Provides the use cases for managing the cards of a user.
///     The ownership is always checked through the box of the card; cards in boxes of other users are treated as not found.
/// </summary>
/// <param name="boxRepository">The repository used to check the ownership of a box.</param>
/// <param name="cardRepository">The repository used to load and save cards.</param>
public class CardService(IBoxRepository boxRepository, ICardRepository cardRepository)
{
    /// <summary>
    /// Gets all cards of a box of a user, sorted by question.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result that holds the cards of the box, or <see cref="ResultError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    public async Task<Result<IReadOnlyList<Card>>> GetByBoxAsync(Guid boxId, string userId,
        CancellationToken cancellationToken = default)
    {
        Box? box = await boxRepository.GetOwnedAsync(boxId, userId, cancellationToken);
        if (box is null)
            return Result<IReadOnlyList<Card>>.NotFound();

        IReadOnlyList<Card> cards = await cardRepository.GetByBoxAsync(boxId, userId, cancellationToken);
        return Result<IReadOnlyList<Card>>.Success(cards);
    }

    /// <summary>
    /// Gets a single card of a user.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result that holds the card, or <see cref="ResultError.NotFound" /> if the card does not exist or its box belongs to another user.</returns>
    public async Task<Result<Card>> GetAsync(Guid cardId, string userId, CancellationToken cancellationToken = default)
    {
        Card? card = await cardRepository.GetOwnedAsync(cardId, userId, cancellationToken);
        return card is null ? Result<Card>.NotFound() : Result<Card>.Success(card);
    }

    /// <summary>
    /// Creates a new card in a box of a user and saves it. The new card is due on the given date.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box the card is added to.</param>
    /// <param name="question">The question shown on the front of the card.</param>
    /// <param name="answer">The answer shown on the back of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="today">The current date, on which the new card is due.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result that holds the created card, or <see cref="ResultError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    /// <exception cref="ArgumentException">Thrown when the question or answer is empty or too long.</exception>
    public async Task<Result<Card>> CreateAsync(Guid boxId, string question, string answer, string userId,
        DateOnly today, CancellationToken cancellationToken = default)
    {
        Box? box = await boxRepository.GetOwnedAsync(boxId, userId, cancellationToken);
        if (box is null)
            return Result<Card>.NotFound();

        Card card = new Card(box.Id, question, answer, today);
        await cardRepository.AddAsync(card, cancellationToken);
        return Result<Card>.Success(card);
    }

    /// <summary>
    /// Changes the question and the answer of a card of a user and saves the change. The learning state is kept.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="question">The new question shown on the front of the card.</param>
    /// <param name="answer">The new answer shown on the back of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or <see cref="ResultError.NotFound" /> if the card does not exist or its box belongs to another user.</returns>
    /// <exception cref="ArgumentException">Thrown when the question or answer is empty or too long.</exception>
    public async Task<Result> EditAsync(Guid cardId, string question, string answer, string userId,
        CancellationToken cancellationToken = default)
    {
        Card? card = await cardRepository.GetOwnedAsync(cardId, userId, cancellationToken);
        if (card is null)
            return Result.NotFound();

        card.Edit(question, answer);
        await cardRepository.UpdateAsync(card, cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Deletes a card of a user.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or <see cref="ResultError.NotFound" /> if the card does not exist or its box belongs to another user.</returns>
    public async Task<Result> DeleteAsync(Guid cardId, string userId, CancellationToken cancellationToken = default)
    {
        Card? card = await cardRepository.GetOwnedAsync(cardId, userId, cancellationToken);
        if (card is null)
            return Result.NotFound();

        await cardRepository.DeleteAsync(card, cancellationToken);
        return Result.Success();
    }
}
