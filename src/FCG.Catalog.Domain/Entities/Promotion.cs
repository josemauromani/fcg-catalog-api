using FCG.Catalog.Domain.Common;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.Domain.Entities;

public class Promotion : BaseEntity
{
    public Guid GameId { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public DateTime StartsAtUtc { get; private set; }
    public DateTime EndsAtUtc { get; private set; }

    // Construtor exigido pelo EF Core
    private Promotion()
    {
    }

    public Promotion(Guid gameId, decimal discountPercentage, DateTime startsAt, DateTime endsAt)
    {
        DomainException.When(gameId == Guid.Empty, "O jogo da promoção é obrigatório.");
        DomainException.When(discountPercentage <= 0 || discountPercentage > 100,
            "O percentual de desconto deve ser maior que 0 e no máximo 100.");

        var startsAtUtc = AsUtc(startsAt);
        var endsAtUtc = AsUtc(endsAt);
        DomainException.When(endsAtUtc <= startsAtUtc, "O término da promoção deve ser posterior ao início.");

        GameId = gameId;
        DiscountPercentage = discountPercentage;
        StartsAtUtc = startsAtUtc;
        EndsAtUtc = endsAtUtc;
    }

    public bool IsActiveAt(DateTime utcNow) => StartsAtUtc <= utcNow && utcNow <= EndsAtUtc;

    public decimal ApplyDiscount(decimal price) =>
        Math.Round(price * (1 - DiscountPercentage / 100m), 2, MidpointRounding.AwayFromZero);

    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        _ => value.ToUniversalTime()
    };
}
