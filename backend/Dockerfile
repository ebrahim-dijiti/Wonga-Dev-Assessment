# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files first to leverage Docker layer caching for restore.
COPY src/UserAuth.Domain/UserAuth.Domain.csproj                   src/UserAuth.Domain/
COPY src/UserAuth.Application/UserAuth.Application.csproj         src/UserAuth.Application/
COPY src/UserAuth.Infrastructure/UserAuth.Infrastructure.csproj   src/UserAuth.Infrastructure/
COPY src/UserAuth.Api/UserAuth.Api.csproj                         src/UserAuth.Api/
RUN dotnet restore src/UserAuth.Api/UserAuth.Api.csproj

# Copy the rest of the source and publish a self-contained release build.
COPY src/ src/
RUN dotnet publish src/UserAuth.Api/UserAuth.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "UserAuth.Api.dll"]
