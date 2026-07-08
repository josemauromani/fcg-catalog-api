using FCG.Catalog.Domain.Entities;

namespace FCG.Catalog.Application.Interfaces;

public interface ILibraryRepository
{
    Task<bool> UserOwnsGameAsync(Guid userId, Guid gameId);
    Task<IReadOnlyList<AcquiredGame>> GetByUserAsync(Guid userId);
    Task AddAsync(AcquiredGame acquiredGame);
}
