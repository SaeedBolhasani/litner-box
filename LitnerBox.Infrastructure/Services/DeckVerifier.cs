using Dapper;
using LitnerBox.Core.Models;
using LitnerBox.Infrastructure.Data;

namespace LitnerBox.Infrastructure.Services;

public class DeckVerifier : IDeckVerifier
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DeckVerifier(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> IsOwnedByUser(Guid deckId, Guid userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        var deck = await connection.QuerySingleOrDefaultAsync<Deck>(
            "SELECT id, user_id AS UserId, name, description, created_at AS CreatedAt, updated_at AS UpdatedAt " +
            "FROM decks WHERE id = @Id",
            new { Id = deckId });
        return deck != null && deck.UserId == userId;
    }
}
