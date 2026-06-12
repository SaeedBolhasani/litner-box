using Dapper;
using LitnerBox.Core.Models;
using LitnerBox.Infrastructure.Data;

namespace LitnerBox.Infrastructure.Repositories;

public class CardRepository : ICardRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CardRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Card?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Card>(
            "SELECT id, deck_id AS DeckId, front AS Front, back AS Back, " +
            "ease_factor AS EaseFactor, interval_days AS IntervalDays, " +
            "repetitions AS Repetitions, next_review_at AS NextReviewAt, " +
            "created_at AS CreatedAt, updated_at AS UpdatedAt " +
            "FROM cards WHERE id = @Id",
            new { Id = id });
    }

    public async Task<IEnumerable<Card>> GetByDeckIdAsync(Guid deckId)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Card>(
            "SELECT id, deck_id AS DeckId, front AS Front, back AS Back, " +
            "ease_factor AS EaseFactor, interval_days AS IntervalDays, " +
            "repetitions AS Repetitions, next_review_at AS NextReviewAt, " +
            "created_at AS CreatedAt, updated_at AS UpdatedAt " +
            "FROM cards WHERE deck_id = @DeckId",
            new { DeckId = deckId });
    }

    public async Task<Card> CreateAsync(Card card)
    {
        using var connection = _connectionFactory.CreateConnection();
        var id = await connection.QuerySingleAsync<Guid>(
            "INSERT INTO cards (deck_id, front, back, ease_factor, interval_days, repetitions, next_review_at, created_at, updated_at) " +
            "VALUES (@DeckId, @Front, @Back, @EaseFactor, @IntervalDays, @Repetitions, @NextReviewAt, @CreatedAt, @UpdatedAt) " +
            "RETURNING id",
            card);
        card.Id = id;
        return card;
    }

    public async Task<Card> UpdateAsync(Card card)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(
            "UPDATE cards SET front = @Front, back = @Back, " +
            "ease_factor = @EaseFactor, interval_days = @IntervalDays, " +
            "repetitions = @Repetitions, next_review_at = @NextReviewAt, " +
            "updated_at = @UpdatedAt WHERE id = @Id",
            card);
        return card;
    }

    public async Task DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync("DELETE FROM cards WHERE id = @Id", new { Id = id });
    }
}
