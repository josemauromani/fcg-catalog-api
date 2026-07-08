using FCG.Catalog.Application.DTOs.Games;
using FCG.Catalog.Application.Exceptions;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Entities;
using Moq;

namespace FCG.Catalog.UnitTests.Application;

public class GameServiceTests
{
    private readonly Mock<IGameRepository> _gameRepository = new();
    private readonly Mock<IGameCatalogQueries> _catalogQueries = new();
    private readonly GameService _service;

    public GameServiceTests()
    {
        _service = new GameService(_gameRepository.Object, _catalogQueries.Object);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldPersistGame()
    {
        var request = new CreateGameRequest("Enigma do Código", "Puzzle.", "Puzzle", 99.90m, null);

        var response = await _service.CreateAsync(request);

        Assert.Equal("Enigma do Código", response.Title);
        _gameRepository.Verify(repository => repository.AddAsync(It.IsAny<Game>()), Times.Once);
    }

    [Fact]
    public async Task Create_WithDuplicatedTitle_ShouldThrowConflictException()
    {
        _gameRepository.Setup(repository => repository.TitleExistsAsync("Enigma do Código", null))
            .ReturnsAsync(true);
        var request = new CreateGameRequest("Enigma do Código", "Puzzle.", "Puzzle", 99.90m, null);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(request));

        _gameRepository.Verify(repository => repository.AddAsync(It.IsAny<Game>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenGameDoesNotExist_ShouldThrowNotFoundException()
    {
        var request = new UpdateGameRequest("Novo Título", "Descrição.", "Ação", 10m, null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task Remove_ShouldRemoveGameFromRepository()
    {
        var game = new Game("Para Remover", "Descrição.", "Ação", 10m);
        _gameRepository.Setup(repository => repository.GetByIdAsync(game.Id)).ReturnsAsync(game);

        await _service.RemoveAsync(game.Id);

        _gameRepository.Verify(repository => repository.RemoveAsync(game), Times.Once);
    }

    [Fact]
    public async Task GetCatalog_ShouldDelegateToCatalogQueries()
    {
        var items = new[]
        {
            new GameCatalogItem(Guid.NewGuid(), "Jogo A", "Ação", 100m, 50m, 50m, DateTime.UtcNow.AddDays(1))
        };
        _catalogQueries.Setup(queries => queries.GetCatalogAsync(It.IsAny<DateTime>()))
            .ReturnsAsync(items);

        var catalog = await _service.GetCatalogAsync();

        var item = Assert.Single(catalog);
        Assert.Equal(50m, item.CurrentPrice);
    }
}
