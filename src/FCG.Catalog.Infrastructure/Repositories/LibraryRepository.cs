using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FCG.Catalog.Infrastructure.Repositories;

public class LibraryRepository : ILibraryRepository
{
    private readonly CatalogDbContext _context;

    public LibraryRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public Task<bool> UserOwnsGameAsync(Guid userId, Guid gameId) =>
        _context.AcquiredGames.AnyAsync(acquired =>
            acquired.UserId == userId && acquired.GameId == gameId);

    public async Task<IReadOnlyList<AcquiredGame>> GetByUserAsync(Guid userId) =>
        await _context.AcquiredGames.AsNoTracking()
            .Include(acquired => acquired.Game)
            .Where(acquired => acquired.UserId == userId)
            .OrderByDescending(acquired => acquired.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(AcquiredGame acquiredGame)
    {
        _context.AcquiredGames.Add(acquiredGame);
        await _context.SaveChangesAsync();
    }
}
