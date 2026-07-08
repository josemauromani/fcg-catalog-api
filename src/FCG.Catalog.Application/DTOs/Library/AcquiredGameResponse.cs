namespace FCG.Catalog.Application.DTOs.Library;

public record AcquiredGameResponse(
    Guid GameId,
    string Title,
    string Genre,
    decimal PricePaid,
    DateTime AcquiredAtUtc);
