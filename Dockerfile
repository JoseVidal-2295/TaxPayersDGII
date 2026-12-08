FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/TaxPayers.Core/TaxPayers.Core.csproj src/TaxPayers.Core/
COPY src/TaxPayers.Api/TaxPayers.Api.csproj src/TaxPayers.Api/
RUN dotnet restore src/TaxPayers.Api/TaxPayers.Api.csproj

COPY src/ src/
RUN dotnet publish src/TaxPayers.Api/TaxPayers.Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app

ENTRYPOINT ["dotnet", "TaxPayers.Api.dll"]
