FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ECommerce.API/ECommerce.API.csproj                       ECommerce.API/
COPY ECommerce.Application/ECommerce.Application.csproj       ECommerce.Application/
COPY ECommerce.Infrastructure/ECommerce.Infrastructure.csproj ECommerce.Infrastructure/
COPY ECommerce.Domain/ECommerce.Domain.csproj                 ECommerce.Domain/
RUN dotnet restore ECommerce.API/ECommerce.API.csproj

COPY ECommerce.API/            ECommerce.API/
COPY ECommerce.Application/    ECommerce.Application/
COPY ECommerce.Infrastructure/ ECommerce.Infrastructure/
COPY ECommerce.Domain/         ECommerce.Domain/

RUN dotnet publish ECommerce.API/ECommerce.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN apt-get update \
 && apt-get install -y --no-install-recommends libfontconfig1 \
 && rm -rf /var/lib/apt/lists/*

RUN mkdir -p /app/storage && chown "$APP_UID" /app/storage

ENV ASPNETCORE_HTTP_PORTS=8080 \
    FileStorage__RootPath=/app/storage

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "ECommerce.API.dll"]