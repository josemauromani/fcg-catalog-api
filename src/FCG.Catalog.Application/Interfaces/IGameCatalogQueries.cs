using FCG.Catalog.Application.DTOs.Games;

namespace FCG.Catalog.Application.Interfaces;

/// <summary>
/// Consultas de leitura de alta performance do catálogo (implementadas com Dapper).
/// </summary>
public interface IGameCatalogQueries
{
    Task<IReadOnlyList<GameCatalogItem>> GetCatalogAsync(DateTime utcNow);
}
