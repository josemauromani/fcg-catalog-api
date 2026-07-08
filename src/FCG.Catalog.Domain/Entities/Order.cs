using FCG.Catalog.Domain.Common;
using FCG.Catalog.Domain.Enums;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.Domain.Entities;

/// <summary>
/// Pedido de compra de um jogo. Nasce Pending, é publicado como OrderPlacedEvent
/// e transiciona para Approved/Rejected quando o PaymentProcessedEvent chega.
/// UserEmail e GameTitle são denormalizados para que os eventos sejam auto-contidos.
/// </summary>
public class Order : BaseEntity
{
    public Guid UserId { get; private set; }
    public string UserEmail { get; private set; }
    public Guid GameId { get; private set; }
    public string GameTitle { get; private set; }
    public decimal Price { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime? ProcessedAtUtc { get; private set; }

    // Construtor exigido pelo EF Core
    private Order()
    {
        UserEmail = null!;
        GameTitle = null!;
    }

    public Order(Guid userId, string userEmail, Guid gameId, string gameTitle, decimal price)
    {
        DomainException.When(userId == Guid.Empty, "O usuário do pedido é obrigatório.");
        DomainException.When(string.IsNullOrWhiteSpace(userEmail), "O e-mail do usuário é obrigatório.");
        DomainException.When(gameId == Guid.Empty, "O jogo do pedido é obrigatório.");
        DomainException.When(string.IsNullOrWhiteSpace(gameTitle), "O título do jogo é obrigatório.");
        DomainException.When(price < 0, "O preço do pedido não pode ser negativo.");

        UserId = userId;
        UserEmail = userEmail.Trim();
        GameId = gameId;
        GameTitle = gameTitle.Trim();
        Price = price;
        Status = OrderStatus.Pending;
    }

    public bool IsProcessed => Status != OrderStatus.Pending;

    public void Approve(DateTime processedAtUtc)
    {
        DomainException.When(IsProcessed, "O pedido já foi processado.");
        Status = OrderStatus.Approved;
        ProcessedAtUtc = processedAtUtc;
    }

    public void Reject(string? reason, DateTime processedAtUtc)
    {
        DomainException.When(IsProcessed, "O pedido já foi processado.");
        Status = OrderStatus.Rejected;
        FailureReason = reason;
        ProcessedAtUtc = processedAtUtc;
    }
}
