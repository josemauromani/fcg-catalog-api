using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.DTOs.Promotions;

public record PromotionResponse(
    Guid Id,
    Guid GameId,
    decimal DiscountPercentage,
    DateTime StartsAtUtc,
    DateTime EndsAtUtc)
{
    public static PromotionResponse FromEntity(Promotion promotion) =>
        new(promotion.Id, promotion.GameId, promotion.DiscountPercentage,
            promotion.StartsAtUtc, promotion.EndsAtUtc);
}
