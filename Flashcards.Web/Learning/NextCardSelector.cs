using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.Learning;

/// <summary>
///     Chooses the card to study next from the due cards of a box. The due cards are walked through in turns: after
///     an answer, the card that follows the answered card in the order of the API comes next, and after the last card
///     the first one. A wrongly answered card therefore comes back in the same session without blocking the others,
///     and no state has to be kept on the server.
/// </summary>
public static class NextCardSelector
{
    /// <summary>
    ///     Selects the card to study next.
    /// </summary>
    /// <param name="dueCards">The due cards of the box in the order of the API.</param>
    /// <param name="previousCardId">
    ///     The unique identifier of the card answered last, or <c>null</c> at the start of a session.
    /// </param>
    /// <returns>
    ///     The card that follows the previous card, the first card if the previous card is unknown or no longer due, or
    ///     <c>null</c> if no card is due.
    /// </returns>
    public static CardDto? Select(IReadOnlyList<CardDto> dueCards, Guid? previousCardId)
    {
        if (dueCards.Count == 0)
            return null;

        for (int index = 0; index < dueCards.Count; index++)
        {
            if (dueCards[index].Id == previousCardId)
                return dueCards[(index + 1) % dueCards.Count];
        }

        return dueCards[0];
    }
}
