# ADR-006 — Progressive Hexagonal Architecture

**Status:** Accepted (structural foundation implemented; functional adapters pending)  
**Date:** 2026-11-28

## Context
SlotEngine is a modular monolith with ASP.NET Core, Next.js and PostgreSQL. Business rules must remain testable without coupling them unnecessarily to frameworks or external providers.

## Decision
Adopt ports and adapters progressively within the modular monolith. Domain holds business invariants; Application orchestrates use cases and defines necessary ports; API/Presentation adapts inbound requests; Infrastructure implements outbound persistence and external integrations. The host composes dependencies. Core code must not depend on infrastructure implementations. Organize delivery by vertical slices, with enabling technical tasks when justified.

## Alternatives
Direct framework coupling is simpler initially but makes substitution and isolated tests harder. A fully layered/project-per-module structure up front adds speculative complexity. Microservices add deployment and distributed consistency costs not justified now.

## Consequences
Introduce abstractions only for genuine boundaries. Preserve atomic business creation and initial membership. Test core behavior using test doubles only in tests; no production authentication bypass. Verify project references, existing build/tests and module boundaries in SLOT-014; exact project layout and contracts remain pending. Google OIDC is the first provider, not an exclusive identity model; authentication/session pattern remains ADR-002 work.

Related: [Architecture](../ARCHITECTURE.md), [ADR-001](0001-multi-tenancy-strategy.md).

## Implementation update — 2026-11-30
SLOT-014 merged in PR #20 (`90cd0b9`). Four backend projects: API → Application and Infrastructure; Infrastructure → Application; Application → Domain; Domain → none. IntegrationTests → API. All five projects build, two existing tests pass. Functional ports and adapters remain pending.
