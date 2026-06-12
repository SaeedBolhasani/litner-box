using LitnerBox.Core.Models;

namespace LitnerBox.Infrastructure.Repositories;

public interface ICardRepository
{
    Task<Card?> GetByIdAsync(Guid id);
    Task<IEnumerable<Card>> GetByDeckIdAsync(Guid deckId);
    Task<Card> CreateAsync(Card card);
    Task<Card> UpdateAsync(Card card);
    Task DeleteAsync(Guid id);
}
