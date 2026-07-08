using FCG.Catalog.Application.DTOs.Games;
using FCG.Catalog.Application.Exceptions;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.Services;

public class GameService
{
    private readonly IGameRepository _games;
    private readonly IGameCatalogQueries _catalogQueries;

    public GameService(IGameRepository games, IGameCatalogQueries catalogQueries)
    {
        _games = games;
        _catalogQueries = catalogQueries;
    }

    public async Task<GameResponse> CreateAsync(CreateGameRequest request)
    {
        var game = new Game(request.Title, request.Description, request.Genre, request.Price, request.ReleaseDate);

        if (await _games.TitleExistsAsync(game.Title))
        {
            throw new ConflictException($"Já existe um jogo cadastrado com o título '{game.Title}'.");
        }

        await _games.AddAsync(game);

        return GameResponse.FromEntity(game);
    }

    public async Task<GameResponse> UpdateAsync(Guid id, UpdateGameRequest request)
    {
        var game = await GetGameOrThrowAsync(id);

        if (await _games.TitleExistsAsync(request.Title.Trim(), exceptId: id))
        {
            throw new ConflictException($"Já existe um jogo cadastrado com o título '{request.Title.Trim()}'.");
        }

        game.Update(request.Title, request.Description, request.Genre, request.Price, request.ReleaseDate);
        await _games.UpdateAsync(game);

        return GameResponse.FromEntity(game);
    }

    public async Task RemoveAsync(Guid id)
    {
        var game = await GetGameOrThrowAsync(id);
        await _games.RemoveAsync(game);
    }

    public async Task<GameResponse> GetByIdAsync(Guid id) =>
        GameResponse.FromEntity(await GetGameOrThrowAsync(id));

    public Task<IReadOnlyList<GameCatalogItem>> GetCatalogAsync() =>
        _catalogQueries.GetCatalogAsync(DateTime.UtcNow);

    private async Task<Game> GetGameOrThrowAsync(Guid id) =>
        await _games.GetByIdAsync(id)
        ?? throw new NotFoundException($"Jogo '{id}' não encontrado.");
}
