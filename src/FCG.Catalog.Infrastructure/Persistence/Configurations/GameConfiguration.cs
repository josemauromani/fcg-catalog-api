using FCG.Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Catalog.Infrastructure.Persistence.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");

        builder.HasKey(game => game.Id);

        builder.Property(game => game.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(game => game.Title).IsUnique();

        builder.Property(game => game.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(game => game.Genre)
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(game => game.Price)
            .HasPrecision(10, 2)
            .IsRequired();
    }
}
