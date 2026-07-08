using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Exceptions;

namespace FCG.Catalog.UnitTests.Domain;

public class GameTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateGame()
    {
        var game = new Game("  Enigma do Código  ", "Puzzle de programação.", "Puzzle", 99.90m,
            new DateOnly(2026, 1, 15));

        Assert.Equal("Enigma do Código", game.Title);
        Assert.Equal("Puzzle de programação.", game.Description);
        Assert.Equal("Puzzle", game.Genre);
        Assert.Equal(99.90m, game.Price);
        Assert.Equal(new DateOnly(2026, 1, 15), game.ReleaseDate);
    }

    [Fact]
    public void Create_WithFreePrice_ShouldCreateGame()
    {
        var game = new Game("Jogo Gratuito", "", "Casual", 0m);

        Assert.Equal(0m, game.Price);
        Assert.Equal(string.Empty, game.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    public void Create_WithInvalidTitle_ShouldThrowDomainException(string? title)
    {
        Assert.Throws<DomainException>(() => new Game(title!, "Descrição", "Ação", 10m));
    }

    [Fact]
    public void Create_WithoutGenre_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new Game("Jogo", "Descrição", " ", 10m));
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new Game("Jogo", "Descrição", "Ação", -0.01m));
    }

    [Fact]
    public void Update_WithValidData_ShouldChangeAllFields()
    {
        var game = new Game("Original", "Descrição", "Ação", 10m);

        game.Update("Atualizado", "Nova descrição", "Estratégia", 59.90m, new DateOnly(2026, 6, 1));

        Assert.Equal("Atualizado", game.Title);
        Assert.Equal("Nova descrição", game.Description);
        Assert.Equal("Estratégia", game.Genre);
        Assert.Equal(59.90m, game.Price);
        Assert.Equal(new DateOnly(2026, 6, 1), game.ReleaseDate);
    }

    [Fact]
    public void Update_WithInvalidPrice_ShouldThrowDomainException()
    {
        var game = new Game("Original", "Descrição", "Ação", 10m);

        Assert.Throws<DomainException>(() => game.Update("Original", "Descrição", "Ação", -1m, null));
    }
}
