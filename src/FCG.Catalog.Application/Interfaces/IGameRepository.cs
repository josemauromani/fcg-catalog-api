using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.Interfaces;

public interface IGameRepository
{
    Task<Game?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Game>> GetAllAsync();
    Task<bool> TitleExistsAsync(string title, Guid? exceptId = null);
    Task AddAsync(Game game);
    Task UpdateAsync(Game game);
    Task RemoveAsync(Game game);
}
