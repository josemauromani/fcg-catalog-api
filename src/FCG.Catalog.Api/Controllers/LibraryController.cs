using System.Security.Claims;
using FCG.Catalog.Application.DTOs.Library;
using FCG.Catalog.Application.DTOs.Orders;
using FCG.Catalog.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Catalog.Api.Controllers;

[ApiController]
[Route("api/library")]
[Authorize]
public class LibraryController : ControllerBase
{
    private readonly LibraryService _libraryService;
    private readonly OrderService _orderService;

    public LibraryController(LibraryService libraryService, OrderService orderService)
    {
        _libraryService = libraryService;
        _orderService = orderService;
    }

    /// <summary>Lista os jogos adquiridos pelo usuário autenticado.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AcquiredGameResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyLibrary() =>
        Ok(await _libraryService.GetLibraryAsync(GetAuthenticatedUserId()));

    /// <summary>
    /// Inicia a compra de um jogo. O pedido é processado de forma assíncrona:
    /// acompanhe o status em /api/orders/{id} — o jogo entra na biblioteca
    /// quando o pagamento for aprovado.
    /// </summary>
    [HttpPost("games/{gameId:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Purchase(Guid gameId)
    {
        var order = await _orderService.PlaceOrderAsync(
            GetAuthenticatedUserId(), GetAuthenticatedUserEmail(), gameId);
        return Accepted($"/api/orders/{order.Id}", order);
    }

    private Guid GetAuthenticatedUserId()
    {
        var subject = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(subject!);
    }

    private string GetAuthenticatedUserEmail() =>
        User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email") ?? string.Empty;
}
