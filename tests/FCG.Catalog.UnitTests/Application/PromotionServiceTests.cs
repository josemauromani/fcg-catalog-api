using FCG.Catalog.Application.DTOs.Promotions;
using FCG.Catalog.Application.Exceptions;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Exceptions;
using Moq;

namespace FCG.Catalog.UnitTests.Application;

public class PromotionServiceTests
{
    private readonly Mock<IPromotionRepository> _promotionRepository = new();
    private readonly Mock<IGameRepository> _gameRepository = new();
    private readonly PromotionService _service;

    private readonly Game _game = new("Enigma do Código", "Puzzle.", "Puzzle", 100m);

    public PromotionServiceTests()
    {
        _gameRepository.Setup(repository => repository.GetByIdAsync(_game.Id)).ReturnsAsync(_game);
        _service = new PromotionService(_promotionRepository.Object, _gameRepository.Object);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldPersistPromotion()
    {
        var request = new CreatePromotionRequest(_game.Id, 25m,
            DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(7));

        var response = await _service.CreateAsync(request);

        Assert.Equal(_game.Id, response.GameId);
        Assert.Equal(25m, response.DiscountPercentage);
        _promotionRepository.Verify(repository => repository.AddAsync(It.IsAny<Promotion>()), Times.Once);
    }

    [Fact]
    public async Task Create_WhenGameDoesNotExist_ShouldThrowNotFoundException()
    {
        var request = new CreatePromotionRequest(Guid.NewGuid(), 25m,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(7));

        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));

        _promotionRepository.Verify(repository => repository.AddAsync(It.IsAny<Promotion>()), Times.Never);
    }

    [Fact]
    public async Task Create_WithInvalidDiscount_ShouldThrowDomainException()
    {
        var request = new CreatePromotionRequest(_game.Id, 0m,
            DateTime.UtcNow, DateTime.UtcNow.AddDays(7));

        await Assert.ThrowsAsync<DomainException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task Remove_WhenPromotionDoesNotExist_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.RemoveAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task Remove_ShouldRemovePromotion()
    {
        var promotion = new Promotion(_game.Id, 25m,
            DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(7));
        _promotionRepository.Setup(repository => repository.GetByIdAsync(promotion.Id))
            .ReturnsAsync(promotion);

        await _service.RemoveAsync(promotion.Id);

        _promotionRepository.Verify(repository => repository.RemoveAsync(promotion), Times.Once);
    }
}
