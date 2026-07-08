using FCG.Catalog.Domain.Common;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.Domain.Entities;

public class AcquiredGame : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid GameId { get; private set; }
    public decimal PricePaid { get; private set; }

    public Game? Game { get; private set; }

    // Construtor exigido pelo EF Core
    private AcquiredGame()
    {
    }

    public AcquiredGame(Guid userId, Guid gameId, decimal pricePaid)
    {
        DomainException.When(userId == Guid.Empty, "O usuário da aquisição é obrigatório.");
        DomainException.When(gameId == Guid.Empty, "O jogo da aquisição é obrigatório.");
        DomainException.When(pricePaid < 0, "O preço pago não pode ser negativo.");

        UserId = userId;
        GameId = gameId;
        PricePaid = pricePaid;
    }
}
