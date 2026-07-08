namespace FCG.Catalog.Application.DTOs.Games;

public record GameCatalogItem(
    Guid Id,
    string Title,
    string Genre,
    decimal Price,
    decimal? DiscountPercentage,
    decimal CurrentPrice,
    DateTime? PromotionEndsAtUtc);
