using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Domain.Enums;
using FCG.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FCG.Catalog.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly CatalogDbContext _context;

    public OrderRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public Task<Order?> GetByIdAsync(Guid id) =>
        _context.Orders.FirstOrDefaultAsync(order => order.Id == id);

    public async Task<IReadOnlyList<Order>> GetByUserAsync(Guid userId) =>
        await _context.Orders.AsNoTracking()
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();

    public Task<bool> HasPendingOrderAsync(Guid userId, Guid gameId) =>
        _context.Orders.AnyAsync(order =>
            order.UserId == userId
            && order.GameId == gameId
            && order.Status == OrderStatus.Pending);

    public async Task AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }
}
