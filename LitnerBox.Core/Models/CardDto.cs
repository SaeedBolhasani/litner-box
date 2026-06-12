namespace LitnerBox.Core.Models;

public record CardDto(
    Guid Id,
    Guid DeckId,
    string Front,
    string Back,
    double EaseFactor,
    int IntervalDays,
    int Repetitions,
    DateTime? NextReviewAt,
    DateTime CreatedAt
);
