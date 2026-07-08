using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Domain.Entities;
using FCG.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FCG.Catalog.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly CatalogDbContext _context;

    public GameRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public Task<Game?> GetByIdAsync(Guid id) =>
        _context.Games.FirstOrDefaultAsync(game => game.Id == id);

    public async Task<IReadOnlyList<Game>> GetAllAsync() =>
        await _context.Games.AsNoTracking().OrderBy(game => game.Title).ToListAsync();

    public Task<bool> TitleExistsAsync(string title, Guid? exceptId = null)
    {
        var normalizedTitle = title.Trim().ToLower();
        return _context.Games.AnyAsync(game =>
            game.Title.ToLower() == normalizedTitle
            && (exceptId == null || game.Id != exceptId));
    }

    public async Task AddAsync(Game game)
    {
        _context.Games.Add(game);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Game game)
    {
        _context.Games.Update(game);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Game game)
    {
        _context.Games.Remove(game);
        await _context.SaveChangesAsync();
    }
}
