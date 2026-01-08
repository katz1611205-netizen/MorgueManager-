# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["MorgueManager.WebAPI/MorgueManager.WebAPI.csproj", "MorgueManager.WebAPI/"]
COPY ["MorgueManager.Core/MorgueManager.Core.csproj", "MorgueManager.Core/"]
COPY ["MorgueManager.Infrastructure/MorgueManager.Infrastructure.csproj", "MorgueManager.Infrastructure/"]
RUN dotnet restore "MorgueManager.WebAPI/MorgueManager.WebAPI.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/MorgueManager.WebAPI"
RUN dotnet build "MorgueManager.WebAPI.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "MorgueManager.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MorgueManager.WebAPI.dll"]
