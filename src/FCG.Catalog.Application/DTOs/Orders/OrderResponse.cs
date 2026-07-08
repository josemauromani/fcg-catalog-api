using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Enums;

namespace FCG.Catalog.Application.DTOs.Orders;

public record OrderResponse(
    Guid Id,
    Guid GameId,
    string GameTitle,
    decimal Price,
    OrderStatus Status,
    string? FailureReason,
    DateTime PlacedAtUtc,
    DateTime? ProcessedAtUtc)
{
    public static OrderResponse FromEntity(Order order) =>
        new(order.Id, order.GameId, order.GameTitle, order.Price, order.Status,
            order.FailureReason, order.CreatedAt, order.ProcessedAtUtc);
}
