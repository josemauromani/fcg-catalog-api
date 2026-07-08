using System.Security.Claims;
using FCG.Catalog.Application.DTOs.Orders;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Catalog.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Lista os pedidos de compra do usuário autenticado.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyOrders() =>
        Ok(await _orderService.GetMyOrdersAsync(GetAuthenticatedUserId()));

    /// <summary>Consulta o status de um pedido de compra.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id) =>
        Ok(await _orderService.GetByIdAsync(id, GetAuthenticatedUserId(), IsAdministrator()));

    private Guid GetAuthenticatedUserId()
    {
        var subject = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(subject!);
    }

    private bool IsAdministrator() => User.IsInRole(nameof(UserRole.Administrator));
}
