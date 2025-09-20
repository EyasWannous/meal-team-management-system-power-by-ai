# Use the official .NET 9 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use the official .NET 9 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files
COPY ["src/MEALTeam.HttpApi.Host/MEALTeam.HttpApi.Host.csproj", "src/MEALTeam.HttpApi.Host/"]
COPY ["src/MEALTeam.Application/MEALTeam.Application.csproj", "src/MEALTeam.Application/"]
COPY ["src/MEALTeam.Domain/MEALTeam.Domain.csproj", "src/MEALTeam.Domain/"]
COPY ["src/MEALTeam.Domain.Shared/MEALTeam.Domain.Shared.csproj", "src/MEALTeam.Domain.Shared/"]
COPY ["src/MEALTeam.Application.Contracts/MEALTeam.Application.Contracts.csproj", "src/MEALTeam.Application.Contracts/"]
COPY ["src/MEALTeam.EntityFrameworkCore/MEALTeam.EntityFrameworkCore.csproj", "src/MEALTeam.EntityFrameworkCore/"]
COPY ["src/MEALTeam.HttpApi/MEALTeam.HttpApi.csproj", "src/MEALTeam.HttpApi/"]
COPY ["common.props", "common.props"]

# Restore NuGet packages
RUN dotnet restore "src/MEALTeam.HttpApi.Host/MEALTeam.HttpApi.Host.csproj"

# Copy the source code
COPY . .
WORKDIR "/src/src/MEALTeam.HttpApi.Host"

# Build the application
RUN dotnet build "MEALTeam.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish the application
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "MEALTeam.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage/image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create a non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "MEALTeam.HttpApi.Host.dll"]
