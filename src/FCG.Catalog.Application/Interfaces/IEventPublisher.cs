namespace FCG.Catalog.Application.Interfaces;

/// <summary>
/// Publicação de eventos de integração no broker de mensageria
/// (implementado com MassTransit/RabbitMQ na Infrastructure).
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : class;
}
