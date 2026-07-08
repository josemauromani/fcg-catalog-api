namespace FCG.Contracts;

/// <summary>
/// Publicado pelo CatalogAPI quando um usuário inicia a compra de um jogo.
/// Consumido pelo PaymentsAPI (processamento do pagamento).
/// UserEmail e GameTitle viajam no evento para que os consumidores não
/// precisem consultar outros serviços (evento auto-contido).
/// </summary>
public record OrderPlacedEvent(
    Guid OrderId,
    Guid UserId,
    string UserEmail,
    Guid GameId,
    string GameTitle,
    decimal Price,
    DateTime PlacedAtUtc);
