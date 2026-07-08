using FCG.Catalog.Application.DTOs.Orders;
using FCG.Catalog.Application.Exceptions;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;
using FCG.Contracts;
using Microsoft.Extensions.Logging;

namespace FCG.Catalog.Application.Services;

/// <summary>
/// Orquestra o fluxo de compra orientado a eventos:
/// pedido Pending → OrderPlacedEvent → (PaymentsAPI) → PaymentProcessedEvent →
/// biblioteca atualizada (se aprovado).
/// </summary>
public class OrderService
{
    private readonly IOrderRepository _orders;
    private readonly IGameRepository _games;
    private readonly IPromotionRepository _promotions;
    private readonly ILibraryRepository _library;
    private readonly IEventPublisher _events;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orders,
        IGameRepository games,
        IPromotionRepository promotions,
        ILibraryRepository library,
        IEventPublisher events,
        ILogger<OrderService> logger)
    {
        _orders = orders;
        _games = games;
        _promotions = promotions;
        _library = library;
        _events = events;
        _logger = logger;
    }

    public async Task<OrderResponse> PlaceOrderAsync(Guid userId, string userEmail, Guid gameId)
    {
        var game = await _games.GetByIdAsync(gameId)
            ?? throw new NotFoundException($"Jogo '{gameId}' não encontrado.");

        if (await _library.UserOwnsGameAsync(userId, gameId))
        {
            throw new ConflictException($"O jogo '{game.Title}' já está na sua biblioteca.");
        }

        if (await _orders.HasPendingOrderAsync(userId, gameId))
        {
            throw new ConflictException($"Já existe um pedido em processamento para o jogo '{game.Title}'.");
        }

        var utcNow = DateTime.UtcNow;
        var promotion = await _promotions.GetBestActiveByGameAsync(gameId, utcNow);
        var price = promotion is not null && promotion.IsActiveAt(utcNow)
            ? promotion.ApplyDiscount(game.Price)
            : game.Price;

        var order = new Order(userId, userEmail, gameId, game.Title, price);
        await _orders.AddAsync(order);

        await _events.PublishAsync(new OrderPlacedEvent(
            order.Id, order.UserId, order.UserEmail, order.GameId, order.GameTitle, order.Price, order.CreatedAt));

        _logger.LogInformation("Pedido {OrderId} criado para o jogo {GameId}; OrderPlacedEvent publicado.",
            order.Id, order.GameId);

        return OrderResponse.FromEntity(order);
    }

    public async Task HandlePaymentResultAsync(PaymentProcessedEvent payment)
    {
        var order = await _orders.GetByIdAsync(payment.OrderId);
        if (order is null)
        {
            _logger.LogWarning("PaymentProcessedEvent para pedido desconhecido {OrderId} ignorado.", payment.OrderId);
            return;
        }

        // A entrega da mensageria é at-least-once: eventos duplicados são ignorados
        if (order.IsProcessed)
        {
            _logger.LogInformation("Pedido {OrderId} já processado ({Status}); evento duplicado ignorado.",
                order.Id, order.Status);
            return;
        }

        if (payment.Status == PaymentStatus.Approved)
        {
            order.Approve(payment.ProcessedAtUtc);

            if (!await _library.UserOwnsGameAsync(order.UserId, order.GameId))
            {
                await _library.AddAsync(new AcquiredGame(order.UserId, order.GameId, order.Price));
            }

            _logger.LogInformation("Pagamento aprovado: jogo {GameId} adicionado à biblioteca do usuário {UserId}.",
                order.GameId, order.UserId);
        }
        else
        {
            order.Reject(payment.Reason, payment.ProcessedAtUtc);
            _logger.LogInformation("Pagamento rejeitado para o pedido {OrderId}: {Reason}",
                order.Id, payment.Reason);
        }

        await _orders.UpdateAsync(order);
    }

    public async Task<OrderResponse> GetByIdAsync(Guid orderId, Guid userId, bool isAdministrator)
    {
        var order = await _orders.GetByIdAsync(orderId)
            ?? throw new NotFoundException($"Pedido '{orderId}' não encontrado.");

        // Usuário comum só enxerga os próprios pedidos (404 para não vazar a existência)
        if (!isAdministrator && order.UserId != userId)
        {
            throw new NotFoundException($"Pedido '{orderId}' não encontrado.");
        }

        return OrderResponse.FromEntity(order);
    }

    public async Task<IReadOnlyList<OrderResponse>> GetMyOrdersAsync(Guid userId)
    {
        var orders = await _orders.GetByUserAsync(userId);
        return orders.Select(OrderResponse.FromEntity).ToList();
    }
}
