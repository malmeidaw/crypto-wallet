FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY hedix.sln ./
COPY wallet/wallet.csproj ./wallet/
COPY WalletTests/WalletTests.csproj ./WalletTests/

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY wallet/ ./wallet/
COPY WalletTests/ ./WalletTests/

# Build and publish the application
WORKDIR /src/wallet
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Create a non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser
USER appuser

ENTRYPOINT ["dotnet", "wallet.dll"]