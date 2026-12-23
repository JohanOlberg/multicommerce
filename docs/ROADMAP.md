# MultiCommerce delivery roadmap

The project is developed incrementally around retailer workflows. The immediate priority is an independently testable, end-to-end catalog slice.

| Milestone | Status | Completion criteria |
|---|---|---|
| Catalog domain foundation | Implemented | Product lifecycle and validation, xUnit domain tests, create use case and repository contract present |
| Catalog vertical slice | Next | PostgreSQL persistence, EF Core migrations, API create/read/update endpoints, integration tests and documented local startup |
| Variants and inventory | Planned | Model configurable product variations and inventory per variant; verify stock invariants |
| Administration | Planned | Retailer can manage products and stock through the React interface |
| Storefront | Planned | Customer can browse retailer-specific catalog and select available products |
| Checkout and order lifecycle | Planned | Define order creation, stock reservation, payment confirmation and fulfilment status |
| Retailer rollout | Planned | Repeatable single-tenant deployments, automated quality checks, backups and retailer-specific configuration validated |

Each milestone is considered complete only when its end-to-end behavior is demonstrated and relevant tests pass. Planned technologies and payment options are not yet implemented features.
