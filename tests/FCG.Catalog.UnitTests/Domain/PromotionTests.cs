using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.UnitTests.Domain;

public class PromotionTests
{
    private static readonly Guid GameId = Guid.NewGuid();
    private static readonly DateTime Start = new(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = new(2026, 6, 30, 23, 59, 59, DateTimeKind.Utc);

    [Fact]
    public void Create_WithValidData_ShouldCreatePromotion()
    {
        var promotion = new Promotion(GameId, 25m, Start, End);

        Assert.Equal(GameId, promotion.GameId);
        Assert.Equal(25m, promotion.DiscountPercentage);
        Assert.Equal(Start, promotion.StartsAtUtc);
        Assert.Equal(End, promotion.EndsAtUtc);
    }

    [Fact]
    public void Create_WithUnspecifiedDateTimeKind_ShouldAssumeUtc()
    {
        var unspecified = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Unspecified);

        var promotion = new Promotion(GameId, 10m, unspecified, unspecified.AddDays(10));

        Assert.Equal(DateTimeKind.Utc, promotion.StartsAtUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, promotion.EndsAtUtc.Kind);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(100.01)]
    public void Create_WithInvalidDiscount_ShouldThrowDomainException(double discount)
    {
        Assert.Throws<DomainException>(() => new Promotion(GameId, (decimal)discount, Start, End));
    }

    [Fact]
    public void Create_WithEndBeforeStart_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new Promotion(GameId, 10m, End, Start));
    }

    [Fact]
    public void Create_WithEmptyGame_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new Promotion(Guid.Empty, 10m, Start, End));
    }

    [Theory]
    [InlineData("2026-06-01T00:00:00Z", true)]  // exatamente no início
    [InlineData("2026-06-15T12:00:00Z", true)]  // no meio da vigência
    [InlineData("2026-05-31T23:59:59Z", false)] // antes do início
    [InlineData("2026-07-01T00:00:00Z", false)] // depois do término
    public void IsActiveAt_ShouldRespectPromotionWindow(string instant, bool expected)
    {
        var promotion = new Promotion(GameId, 10m, Start, End);
        var utcNow = DateTime.Parse(instant).ToUniversalTime();

        Assert.Equal(expected, promotion.IsActiveAt(utcNow));
    }

    [Theory]
    [InlineData(10, 100, 90)]
    [InlineData(25, 99.90, 74.93)] // 74.925 arredonda para cima (away from zero)
    [InlineData(50, 59.99, 30.00)] // 29.995 arredonda para 30.00
    [InlineData(100, 80, 0)]
    public void ApplyDiscount_ShouldCalculateRoundedPrice(double discount, double price, double expected)
    {
        var promotion = new Promotion(GameId, (decimal)discount, Start, End);

        Assert.Equal((decimal)expected, promotion.ApplyDiscount((decimal)price));
    }
}
