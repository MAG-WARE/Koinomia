FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Koinonia.API/Koinonia.API.csproj", "src/Koinonia.API/"]
COPY ["src/Koinonia.Application/Koinonia.Application.csproj", "src/Koinonia.Application/"]
COPY ["src/Koinonia.Domain/Koinonia.Domain.csproj", "src/Koinonia.Domain/"]
COPY ["src/Koinonia.Infrastructure/Koinonia.Infrastructure.csproj", "src/Koinonia.Infrastructure/"]

RUN dotnet restore "src/Koinonia.API/Koinonia.API.csproj"

COPY . .

RUN dotnet publish "src/Koinonia.API/Koinonia.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Koinonia.API.dll"]
