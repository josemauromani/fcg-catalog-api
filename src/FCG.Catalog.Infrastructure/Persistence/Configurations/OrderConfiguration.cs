using FCG.Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Catalog.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.Id);

        builder.Property(order => order.UserEmail)
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(order => order.GameTitle)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(order => order.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(order => order.FailureReason)
            .HasMaxLength(500);

        // Consulta de pedido pendente por usuário+jogo (evita pedidos duplicados)
        builder.HasIndex(order => new { order.UserId, order.GameId, order.Status });

        builder.HasOne<Game>()
            .WithMany()
            .HasForeignKey(order => order.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
