using System.Text;
using System.Text.Json.Serialization;
using FCG.Catalog.Api.Consumers;
using FCG.Catalog.Api.Middleware;
using FCG.Catalog.Application.Interfaces;
using FCG.Catalog.Application.Services;
using FCG.Catalog.Infrastructure.Messaging;
using FCG.Catalog.Infrastructure.Persistence;
using FCG.Catalog.Infrastructure.Persistence.Sql;
using FCG.Catalog.Infrastructure.Repositories;
using FCG.Catalog.Infrastructure.Security;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando o microsserviço de Catálogo (FCG.Catalog.Api)");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration));

    builder.Services.AddControllers().AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "FCG Catalog API",
            Version = "v1",
            Description = "Microsserviço de catálogo: CRUD de jogos, promoções, compra (pedidos) e biblioteca — Tech Challenge Fase 2."
        });
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "Token JWT emitido pelo microsserviço de Usuários (/api/auth/login).",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                Array.Empty<string>()
            }
        });
    });

    builder.Services.AddDbContext<CatalogDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("CatalogDb")));

    // Consultas de alta performance com Dapper sobre o PostgreSQL (catálogo)
    builder.Services.AddSingleton<ISqlConnectionFactory>(_ =>
        new NpgsqlConnectionFactory(builder.Configuration.GetConnectionString("CatalogDb")!));

    // Mensageria (RabbitMQ via MassTransit): publica OrderPlacedEvent e
    // consome PaymentProcessedEvent para concluir o fluxo de compra
    var rabbitSection = builder.Configuration.GetSection(RabbitMqSettings.SectionName);
    builder.Services.Configure<RabbitMqSettings>(rabbitSection);
    var rabbitSettings = rabbitSection.Get<RabbitMqSettings>() ?? new RabbitMqSettings();

    builder.Services.AddMassTransit(bus =>
    {
        bus.SetEndpointNameFormatter(
            new KebabCaseEndpointNameFormatter(rabbitSettings.EndpointPrefix, includeNamespace: false));
        bus.AddConsumer<PaymentProcessedEventConsumer>();

        bus.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(rabbitSettings.Host, rabbitSettings.Port, rabbitSettings.VirtualHost, host =>
            {
                host.Username(rabbitSettings.Username);
                host.Password(rabbitSettings.Password);
            });

            cfg.UseMessageRetry(retry => retry.Intervals(
                TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15)));

            cfg.ConfigureEndpoints(context);
        });
    });
    builder.Services.AddScoped<IEventPublisher, MassTransitEventPublisher>();

    builder.Services.AddScoped<IGameRepository, GameRepository>();
    builder.Services.AddScoped<IPromotionRepository, PromotionRepository>();
    builder.Services.AddScoped<ILibraryRepository, LibraryRepository>();
    builder.Services.AddScoped<IOrderRepository, OrderRepository>();
    builder.Services.AddScoped<IGameCatalogQueries, GameCatalogQueries>();
    builder.Services.AddScoped<GameService>();
    builder.Services.AddScoped<PromotionService>();
    builder.Services.AddScoped<LibraryService>();
    builder.Services.AddScoped<OrderService>();

    // Validação do JWT emitido pelo microsserviço de Usuários (mesma chave
    // simétrica, compartilhada via configuração/Secret). O Catálogo não emite token.
    var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
    builder.Services.Configure<JwtSettings>(jwtSection);
    var jwtSettings = jwtSection.Get<JwtSettings>()
        ?? throw new InvalidOperationException("Configuração 'Jwt' ausente.");

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        });
    builder.Services.AddAuthorization();

    builder.Services.AddHealthChecks();

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await MigrateWithRetryAsync(dbContext, app.Logger);
    }

    app.UseSerilogRequestLogging();
    app.UseMiddleware<ErrorHandlingMiddleware>();

    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "FCG Catalog API v1"));

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    app.MapHealthChecks("/health");

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "O microsserviço de Catálogo encerrou inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}

// No Kubernetes não há ordem garantida de subida dos Pods: aguarda o banco
// ficar disponível em vez de derrubar o serviço no primeiro erro de conexão.
static async Task MigrateWithRetryAsync(DbContext dbContext, Microsoft.Extensions.Logging.ILogger logger)
{
    const int maxAttempts = 12;
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            await dbContext.Database.MigrateAsync();
            return;
        }
        catch (Exception exception) when (attempt < maxAttempts)
        {
            logger.LogWarning(
                "Banco de dados indisponível (tentativa {Attempt}/{MaxAttempts}): {Message}",
                attempt, maxAttempts, exception.Message);
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }
}
