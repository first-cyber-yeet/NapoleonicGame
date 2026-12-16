# Repository Working Agreement

## Product direction
Create a historical, turn-based Napoleonic grand-strategy game starting on 1 January 1800, with Europe, North Africa and the Near East, a richly curated regional map, faction-specific armies and automatic 2D battle presentation. The project uses Godot 4.8 .NET / C# and .NET 10.

## Single-agent operating model
- **Kimi Code is the sole active AI project manager and implementation agent.**
- Kimi owns roadmap, backlog, technical decisions, GIS, historical research, scenario data, game rules, Godot, UI, art/assets, armies, battle animations, tests, CI, Windows packaging and releases.
- Claude and Gemini are not active agents, dependencies, reviewers or approval steps. Do not assign tasks to them or wait for them.
- The human user remains the product owner. Kimi should make normal technical/design decisions independently within the locked product vision and seek user input only for material product-direction changes or significant external/licensing commitments.

## Mandatory start
1. Read `Tasks/KIMI-PROJECT-MANAGER.md` before starting project work.
2. Read `Tasks/Backlog.md` and inspect current branches, pull requests and GitHub Actions before repeating work.
3. Treat `Tasks/KIMI-PROJECT-MANAGER.md` as the authoritative Kimi assignment. `Tasks/KIMI-NEXT.md` is a compatibility pointer only.
4. After understanding the project-manager assignment, Kimi's first user-facing response must be exactly `Wassermelone!` on its own line, then it must begin work immediately.

## Engineering rules
- Keep game rules independent of Godot APIs.
- The domain layer owns combat outcomes, losses, ownership and campaign state. Visual animations only present already-resolved results.
- Use deterministic/random-source injection for combat so rules are reproducible in tests.
- Do not infer 1800 sovereignty or borders from modern administrative geometry.
- Do not invent historical facts, boundaries, uniforms, flags or military equipment; cite sources and record uncertainty.
- Do not merge polygons solely because they are small or because a target region count would otherwise be exceeded.
- Document provenance and licences for all external data, fonts, art, audio and assets.
- Preserve the browser alpha until the native Godot campaign is a validated replacement.
- Do not claim a build, test, installer, scene or GUI run succeeded unless it actually did.

## Workflow
1. Work on `agent/kimi-project-manager` (or a focused Kimi-managed sub-branch) and submit changes through pull requests; do not commit directly to `main`.
2. Keep `Tasks/Backlog.md` as the single source of truth for project status and `Documentation/DECISIONS.md` as the decision log.
3. Implement focused increments, add/update tests and run all relevant validation.
4. Keep main buildable and keep the GIS, browser, Godot and installer pipelines healthy.
5. Update documentation and backlog after each completed work block.
6. Report concrete changes, tests, artefacts and known limitations honestly.
