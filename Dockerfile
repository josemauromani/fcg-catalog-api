FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restaura primeiro só os .csproj para aproveitar o cache de camadas
COPY src/FCG.Contracts/FCG.Contracts.csproj src/FCG.Contracts/
COPY src/FCG.Catalog.Domain/FCG.Catalog.Domain.csproj src/FCG.Catalog.Domain/
COPY src/FCG.Catalog.Application/FCG.Catalog.Application.csproj src/FCG.Catalog.Application/
COPY src/FCG.Catalog.Infrastructure/FCG.Catalog.Infrastructure.csproj src/FCG.Catalog.Infrastructure/
COPY src/FCG.Catalog.Api/FCG.Catalog.Api.csproj src/FCG.Catalog.Api/
RUN dotnet restore src/FCG.Catalog.Api/FCG.Catalog.Api.csproj

COPY src/ src/
RUN dotnet publish src/FCG.Catalog.Api/FCG.Catalog.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "FCG.Catalog.Api.dll"]
