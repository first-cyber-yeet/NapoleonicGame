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

## Workflow
1. Inspect existing files before editing.
2. Implement one backlog task at a time.
3. Add or update tests for domain changes.
4. Run formatting, build, and tests when the required SDK is available.
5. Summarize changed files, validation, and known limitations.
