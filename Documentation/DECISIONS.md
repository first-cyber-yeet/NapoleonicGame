# Project Decisions

## 2026-12-16 — Single-agent project ownership

**Decision:** Kimi Code is the sole active AI project manager and implementation agent for Napoleonic Conquest.

**Scope:** Kimi owns roadmap/backlog, GIS, historical research and scenario data, gameplay/domain, Godot, UI, art direction, soldiers/armies/weapons/flags, battlefield environments, automatic battle presentation, tests, CI, Windows installer and releases.

**Supersedes:** The previous split between Kimi's GIS assignment and a separate Claude visual-production assignment. The dedicated Claude task has been removed. No Gemini workstream is active.

**Reason:** Avoid fragmented responsibility, duplicated planning and cross-agent handoffs. Maintain one accountable implementation lead and one project backlog.

**Guardrails:** The human user remains product owner. Kimi makes normal implementation and design choices independently within the established game vision. Historical claims and third-party data/assets require evidence and provenance. Combat outcomes remain in the deterministic domain layer; animations are presentation only.

**Operational consequences:** `Tasks/KIMI-PROJECT-MANAGER.md` is the authoritative task; `Tasks/Backlog.md` is the source of truth for status; `AGENTS.md` defines the single-agent workflow.
