# FCG Catalog API — Microsserviço de Catálogo

Microsserviço da **FIAP Cloud Games (Tech Challenge Fase 2)** responsável pelo **CRUD de jogos, promoções, biblioteca do usuário e por iniciar o fluxo de compra** (orientado a eventos).

API em **.NET 8** com DDD em camadas, PostgreSQL (EF Core + migrations, consultas de catálogo com **Dapper**) e mensageria com **RabbitMQ/MassTransit**. Valida o JWT emitido pelo microsserviço de Usuários (mesma chave simétrica via Secret) — não emite tokens.

## Fluxo de compra (saga orientada a eventos)

1. `POST /api/library/games/{gameId}` cria um pedido (`Order`) com status **Pending**, calcula o preço vigente (promoções) e publica **`OrderPlacedEvent`** → responde **202 Accepted** com o pedido.
2. O PaymentsAPI processa o pagamento e publica **`PaymentProcessedEvent`**.
3. Este serviço consome o resultado: **Approved** → jogo entra na biblioteca; **Rejected** → pedido marcado como rejeitado (com o motivo).
4. O status pode ser acompanhado em `GET /api/orders/{id}`.

Os consumers são **idempotentes**: eventos duplicados (entrega at-least-once) são ignorados, e a biblioteca tem índice único `(UserId, GameId)`.

## Eventos

| Evento | Direção | Quando |
|---|---|---|
| `OrderPlacedEvent` | **Publica** | Ao iniciar uma compra (pedido Pending) |
| `PaymentProcessedEvent` | **Consome** | Conclui o pedido (biblioteca se aprovado) |

## Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/games` | Admin | Cadastrar jogo |
| GET | `/api/games` | Autenticado | Catálogo com preço vigente (**Dapper**, JOIN LATERAL de promoções) |
| GET | `/api/games/{id}` | Autenticado | Detalhe do jogo |
| PUT / DELETE | `/api/games/{id}` | Admin | Atualizar / remover jogo |
| POST | `/api/promotions` | Admin | Criar promoção |
| GET | `/api/promotions` | Admin | Listar promoções |
| DELETE | `/api/promotions/{id}` | Admin | Remover promoção |
| POST | `/api/library/games/{gameId}` | Autenticado | **Comprar jogo** → 202 + pedido Pending |
| GET | `/api/library` | Autenticado | Minha biblioteca |
| GET | `/api/orders` | Autenticado | Meus pedidos |
| GET | `/api/orders/{id}` | Autenticado | Status de um pedido (admin enxerga todos) |
| GET | `/health` | Público | Health check |

Swagger em `/swagger`.

## Variáveis de ambiente

| Variável | Descrição | Default (dev) |
|---|---|---|
| `ConnectionStrings__CatalogDb` | Connection string do PostgreSQL (banco `fcg_catalog`) | `Host=localhost;Port=5432;Database=fcg_catalog;...` |
| `RabbitMq__Host` / `RabbitMq__Port` / `RabbitMq__VirtualHost` | Endereço do broker | `localhost` / `5672` / `/` |
| `RabbitMq__Username` / `RabbitMq__Password` | Credenciais do broker (**Secret** no k8s) | `guest` / `guest` |
| `RabbitMq__EndpointPrefix` | Prefixo das filas deste serviço | `catalog` |
| `Jwt__SecretKey` | Chave de **validação** do JWT — a mesma do UsersAPI (**Secret** no k8s) | valor de dev no `appsettings.json` |
| `Jwt__Issuer` / `Jwt__Audience` | Devem casar com o emissor (UsersAPI) | `FCG.Users.Api` / `FCG.Client` |

## Como rodar

Pelo repositório de orquestração (**fcg-orchestration**): `docker compose up -d --build`.

Isolado (exige PostgreSQL e RabbitMQ locais):

```bash
dotnet run --project src/FCG.Catalog.Api   # http://localhost:5002/swagger
dotnet test
```

## Kubernetes

Manifests em [`k8s/`](k8s/): `Deployment` (probes em `/health`), `Service` (ClusterIP `catalog-api`), `ConfigMap` e `Secret`.
