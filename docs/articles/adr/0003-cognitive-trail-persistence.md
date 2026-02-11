# 3. The Cognitive Trail (Postgres JSONB)

Date: 2026-02-10

## Status
Accepted

## Context
Agents evolve. Their internal state ("Memory") changes structure faster than SQL schemas can adapt. We need a way to store "Thought" without constant migrations.

## Decision
We utilize **PostgreSQL** with **JSONB** columns for the `Manifest` and `CognitiveFrame`.
*   **EF Core** maps these columns to strong C# Records (`CognitiveFrame`).
*   The database schema remains rigid (ID, CreatedAt), but the *content* is fluid.

## Consequences
*   **Pros:** Zero-downtime evolution of agent personalities.
*   **Cons:** Queries on deep JSON properties require GIN indexes, which we must manage carefully via the **Postgres MCP**.
	* 