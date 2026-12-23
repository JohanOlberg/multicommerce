# MultiCommerce — Reusable e-commerce solution

A modular commerce system intended to serve real independent retailers, including clothing and 3D-printed product businesses. The goal is to reuse the commerce backend and administration across storefronts while allowing each retailer its own brand and deployment.

**Current status:** active development. The catalog domain, product creation use case, repository abstraction and unit tests are in the repository. This is not yet a deployed shop or completed checkout system.

## Technology

| Area | Technology | Status |
|---|---|---|
| Backend | C#, .NET 10, ASP.NET Core | Solution and catalog in development |
| Domain and application | Clean Architecture, domain entities, use cases | Implemented foundation |
| Tests | xUnit | Product domain tests present |
| Persistence | EF Core, PostgreSQL | Planned integration |
| Infrastructure | Docker, CI/CD | Planned |
| Administration | React, TypeScript | Planned |
| Storefront | Next.js, TypeScript | Planned |

## Engineering decisions

- **Single-tenant, repeatable deployment:** isolate each retailer's data and configuration while sharing a common codebase. This reduces the complexity of an initial multi-tenant system.
- **Explicit domain rules:** the Product entity controls changes to price, details and active status, keeping invalid states out of the domain.
- **Application use cases and repository abstraction:** separate business workflows from database implementations, enabling test doubles and later persistence integration.
- **Asynchronous repository contract with CancellationToken:** allow request cancellation to flow through the application boundary.
- **Decimal pricing:** use decimal rather than binary floating point for monetary values.
- **Unit tests:** verify product invariants and lifecycle behavior independently of HTTP and database infrastructure.
- **Separate storefronts:** planned distinction between customer-facing branding and reusable management capabilities.

## Repository structure

```text
apps/api/
  src/MultiCommerce.Domain
  src/MultiCommerce.Application
  src/MultiCommerce.Infrastructure
  src/MultiCommerce.Api
  tests/MultiCommerce.UnitTests
  tests/MultiCommerce.IntegrationTests
```

## Run the current tests

With .NET 10 SDK installed:

```sh
dotnet test apps/api/MultiCommerce.slnx
```

## Product roadmap

Catalog persistence and API endpoints; configurable variants and inventory; admin UI; customer storefront; order lifecycle and checkout; payment and shipping configuration; deployment and automated delivery checks.

These are planned capabilities. Current implementation is intentionally focused on the catalog foundation before expanding into checkout or retailer rollout.

See the [delivery roadmap and milestone completion criteria](docs/ROADMAP.md).
