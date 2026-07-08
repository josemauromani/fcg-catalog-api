using FCG.Catalog.Application.DTOs.Library;
using FCG.Catalog.Application.Interfaces;

namespace FCG.Catalog.Application.Services;

/// <summary>
/// Consulta da biblioteca do usuário. A compra não adiciona mais o jogo
/// diretamente: ela vira um pedido (OrderService) e a biblioteca só é
/// atualizada quando o pagamento é aprovado.
/// </summary>
public class LibraryService
{
    private readonly ILibraryRepository _library;

    public LibraryService(ILibraryRepository library)
    {
        _library = library;
    }

    public async Task<IReadOnlyList<AcquiredGameResponse>> GetLibraryAsync(Guid userId)
    {
        var acquiredGames = await _library.GetByUserAsync(userId);

        return acquiredGames
            .Select(acquired => new AcquiredGameResponse(
                acquired.GameId,
                acquired.Game?.Title ?? string.Empty,
                acquired.Game?.Genre ?? string.Empty,
                acquired.PricePaid,
                acquired.CreatedAt))
            .ToList();
    }
}
