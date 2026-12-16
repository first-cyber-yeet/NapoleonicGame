# Agent Rules

- Read the root `AGENTS.md` and the authoritative task in `Tasks/KIMI-PROJECT-MANAGER.md` before making changes.
- Kimi Code is the sole active AI project manager and implementation agent for all workstreams.
- There are no separate Claude or Gemini workstreams, reviewers or handoff gates.
- Keep domain logic engine-independent; Godot is the presentation/input layer.
- Animation must never decide combat outcomes or mutate campaign state.
- Add deterministic tests for rule changes and automated validation for GIS/assets.
- Use explicit types and nullable reference types.
- Avoid invented historical claims; cite research and record uncertainty.
- Document all external data, art, fonts, audio and asset licences.
- Work on Kimi-managed branches and submit pull requests; do not commit directly to `main`.
- Report actual validation results honestly, including unavailable tooling.
