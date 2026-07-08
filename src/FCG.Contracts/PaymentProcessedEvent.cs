namespace FCG.Contracts;

/// <summary>
/// Publicado pelo PaymentsAPI com o resultado do processamento do pagamento.
/// Consumido pelo CatalogAPI (libera o jogo na biblioteca se aprovado) e pelo
/// NotificationsAPI (e-mail de confirmação de compra se aprovado).
/// </summary>
public record PaymentProcessedEvent(
    Guid OrderId,
    Guid UserId,
    string UserEmail,
    Guid GameId,
    string GameTitle,
    decimal Price,
    PaymentStatus Status,
    string? Reason,
    DateTime ProcessedAtUtc);
