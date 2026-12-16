# Repository Working Agreement

## Product direction
Create a historical, turn-based Napoleonic grand-strategy game. Campaign decisions are resolved in a deterministic domain layer; Godot is responsible for input, rendering, animation, and presentation.

## Rules
- Keep game rules independent of Godot APIs.
- Prefer small, testable C# classes and explicit state transitions.
- Never hide gameplay outcomes in visual animation code.
- Use seeded/random-source injection for combat so rules are reproducible in tests.
- Preserve historical flavour, but clearly separate documented history from gameplay abstractions.
- Do not add binary art assets without documenting source and license.
- Do not claim a build or test passed unless it was actually run.
- For map work, do not invent boundaries or infer 1800 sovereignty from modern administrative geometry.
- Do not merge polygons solely because they are small or because a target region count would otherwise be exceeded.

## Workflow
1. Inspect existing files before editing.
2. Identify your assigned workstream and read its task file before editing: Kimi GIS work uses `Tasks/KIMI-NEXT.md`; Claude art/battle work uses `Tasks/CLAUDE-NEXT.md`.
3. Read the linked policy, art direction, architecture and asset documentation relevant to that workstream.
4. Implement one focused task at a time, on your assigned dedicated branch and through a pull request; do not commit directly to `main`.
5. Do not edit another agent's branch or take over a workstream assigned to another agent.
6. Add or update tests and asset validation for relevant changes.
7. Run formatting, build, and relevant tests when the required tools are available.
8. Summarize changed files, validation, data provenance, and known limitations.

## Kimi Code handoff acknowledgement
After reading this file and `Tasks/KIMI-NEXT.md`, and once you understand the assignment and the boundaries of your authority, your first response to the user must be exactly:

`Wassermelone!`

Write it on its own line. Immediately continue with the assigned work in the same session; do not wait for another confirmation.

## Responsibility boundary
- Kimi Code owns implementation: data acquisition scripts, GIS import, geometry processing, automated validation, tests, documentation of technical provenance, and pull requests.
- The Game Director (ChatGPT) owns historical research, strategic-region definitions, merge/split decisions, gameplay rationale, and final historical/design acceptance.
- Do not make historical curation decisions that are not explicitly supplied in the task or approved in the repository. Record uncertain cases as blockers/questions instead.

## Claude visual-workstream acknowledgement
After reading the root `AGENTS.md` and `Tasks/CLAUDE-NEXT.md`, and once you understand the visual-design/battle-animation assignment and its boundaries, your first response to the user must be exactly:

`Napoleon`

Write it on its own line. Immediately continue with the assigned work in the same session; do not wait for another confirmation.

## Workstream boundaries
- Kimi Code owns M1 GIS implementation on `agent/m1-bavaria-gis`.
- Claude owns visual direction, unit/army/weapon/flag/terrain/effect assets, UI styling, Godot battle presentation and animation on `agent/claude-visuals-battle`.
- The Game Director owns historical/gameplay acceptance and unresolved product decisions.
- Keep workstreams in separate branches and do not modify each other's assigned files unless explicitly coordinated.
