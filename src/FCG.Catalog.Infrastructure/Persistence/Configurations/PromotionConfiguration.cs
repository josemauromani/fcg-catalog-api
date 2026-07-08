using FCG.Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Catalog.Infrastructure.Persistence.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");

        builder.HasKey(promotion => promotion.Id);

        builder.Property(promotion => promotion.DiscountPercentage)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.HasOne<Game>()
            .WithMany()
            .HasForeignKey(promotion => promotion.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índice de cobertura para a consulta de promoção vigente por jogo
        builder.HasIndex(promotion => new { promotion.GameId, promotion.StartsAtUtc, promotion.EndsAtUtc });
    }
}
