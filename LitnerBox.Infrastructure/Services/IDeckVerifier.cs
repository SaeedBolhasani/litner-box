namespace LitnerBox.Infrastructure.Services;

public interface IDeckVerifier
{
    Task<bool> IsOwnedByUser(Guid deckId, Guid userId);
}
