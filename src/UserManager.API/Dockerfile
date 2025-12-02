FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/UserManager.API/UserManager.API.csproj", "src/UserManager.API/"]
COPY ["src/UserManager.Application/UserManager.Application.csproj", "src/UserManager.Application/"]
COPY ["src/UserManager.Domain/UserManager.Domain.csproj", "src/UserManager.Domain/"]
COPY ["src/UserManager.Infrastructure/UserManager.Infrastructure.csproj", "src/UserManager.Infrastructure/"]
RUN dotnet restore "./src/UserManager.API/UserManager.API.csproj"
COPY . .
WORKDIR "/src/src/UserManager.API"
RUN dotnet build "./UserManager.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./UserManager.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserManager.API.dll"]
