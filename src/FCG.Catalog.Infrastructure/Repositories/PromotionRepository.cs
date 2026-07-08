using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FCG.Catalog.Infrastructure.Repositories;

public class PromotionRepository : IPromotionRepository
{
    private readonly CatalogDbContext _context;

    public PromotionRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public Task<Promotion?> GetByIdAsync(Guid id) =>
        _context.Promotions.FirstOrDefaultAsync(promotion => promotion.Id == id);

    public async Task<IReadOnlyList<Promotion>> GetAllAsync() =>
        await _context.Promotions.AsNoTracking()
            .OrderByDescending(promotion => promotion.StartsAtUtc)
            .ToListAsync();

    public Task<Promotion?> GetBestActiveByGameAsync(Guid gameId, DateTime utcNow) =>
        _context.Promotions.AsNoTracking()
            .Where(promotion => promotion.GameId == gameId
                && promotion.StartsAtUtc <= utcNow
                && promotion.EndsAtUtc >= utcNow)
            .OrderByDescending(promotion => promotion.DiscountPercentage)
            .FirstOrDefaultAsync();

    public async Task AddAsync(Promotion promotion)
    {
        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Promotion promotion)
    {
        _context.Promotions.Remove(promotion);
        await _context.SaveChangesAsync();
    }
}
