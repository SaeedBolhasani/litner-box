using LitnerBox.Core;
using LitnerBox.Core.Models;
using LitnerBox.Infrastructure.Repositories;
using LitnerBox.Infrastructure.Services;
using Moq;

namespace LitnerBox.Tests.Services;

public class CardServiceTests
{
    private readonly Mock<ICardRepository> _repoMock;
    private readonly Mock<IDeckVerifier> _deckVerifierMock;
    private readonly CardService _service;

    public CardServiceTests()
    {
        _repoMock = new Mock<ICardRepository>();
        _deckVerifierMock = new Mock<IDeckVerifier>();
        _service = new CardService(_repoMock.Object, _deckVerifierMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenCardNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Card?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ReturnsDtoWithCorrectData()
    {
        var userId = Guid.NewGuid();
        var deckId = Guid.NewGuid();
        var request = new CreateCardRequest(deckId, "Front text", "Back text");

        _deckVerifierMock.Setup(v => v.IsOwnedByUser(deckId, userId))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Card>()))
            .ReturnsAsync((Card c) => c);

        var result = await _service.CreateAsync(request, userId);

        Assert.Equal(deckId, result.DeckId);
        Assert.Equal("Front text", result.Front);
        Assert.Equal("Back text", result.Back);
        Assert.Equal(2.5, result.EaseFactor);
        Assert.Equal(0, result.IntervalDays);
        Assert.Equal(0, result.Repetitions);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenCardDoesNotExist()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Card?)null);

        var request = new UpdateCardRequest("New front", "New back");

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.UpdateAsync(Guid.NewGuid(), request, Guid.NewGuid()));
    }
}
