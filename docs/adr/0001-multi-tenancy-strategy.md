# ADR-001 — Multi-tenancy Strategy

**Status:** Accepted (not implemented)  
**Date:** 2026-11-28

## Context
SlotEngine targets independent professionals and small service businesses. One user may participate in multiple businesses with distinct roles. Data must remain isolated while keeping initial operational costs manageable.

## Decision
Use PostgreSQL with a shared database and shared schema. Tenant-owned data carries BusinessId. User identity is independent of businesses; BusinessMembership associates user, business and role. Platform roles are separate.

## Alternatives and rationale
Database per tenant improves physical separation and individual recovery but complicates provisioning and migrations. Schema per tenant offers intermediate separation but increases schema lifecycle complexity. Shared schema simplifies provisioning, migrations and maintenance at the cost of more demanding logical isolation.

## Security requirements
- Authenticate identity, validate active membership and operation permission; never trust a client-supplied BusinessId alone.
- Resolve authorized tenant context and scope all reads, writes, aggregates and raw SQL.
- Prevent cross-tenant relationships with suitable constraints; test unauthorized access.
- Create Business and initial Owner membership atomically; preserve existing user and businesses on failure.
- Restrict public access to explicitly published information; separate privileged support access.

## Consequences and open design
Shared infrastructure increases blast radius and complicates tenant-level restore. Tenant context resolution, EF Core filters, constraints, possible PostgreSQL RLS and exceptional platform/support access remain to be designed. RLS does not replace application authorization. Implement incrementally starting HU-001.

Related: [Architecture](../ARCHITECTURE.md), [Product](../PRODUCT.md), [Roadmap](../ROADMAP.md).
