namespace LitnerBox.Core.Models;

public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Username, string Role);
public record CreateDeckRequest(string Name, string? Description);
public record UpdateDeckRequest(string Name, string? Description);
public record CreateCardRequest(Guid DeckId, string Front, string Back);
public record UpdateCardRequest(string Front, string Back);
public record ReviewRequest(int Quality);
