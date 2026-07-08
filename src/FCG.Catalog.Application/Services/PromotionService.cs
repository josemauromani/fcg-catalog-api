using FCG.Catalog.Application.DTOs.Promotions;
using FCG.Catalog.Application.Exceptions;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.Services;

public class PromotionService
{
    private readonly IPromotionRepository _promotions;
    private readonly IGameRepository _games;

    public PromotionService(IPromotionRepository promotions, IGameRepository games)
    {
        _promotions = promotions;
        _games = games;
    }

    public async Task<PromotionResponse> CreateAsync(CreatePromotionRequest request)
    {
        var game = await _games.GetByIdAsync(request.GameId)
            ?? throw new NotFoundException($"Jogo '{request.GameId}' não encontrado.");

        var promotion = new Promotion(game.Id, request.DiscountPercentage, request.StartsAt, request.EndsAt);
        await _promotions.AddAsync(promotion);

        return PromotionResponse.FromEntity(promotion);
    }

    public async Task<IReadOnlyList<PromotionResponse>> GetAllAsync()
    {
        var promotions = await _promotions.GetAllAsync();
        return promotions.Select(PromotionResponse.FromEntity).ToList();
    }

    public async Task RemoveAsync(Guid id)
    {
        var promotion = await _promotions.GetByIdAsync(id)
            ?? throw new NotFoundException($"Promoção '{id}' não encontrada.");

        await _promotions.RemoveAsync(promotion);
    }
}
