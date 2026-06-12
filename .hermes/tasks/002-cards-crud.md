# Task: Cards CRUD API

## Context
LitnerBox is a spaced repetition (Leitner box) flashcard app.
- Backend: C# ASP.NET Core 8 Web API
- ORM: Dapper (NOT EF Core) with Npgsql for PostgreSQL
- Auth: JWT Bearer tokens, ASP.NET Identity concepts but with Dapper
- Frontend: Blazor WASM (standalone, not involved in this task)
- DB migrations: Liquibase (SQL files in db/migrations/)

## Architecture
- `LitnerBox.Core` — domain models (already exist: Card, Deck, User, ReviewLog, Request DTOs)
- `LitnerBox.Infrastructure` — Dapper repositories, DB connection
- `LitnerBox.Api` — controllers, Program.cs, JWT auth, middleware
- `LitnerBox.Tests` — xUnit tests

## What to Build

### 1. Repository Layer (`LitnerBox.Infrastructure`)

Create `LitnerBox.Infrastructure/Repositories/`:

**`ICardRepository.cs`** interface:
```csharp
Task<Card?> GetByIdAsync(Guid id);
Task<IEnumerable<Card>> GetByDeckIdAsync(Guid deckId);
Task<Card> CreateAsync(Card card);
Task<Card> UpdateAsync(Card card);
Task DeleteAsync(Guid id);
```

**`CardRepository.cs`** implementation:
- Uses `IDbConnection` (from Dapper)
- SQL queries (not EF Core!)
- Table name: `cards`
- Columns: id, deck_id, front, back, ease_factor, interval_days, repetitions, next_review_at, created_at, updated_at

Also create **`IDbConnectionFactory.cs`** and **`PostgresConnectionFactory.cs`**:
```csharp
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

public class PostgresConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;
    public PostgresConnectionFactory(string connectionString) => _connectionString = connectionString;
    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
```

### 2. Service Layer (`LitnerBox.Infrastructure`)

Create `LitnerBox.Infrastructure/Services/`:

**`ICardService.cs`**:
```csharp
Task<CardDto?> GetByIdAsync(Guid id, Guid userId);
Task<IEnumerable<CardDto>> GetByDeckIdAsync(Guid deckId, Guid userId);
Task<CardDto> CreateAsync(CreateCardRequest request, Guid userId);
Task<CardDto> UpdateAsync(Guid id, UpdateCardRequest request, Guid userId);
Task DeleteAsync(Guid id, Guid userId);
```

**`CardService.cs`**:
- Validates deck belongs to user before card operations
- Throws `NotFoundException` if card not found / not owned
- Map between Card entity and CardDto

Also create **`CardDto.cs`** in `LitnerBox.Core/Models/`:
```csharp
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
```

And **`NotFoundException.cs`** in `LitnerBox.Core/`:
```csharp
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
```

### 3. API Layer (`LitnerBox.Api`)

**`LitnerBox.Api/Controllers/CardsController.cs`**:
- `[Authorize]` on all endpoints
- Get current user ID from claims (`ClaimTypes.NameIdentifier`)
- Routes:
  - `GET /api/cards/deck/{deckId}` → list cards in deck
  - `GET /api/cards/{id}` → get single card
  - `POST /api/cards` → create card (body: CreateCardRequest)
  - `PUT /api/cards/{id}` → update card (body: UpdateCardRequest)
  - `DELETE /api/cards/{id}` → delete card
- Returns proper HTTP codes (200, 201, 204, 404)

**Update `LitnerBox.Api/Program.cs`**:
- Register `IDbConnectionFactory` as singleton (connection string from config: `"ConnectionStrings:Default"`)
- Register `ICardRepository` as scoped
- Register `ICardService` as scoped
- Add connection string to `appsettings.json`: `"Default": "Host=localhost;Database=litnerbox;Username=litnerbox;Password=litnerbox"`
- Add basic JWT auth setup (Issuer: "LitnerBox", Audience: "LitnerBox", key: from config `"Jwt:Secret"`, 256-bit min)
- Add `"Jwt": { "Secret": "change-me-to-32-char-minimum-secret-key!" }` to appsettings.json

**Also create `LitnerBox.Api/Controllers/AuthController.cs`**:
- `POST /api/auth/register` → BCrypt hash password, insert user, return JWT
- `POST /api/auth/login` → verify BCrypt password, return JWT
- Use `IDbConnection` directly for auth queries
- Add package: `dotnet add LitnerBox.Api package BCrypt.Net-Next --version 4.0.3`

### 4. Tests (`LitnerBox.Tests`)

Create `LitnerBox.Tests/Services/CardServiceTests.cs`:
- Mock `ICardRepository` with Moq
- Test: GetById returns null → service returns null
- Test: Create → returns Dto with correct data
- Test: Update on non-existent card → throws NotFoundException

### Steps
1. Add BCrypt.Net-Next package to LitnerBox.Api
2. Create IDbConnectionFactory + PostgresConnectionFactory
3. Create ICardRepository + CardRepository (Dapper SQL)
4. Create CardDto, NotFoundException
5. Create ICardService + CardService
6. Create AuthController (register + login + JWT)
7. Create CardsController
8. Update Program.cs with DI, auth, connection string
9. Update appsettings.json
10. Write tests
11. `dotnet build` — must succeed with 0 errors
12. `dotnet test` — must pass
13. Commit: `feat(api): cards CRUD with auth (JWT + Dapper)`
14. Push branch

## Rules
- NO EF Core attributes or Fluent API
- All SQL via Dapper
- Clean architecture: Controller → Service → Repository
- Every service method validates ownership
- Build must succeed before commit
