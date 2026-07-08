namespace FCG.Catalog.Application.DTOs.Games;

public record UpdateGameRequest(
    string Title,
    string Description,
    string Genre,
    decimal Price,
    DateOnly? ReleaseDate);
