# Agent Rules

- Read `AGENTS.md` before making changes.
- Keep domain logic engine-independent.
- Do not make broad rewrites without a focused task.
- Add deterministic tests for rule changes.
- Use explicit types and nullable reference types.
- Avoid invented historical claims; note abstractions in documentation.
- Report validation honestly, including unavailable tooling.


## Parallel implementation workstreams

- Kimi Code: GIS import and map geometry implementation. Follow [Tasks/KIMI-NEXT.md](../Tasks/KIMI-NEXT.md) and work on `agent/m1-bavaria-gis`.
- Claude: visual design, armies, unit/weapon/flag assets and Godot battle presentation. Follow [Tasks/CLAUDE-NEXT.md](../Tasks/CLAUDE-NEXT.md) and work on `agent/claude-visuals-battle`.
- Keep branches separate. Neither agent should modify the other workstream's branch or take over its decisions.
- Historical/gameplay acceptance remains with the Game Director.
