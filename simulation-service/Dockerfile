# ---- build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project files first so restore is cached independently of source
# changes. Restore the API project (and its references) only — the test project
# is not part of the runtime image.
COPY src/SimulationService.Domain/SimulationService.Domain.csproj src/SimulationService.Domain/
COPY src/SimulationService.Application/SimulationService.Application.csproj src/SimulationService.Application/
COPY src/SimulationService.Infrastructure/SimulationService.Infrastructure.csproj src/SimulationService.Infrastructure/
COPY src/SimulationService.Api/SimulationService.Api.csproj src/SimulationService.Api/
RUN dotnet restore src/SimulationService.Api/SimulationService.Api.csproj

COPY . ./
RUN dotnet publish src/SimulationService.Api/SimulationService.Api.csproj -c Release -o /app --no-restore

# ---- runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_URLS=http://+:5080
EXPOSE 5080

ENTRYPOINT ["dotnet", "SimulationService.Api.dll"]
