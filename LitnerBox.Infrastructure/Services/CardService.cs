using LitnerBox.Core;
using LitnerBox.Core.Models;
using LitnerBox.Infrastructure.Repositories;

namespace LitnerBox.Infrastructure.Services;

public class CardService : ICardService
{
    private readonly ICardRepository _cardRepository;
    private readonly IDeckVerifier _deckVerifier;

    public CardService(ICardRepository cardRepository, IDeckVerifier deckVerifier)
    {
        _cardRepository = cardRepository;
        _deckVerifier = deckVerifier;
    }

    public async Task<CardDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var card = await _cardRepository.GetByIdAsync(id);
        if (card == null)
            return null;

        var owned = await _deckVerifier.IsOwnedByUser(card.DeckId, userId);
        if (!owned)
            return null;

        return MapToDto(card);
    }

    public async Task<IEnumerable<CardDto>> GetByDeckIdAsync(Guid deckId, Guid userId)
    {
        var owned = await _deckVerifier.IsOwnedByUser(deckId, userId);
        if (!owned)
            return Enumerable.Empty<CardDto>();

        var cards = await _cardRepository.GetByDeckIdAsync(deckId);
        return cards.Select(MapToDto);
    }

    public async Task<CardDto> CreateAsync(CreateCardRequest request, Guid userId)
    {
        var owned = await _deckVerifier.IsOwnedByUser(request.DeckId, userId);
        if (!owned)
            throw new NotFoundException("Deck not found");

        var card = new Card
        {
            Id = Guid.NewGuid(),
            DeckId = request.DeckId,
            Front = request.Front,
            Back = request.Back,
            EaseFactor = 2.5,
            IntervalDays = 0,
            Repetitions = 0,
            NextReviewAt = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _cardRepository.CreateAsync(card);
        return MapToDto(created);
    }

    public async Task<CardDto> UpdateAsync(Guid id, UpdateCardRequest request, Guid userId)
    {
        var card = await _cardRepository.GetByIdAsync(id);
        if (card == null)
            throw new NotFoundException("Card not found");

        var owned = await _deckVerifier.IsOwnedByUser(card.DeckId, userId);
        if (!owned)
            throw new NotFoundException("Card not found");

        card.Front = request.Front;
        card.Back = request.Back;
        card.UpdatedAt = DateTime.UtcNow;

        var updated = await _cardRepository.UpdateAsync(card);
        return MapToDto(updated);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var card = await _cardRepository.GetByIdAsync(id);
        if (card == null)
            throw new NotFoundException("Card not found");

        var owned = await _deckVerifier.IsOwnedByUser(card.DeckId, userId);
        if (!owned)
            throw new NotFoundException("Card not found");

        await _cardRepository.DeleteAsync(id);
    }

    private static CardDto MapToDto(Card card) => new(
        card.Id,
        card.DeckId,
        card.Front,
        card.Back,
        card.EaseFactor,
        card.IntervalDays,
        card.Repetitions,
        card.NextReviewAt,
        card.CreatedAt
    );
}
