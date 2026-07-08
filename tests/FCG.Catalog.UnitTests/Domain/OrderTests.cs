using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Enums;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.UnitTests.Domain;

public class OrderTests
{
    private static Order NewOrder(decimal price = 100m) =>
        new(Guid.NewGuid(), "jose@fiap.com.br", Guid.NewGuid(), "Enigma do Código", price);

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingOrder()
    {
        var order = NewOrder();

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.False(order.IsProcessed);
        Assert.Null(order.ProcessedAtUtc);
    }

    [Fact]
    public void Constructor_WithEmptyUser_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Order(Guid.Empty, "jose@fiap.com.br", Guid.NewGuid(), "Jogo", 10m));
    }

    [Fact]
    public void Constructor_WithNegativePrice_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => NewOrder(price: -1m));
    }

    [Fact]
    public void Approve_PendingOrder_ShouldTransitionToApproved()
    {
        var order = NewOrder();
        var processedAt = DateTime.UtcNow;

        order.Approve(processedAt);

        Assert.Equal(OrderStatus.Approved, order.Status);
        Assert.Equal(processedAt, order.ProcessedAtUtc);
        Assert.True(order.IsProcessed);
    }

    [Fact]
    public void Reject_PendingOrder_ShouldTransitionToRejectedWithReason()
    {
        var order = NewOrder();

        order.Reject("Valor acima do limite.", DateTime.UtcNow);

        Assert.Equal(OrderStatus.Rejected, order.Status);
        Assert.Equal("Valor acima do limite.", order.FailureReason);
    }

    [Fact]
    public void Approve_AlreadyProcessedOrder_ShouldThrowDomainException()
    {
        var order = NewOrder();
        order.Approve(DateTime.UtcNow);

        Assert.Throws<DomainException>(() => order.Approve(DateTime.UtcNow));
    }
}
