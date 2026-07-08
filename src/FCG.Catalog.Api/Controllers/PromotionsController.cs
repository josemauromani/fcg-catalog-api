using FCG.Catalog.Application.DTOs.Promotions;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Catalog.Api.Controllers;

[ApiController]
[Route("api/promotions")]
[Authorize(Roles = nameof(UserRole.Administrator))]
public class PromotionsController : ControllerBase
{
    private readonly PromotionService _promotionService;

    public PromotionsController(PromotionService promotionService)
    {
        _promotionService = promotionService;
    }

    /// <summary>Cria uma promoção para um jogo (somente administradores).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PromotionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(CreatePromotionRequest request)
    {
        var promotion = await _promotionService.CreateAsync(request);
        return Created($"/api/promotions/{promotion.Id}", promotion);
    }

    /// <summary>Lista todas as promoções (somente administradores).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PromotionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() =>
        Ok(await _promotionService.GetAllAsync());

    /// <summary>Remove uma promoção (somente administradores).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid id)
    {
        await _promotionService.RemoveAsync(id);
        return NoContent();
    }
}
