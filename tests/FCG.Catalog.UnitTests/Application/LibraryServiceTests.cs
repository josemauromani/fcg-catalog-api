using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Entities;
using Moq;

namespace FCG.Catalog.UnitTests.Application;

public class LibraryServiceTests
{
    private readonly Mock<ILibraryRepository> _libraryRepository = new();
    private readonly LibraryService _service;

    public LibraryServiceTests()
    {
        _service = new LibraryService(_libraryRepository.Object);
    }

    [Fact]
    public async Task GetLibrary_ShouldReturnOnlyUserGames()
    {
        var userId = Guid.NewGuid();
        var acquiredGame = new AcquiredGame(userId, Guid.NewGuid(), 70m);
        _libraryRepository.Setup(repository => repository.GetByUserAsync(userId))
            .ReturnsAsync(new[] { acquiredGame });

        var library = await _service.GetLibraryAsync(userId);

        var item = Assert.Single(library);
        Assert.Equal(acquiredGame.GameId, item.GameId);
        Assert.Equal(70m, item.PricePaid);
        _libraryRepository.Verify(repository => repository.GetByUserAsync(userId), Times.Once);
    }
}
