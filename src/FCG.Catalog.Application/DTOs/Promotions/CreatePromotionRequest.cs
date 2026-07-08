namespace FCG.Catalog.Application.DTOs.Promotions;

public record CreatePromotionRequest(
    Guid GameId,
    decimal DiscountPercentage,
    DateTime StartsAt,
    DateTime EndsAt);
