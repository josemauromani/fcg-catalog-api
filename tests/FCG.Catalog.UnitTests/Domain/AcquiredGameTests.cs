using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.UnitTests.Domain;

public class AcquiredGameTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateAcquiredGame()
    {
        var userId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        var acquiredGame = new AcquiredGame(userId, gameId, 49.90m);

        Assert.Equal(userId, acquiredGame.UserId);
        Assert.Equal(gameId, acquiredGame.GameId);
        Assert.Equal(49.90m, acquiredGame.PricePaid);
    }

    [Fact]
    public void Create_WithEmptyUser_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new AcquiredGame(Guid.Empty, Guid.NewGuid(), 10m));
    }

    [Fact]
    public void Create_WithEmptyGame_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new AcquiredGame(Guid.NewGuid(), Guid.Empty, 10m));
    }

    [Fact]
    public void Create_WithNegativePricePaid_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new AcquiredGame(Guid.NewGuid(), Guid.NewGuid(), -1m));
    }
}
