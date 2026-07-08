using FCG.Catalog.Application.DTOs.Games;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Catalog.Api.Controllers;

[ApiController]
[Route("api/games")]
[Authorize]
public class GamesController : ControllerBase
{
    private readonly GameService _gameService;

    public GamesController(GameService gameService)
    {
        _gameService = gameService;
    }

    /// <summary>Cadastra um novo jogo (somente administradores).</summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateGameRequest request)
    {
        var game = await _gameService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
    }

    /// <summary>Catálogo de jogos com o preço vigente (consulta Dapper/PostgreSQL).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GameCatalogItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCatalog() =>
        Ok(await _gameService.GetCatalogAsync());

    /// <summary>Consulta um jogo pelo identificador.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id) =>
        Ok(await _gameService.GetByIdAsync(id));

    /// <summary>Atualiza um jogo (somente administradores).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, UpdateGameRequest request) =>
        Ok(await _gameService.UpdateAsync(id, request));

    /// <summary>Remove um jogo (somente administradores).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid id)
    {
        await _gameService.RemoveAsync(id);
        return NoContent();
    }
}
