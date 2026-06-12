using LitnerBox.Core.Models;

namespace LitnerBox.Infrastructure.Services;

public interface ICardService
{
    Task<CardDto?> GetByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<CardDto>> GetByDeckIdAsync(Guid deckId, Guid userId);
    Task<CardDto> CreateAsync(CreateCardRequest request, Guid userId);
    Task<CardDto> UpdateAsync(Guid id, UpdateCardRequest request, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
}
