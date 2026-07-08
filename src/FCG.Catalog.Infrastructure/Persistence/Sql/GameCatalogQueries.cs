using Dapper;
using FCG.Catalog.Application.DTOs.Games;
using FCG.Catalog.Application.Interfaces;

namespace FCG.Catalog.Infrastructure.Persistence.Sql;

/// <summary>
/// Consultas de catálogo com Dapper: SQL otimizado com JOIN LATERAL para
/// resolver a melhor promoção vigente de cada jogo em uma única ida ao banco.
/// </summary>
public class GameCatalogQueries : IGameCatalogQueries
{
    private readonly ISqlConnectionFactory _connectionFactory;

    private const string CatalogSql = """
        SELECT g."Id",
               g."Title",
               g."Genre",
               g."Price",
               p."DiscountPercentage",
               COALESCE(ROUND(g."Price" * (1 - p."DiscountPercentage" / 100.0), 2), g."Price") AS "CurrentPrice",
               p."EndsAtUtc" AS "PromotionEndsAtUtc"
        FROM "Games" AS g
        LEFT JOIN LATERAL (
            SELECT pr."DiscountPercentage", pr."EndsAtUtc"
            FROM "Promotions" AS pr
            WHERE pr."GameId" = g."Id"
              AND pr."StartsAtUtc" <= @UtcNow
              AND pr."EndsAtUtc" >= @UtcNow
            ORDER BY pr."DiscountPercentage" DESC
            LIMIT 1
        ) AS p ON TRUE
        ORDER BY g."Title"
        """;

    public GameCatalogQueries(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<GameCatalogItem>> GetCatalogAsync(DateTime utcNow)
    {
        using var connection = _connectionFactory.CreateConnection();
        var items = await connection.QueryAsync<GameCatalogItem>(CatalogSql, new { UtcNow = utcNow });
        return items.ToList();
    }
}
