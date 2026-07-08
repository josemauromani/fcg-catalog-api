using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.DTOs.Games;

public record GameResponse(
    Guid Id,
    string Title,
    string Description,
    string Genre,
    decimal Price,
    DateOnly? ReleaseDate,
    DateTime CreatedAt)
{
    public static GameResponse FromEntity(Game game) =>
        new(game.Id, game.Title, game.Description, game.Genre, game.Price, game.ReleaseDate, game.CreatedAt);
}
