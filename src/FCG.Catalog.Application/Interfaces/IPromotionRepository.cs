using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.Interfaces;

public interface IPromotionRepository
{
    Task<Promotion?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Promotion>> GetAllAsync();
    Task<Promotion?> GetBestActiveByGameAsync(Guid gameId, DateTime utcNow);
    Task AddAsync(Promotion promotion);
    Task RemoveAsync(Promotion promotion);
}
