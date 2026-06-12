# Task: Create Domain Models in LitnerBox.Core

## Context
Litner-box is a spaced repetition (Leitner box) flashcard app. We use Dapper (not EF Core) with PostgreSQL. Liquibase handles migrations.

## What to do
Replace the stub `Class1.cs` files in `LitnerBox.Core/` with proper domain models. Delete the stubs.

## Models needed

### `LitnerBox.Core/Models/User.cs`
```csharp
namespace LitnerBox.Core.Models;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "user";  // "user" or "admin"
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### `LitnerBox.Core/Models/Deck.cs`
```csharp
namespace LitnerBox.Core.Models;

public class Deck
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### `LitnerBox.Core/Models/Card.cs`
```csharp
namespace LitnerBox.Core.Models;

public class Card
{
    public Guid Id { get; set; }
    public Guid DeckId { get; set; }
    public string Front { get; set; } = string.Empty;
    public string Back { get; set; } = string.Empty;
    public double EaseFactor { get; set; } = 2.5;
    public int IntervalDays { get; set; } = 0;
    public int Repetitions { get; set; } = 0;
    public DateTime? NextReviewAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### `LitnerBox.Core/Models/ReviewLog.cs`
```csharp
namespace LitnerBox.Core.Models;

public class ReviewLog
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid UserId { get; set; }
    public int Quality { get; set; }  // 0-5 SM-2 scale
    public DateTime ReviewedAt { get; set; }
}
```

### `LitnerBox.Core/Models/RegisterRequest.cs`
```csharp
namespace LitnerBox.Core.Models;

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
```

### `LitnerBox.Core/Models/LoginRequest.cs`
```csharp
namespace LitnerBox.Core.Models;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
```

### `LitnerBox.Core/Models/AuthResponse.cs`
```csharp
namespace LitnerBox.Core.Models;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
```

### `LitnerBox.Core/Models/ReviewRequest.cs`
```csharp
namespace LitnerBox.Core.Models;

public class ReviewRequest
{
    public int Quality { get; set; }  // 0-5
}
```

## Steps
1. Delete `LitnerBox.Core/Class1.cs`
2. Create `LitnerBox.Core/Models/` directory
3. Create all model files listed above
4. Build to verify: `dotnet build LitnerBox.Core/LitnerBox.Core.csproj`
5. Commit with message: `feat(core): add domain models for user, deck, card, review`
6. Push

## Do NOT
- Add any EF Core attributes ([Key], [Table], etc.) — we use Dapper
- Add any NuGet packages
- Modify any other project
