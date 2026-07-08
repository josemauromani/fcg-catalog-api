using FCG.Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Catalog.Infrastructure.Persistence.Configurations;

public class AcquiredGameConfiguration : IEntityTypeConfiguration<AcquiredGame>
{
    public void Configure(EntityTypeBuilder<AcquiredGame> builder)
    {
        builder.ToTable("AcquiredGames");

        builder.HasKey(acquired => acquired.Id);

        builder.Property(acquired => acquired.PricePaid)
            .HasPrecision(10, 2)
            .IsRequired();

        // Um usuário não pode adquirir o mesmo jogo duas vezes (também protege
        // contra reprocessamento de eventos duplicados da mensageria).
        // UserId é só um Guid: os dados do usuário vivem no microsserviço de Usuários.
        builder.HasIndex(acquired => new { acquired.UserId, acquired.GameId }).IsUnique();

        builder.HasOne(acquired => acquired.Game)
            .WithMany()
            .HasForeignKey(acquired => acquired.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
