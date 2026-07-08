using FCG.Catalog.Domain.Common;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.Domain.Entities;

public class Game : BaseEntity
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Genre { get; private set; }
    public decimal Price { get; private set; }
    public DateOnly? ReleaseDate { get; private set; }

    // Construtor exigido pelo EF Core
    private Game()
    {
        Title = null!;
        Description = null!;
        Genre = null!;
    }

    public Game(string title, string description, string genre, decimal price, DateOnly? releaseDate = null)
    {
        Validate(title, genre, price);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Genre = genre.Trim();
        Price = price;
        ReleaseDate = releaseDate;
    }

    public void Update(string title, string description, string genre, decimal price, DateOnly? releaseDate)
    {
        Validate(title, genre, price);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Genre = genre.Trim();
        Price = price;
        ReleaseDate = releaseDate;
    }

    private static void Validate(string title, string genre, decimal price)
    {
        DomainException.When(string.IsNullOrWhiteSpace(title), "O título do jogo é obrigatório.");
        DomainException.When(title.Trim().Length < 2, "O título do jogo deve ter ao menos 2 caracteres.");
        DomainException.When(string.IsNullOrWhiteSpace(genre), "O gênero do jogo é obrigatório.");
        DomainException.When(price < 0, "O preço do jogo não pode ser negativo.");
    }
}
