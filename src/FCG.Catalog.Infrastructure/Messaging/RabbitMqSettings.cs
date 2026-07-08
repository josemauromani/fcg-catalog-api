namespace FCG.Catalog.Infrastructure.Messaging;

public class RabbitMqSettings
{
    public const string SectionName = "RabbitMq";

    public string Host { get; set; } = "localhost";
    public ushort Port { get; set; } = 5672;
    public string VirtualHost { get; set; } = "/";
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";

    /// <summary>Prefixo das filas deste serviço (evita colisão de filas entre
    /// consumers de mesmo nome em serviços diferentes).</summary>
    public string EndpointPrefix { get; set; } = "catalog";
}
