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
2. Read the active task in `Tasks/KIMI-NEXT.md` before starting delegated M1 GIS work.
3. Read the relevant map policy, overrides, and M1 foundation document linked by that task.
4. Implement one focused task at a time, on a dedicated branch and through a pull request; do not commit directly to `main`.
5. Add or update tests for domain or GIS validation changes.
6. Run formatting, build, and relevant tests when the required tools are available.
7. Summarize changed files, validation, data provenance, and known limitations.

## Kimi Code handoff acknowledgement
After reading this file and `Tasks/KIMI-NEXT.md`, and once you understand the assignment and the boundaries of your authority, your first response to the user must be exactly:

`Wassermelone!`

Write it on its own line. Immediately continue with the assigned work in the same session; do not wait for another confirmation.

## Responsibility boundary
- Kimi Code owns implementation: data acquisition scripts, GIS import, geometry processing, automated validation, tests, documentation of technical provenance, and pull requests.
- The Game Director (ChatGPT) owns historical research, strategic-region definitions, merge/split decisions, gameplay rationale, and final historical/design acceptance.
- Do not make historical curation decisions that are not explicitly supplied in the task or approved in the repository. Record uncertain cases as blockers/questions instead.
