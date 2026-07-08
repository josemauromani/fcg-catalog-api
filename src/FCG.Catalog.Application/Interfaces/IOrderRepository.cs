using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Order>> GetByUserAsync(Guid userId);
    Task<bool> HasPendingOrderAsync(Guid userId, Guid gameId);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
}
