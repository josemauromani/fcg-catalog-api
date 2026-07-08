using FCG.Catalog.Application.Services;
using FCG.Contracts;
using MassTransit;

namespace FCG.Catalog.Api.Consumers;

public class PaymentProcessedEventConsumer : IConsumer<PaymentProcessedEvent>
{
    private readonly OrderService _orderService;
    private readonly ILogger<PaymentProcessedEventConsumer> _logger;

    public PaymentProcessedEventConsumer(OrderService orderService, ILogger<PaymentProcessedEventConsumer> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
    {
        _logger.LogInformation("PaymentProcessedEvent recebido para o pedido {OrderId} com status {Status}",
            context.Message.OrderId, context.Message.Status);
        await _orderService.HandlePaymentResultAsync(context.Message);
    }
}
