# DGII Taxpayers API

[![CI](https://github.com/JoseVidal-2295/TaxPayersDGII/actions/workflows/ci.yml/badge.svg)](https://github.com/JoseVidal-2295/TaxPayersDGII/actions/workflows/ci.yml)

REST API to look up taxpayers registered with the Dominican Republic tax authority
(Dirección General de Impuestos Internos, DGII) by RNC, cédula or name. It is useful for
validating customer and supplier IDs before issuing invoices.

The data comes from the taxpayer list that the DGII publishes as a public download
(`DGII_RNC.zip`). The API loads it into memory at startup and refreshes it once a day.

## Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/taxpayers/{id}` | Taxpayer by RNC (9 digits) or cédula (11 digits). Hyphens are ignored and the check digit is validated. |
| `GET` | `/api/taxpayers?name={text}&page=1&pageSize=20` | Paged search by legal or commercial name (at least 3 characters). |
| `GET` | `/health` | Health check, including whether the registry has been loaded. |
| `GET` | `/swagger` | Interactive OpenAPI documentation. |

Example:

```http
GET /api/taxpayers/1-01-00001-5
```

```json
{
  "id": "101000015",
  "idType": "Rnc",
  "name": "ACME COMERCIAL SRL",
  "commercialName": "ACME",
  "economicActivity": "VENTA AL POR MAYOR DE ALIMENTOS",
  "startDate": "1997-02-14",
  "status": "ACTIVO",
  "paymentRegime": "NORMAL"
}
```

Errors are returned as RFC 7807 problem details: `400` for an invalid ID or query, `404`
when the taxpayer is not registered and `503` while the registry is still loading.

## Design

```
src/
├── TaxPayers.Core   ID validation, DGII file parser, in-memory registry, background loader
└── TaxPayers.Api    ASP.NET Core minimal API, Swagger, health checks
tests/
└── TaxPayers.Tests  Unit tests and WebApplicationFactory integration tests
```

- **Check-digit validation** for RNC (modulus 11) and cédula (Luhn) before searching.
- **Immutable snapshot.** Each reload builds a new `FrozenDictionary` and swaps it atomically,
  so requests never see a half-loaded registry and reads need no locks.
- **Resilient refresh.** A `BackgroundService` reloads the list on a schedule; if a refresh
  fails, the API keeps serving the previous data and logs the error.
- **Tolerant parser.** Malformed lines in the source file are counted and skipped instead of
  aborting the import. The file is read as Latin-1, the encoding used by the DGII.

## Running locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet run --project src/TaxPayers.Api
```

Then open `http://localhost:5080/swagger`. On the first run the API downloads the list from
the DGII, which can take a minute. To work offline, extract `DGII_RNC.TXT` to
`src/TaxPayers.Api/data/` and it will be used instead.

Configuration (`appsettings.json`):

| Setting | Default | Description |
|---|---|---|
| `DgiiRegistry:FilePath` | `data/DGII_RNC.TXT` | Local copy of the list, used when the file exists |
| `DgiiRegistry:DownloadUrl` | DGII public download | Zip file downloaded when there is no local copy |
| `DgiiRegistry:RefreshInterval` | `1.00:00:00` | How often the list is reloaded |

### Docker

```bash
docker build -t taxpayers-api .
docker run -p 8080:8080 taxpayers-api
```

### Tests

```bash
dotnet test
```

The tests use a small fictional file in the same layout as the DGII list and do not need
network access.
