using FCG.Catalog.Application.Exceptions;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Enums;
using FCG.Contracts;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FCG.Catalog.UnitTests.Application;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IGameRepository> _gameRepository = new();
    private readonly Mock<IPromotionRepository> _promotionRepository = new();
    private readonly Mock<ILibraryRepository> _libraryRepository = new();
    private readonly Mock<IEventPublisher> _eventPublisher = new();
    private readonly OrderService _service;

    private readonly Guid _userId = Guid.NewGuid();
    private const string UserEmail = "jose@fiap.com.br";
    private readonly Game _game = new("Enigma do Código", "Puzzle de programação.", "Puzzle", 100m);

    public OrderServiceTests()
    {
        _gameRepository.Setup(repository => repository.GetByIdAsync(_game.Id)).ReturnsAsync(_game);

        _service = new OrderService(
            _orderRepository.Object,
            _gameRepository.Object,
            _promotionRepository.Object,
            _libraryRepository.Object,
            _eventPublisher.Object,
            NullLogger<OrderService>.Instance);
    }

    [Fact]
    public async Task PlaceOrder_WithoutActivePromotion_ShouldCreatePendingOrderWithFullPriceAndPublishEvent()
    {
        var response = await _service.PlaceOrderAsync(_userId, UserEmail, _game.Id);

        Assert.Equal(OrderStatus.Pending, response.Status);
        Assert.Equal(100m, response.Price);
        _orderRepository.Verify(repository => repository.AddAsync(
            It.Is<Order>(order => order.UserId == _userId && order.Price == 100m)), Times.Once);
        _eventPublisher.Verify(publisher => publisher.PublishAsync(
            It.Is<OrderPlacedEvent>(placed => placed.OrderId == response.Id
                && placed.UserId == _userId
                && placed.UserEmail == UserEmail
                && placed.GameId == _game.Id
                && placed.GameTitle == _game.Title
                && placed.Price == 100m),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PlaceOrder_WithActivePromotion_ShouldUseDiscountedPrice()
    {
        var promotion = new Promotion(_game.Id, 30m,
            DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));
        _promotionRepository
            .Setup(repository => repository.GetBestActiveByGameAsync(_game.Id, It.IsAny<DateTime>()))
            .ReturnsAsync(promotion);

        var response = await _service.PlaceOrderAsync(_userId, UserEmail, _game.Id);

        Assert.Equal(70m, response.Price);
    }

    [Fact]
    public async Task PlaceOrder_WhenGameDoesNotExist_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.PlaceOrderAsync(_userId, UserEmail, Guid.NewGuid()));
    }

    [Fact]
    public async Task PlaceOrder_GameAlreadyOwned_ShouldThrowConflictExceptionAndNotPublish()
    {
        _libraryRepository.Setup(repository => repository.UserOwnsGameAsync(_userId, _game.Id))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.PlaceOrderAsync(_userId, UserEmail, _game.Id));

        _eventPublisher.Verify(publisher => publisher.PublishAsync(
            It.IsAny<OrderPlacedEvent>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PlaceOrder_WithPendingOrderForSameGame_ShouldThrowConflictException()
    {
        _orderRepository.Setup(repository => repository.HasPendingOrderAsync(_userId, _game.Id))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.PlaceOrderAsync(_userId, UserEmail, _game.Id));
    }

    [Fact]
    public async Task HandlePaymentResult_Approved_ShouldApproveOrderAndAddGameToLibrary()
    {
        var order = new Order(_userId, UserEmail, _game.Id, _game.Title, 100m);
        _orderRepository.Setup(repository => repository.GetByIdAsync(order.Id)).ReturnsAsync(order);

        await _service.HandlePaymentResultAsync(ApprovedPayment(order));

        Assert.Equal(OrderStatus.Approved, order.Status);
        _libraryRepository.Verify(repository => repository.AddAsync(
            It.Is<AcquiredGame>(acquired => acquired.UserId == _userId
                && acquired.GameId == _game.Id
                && acquired.PricePaid == 100m)), Times.Once);
        _orderRepository.Verify(repository => repository.UpdateAsync(order), Times.Once);
    }

    [Fact]
    public async Task HandlePaymentResult_Rejected_ShouldRejectOrderAndNotTouchLibrary()
    {
        var order = new Order(_userId, UserEmail, _game.Id, _game.Title, 100m);
        _orderRepository.Setup(repository => repository.GetByIdAsync(order.Id)).ReturnsAsync(order);
        var payment = new PaymentProcessedEvent(order.Id, _userId, UserEmail, _game.Id, _game.Title,
            100m, PaymentStatus.Rejected, "Valor acima do limite.", DateTime.UtcNow);

        await _service.HandlePaymentResultAsync(payment);

        Assert.Equal(OrderStatus.Rejected, order.Status);
        Assert.Equal("Valor acima do limite.", order.FailureReason);
        _libraryRepository.Verify(repository => repository.AddAsync(It.IsAny<AcquiredGame>()), Times.Never);
    }

    [Fact]
    public async Task HandlePaymentResult_DuplicatedEvent_ShouldBeIgnored()
    {
        var order = new Order(_userId, UserEmail, _game.Id, _game.Title, 100m);
        order.Approve(DateTime.UtcNow);
        _orderRepository.Setup(repository => repository.GetByIdAsync(order.Id)).ReturnsAsync(order);

        await _service.HandlePaymentResultAsync(ApprovedPayment(order));

        _libraryRepository.Verify(repository => repository.AddAsync(It.IsAny<AcquiredGame>()), Times.Never);
        _orderRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task HandlePaymentResult_UnknownOrder_ShouldBeIgnored()
    {
        var payment = new PaymentProcessedEvent(Guid.NewGuid(), _userId, UserEmail, _game.Id, _game.Title,
            100m, PaymentStatus.Approved, null, DateTime.UtcNow);

        await _service.HandlePaymentResultAsync(payment);

        _libraryRepository.Verify(repository => repository.AddAsync(It.IsAny<AcquiredGame>()), Times.Never);
    }

    [Fact]
    public async Task GetById_WhenOrderBelongsToAnotherUser_ShouldThrowNotFoundException()
    {
        var order = new Order(Guid.NewGuid(), "outro@fiap.com.br", _game.Id, _game.Title, 100m);
        _orderRepository.Setup(repository => repository.GetByIdAsync(order.Id)).ReturnsAsync(order);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(order.Id, _userId, isAdministrator: false));
    }

    [Fact]
    public async Task GetById_WhenAdministrator_ShouldReturnAnyOrder()
    {
        var order = new Order(Guid.NewGuid(), "outro@fiap.com.br", _game.Id, _game.Title, 100m);
        _orderRepository.Setup(repository => repository.GetByIdAsync(order.Id)).ReturnsAsync(order);

        var response = await _service.GetByIdAsync(order.Id, _userId, isAdministrator: true);

        Assert.Equal(order.Id, response.Id);
    }

    private PaymentProcessedEvent ApprovedPayment(Order order) =>
        new(order.Id, order.UserId, order.UserEmail, order.GameId, order.GameTitle,
            order.Price, PaymentStatus.Approved, null, DateTime.UtcNow);
}
