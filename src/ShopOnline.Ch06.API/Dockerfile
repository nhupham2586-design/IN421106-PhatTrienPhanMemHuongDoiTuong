# ── Stage 1: build (co SDK, nang) ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Chep .csproj truoc de Docker cache buoc restore
COPY ["src/ShopOnline.Ch06.API/ShopOnline.Ch06.API.csproj", "src/ShopOnline.Ch06.API/"]
COPY ["src/ShopOnline.Ch06.Application/ShopOnline.Ch06.Application.csproj", "src/ShopOnline.Ch06.Application/"]
COPY ["src/ShopOnline.Ch06.Domain/ShopOnline.Ch06.Domain.csproj", "src/ShopOnline.Ch06.Domain/"]
COPY ["src/ShopOnline.Ch06.Infrastructure/ShopOnline.Ch06.Infrastructure.csproj", "src/ShopOnline.Ch06.Infrastructure/"]
RUN dotnet restore "src/ShopOnline.Ch06.API/ShopOnline.Ch06.API.csproj"

COPY src/ src/
RUN dotnet publish "src/ShopOnline.Ch06.API/ShopOnline.Ch06.API.csproj" \
    -c Release -o /app/publish --no-restore

# ── Stage 2: runtime (chi aspnet, nhe < 200 MB) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ShopOnline.Ch06.API.dll"]
