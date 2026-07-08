namespace FCG.Catalog.Application.DTOs.Games;

public record CreateGameRequest(
    string Title,
    string Description,
    string Genre,
    decimal Price,
    DateOnly? ReleaseDate);
