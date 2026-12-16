# Initial Foundation QA Report

**Date:** 2026-12-16  
**Branch:** `main`  
**Validated commit:** `c72b2019a9a1f07e8388e986b0a64860abe3f5d1`  
**GitHub Actions:** [Run #4 — .NET build and test](https://github.com/first-cyber-yeet/NapoleonicGame/actions/runs/49837405054)

## Results

| Check | Result |
|---|---|
| .NET SDK setup | Passed — .NET SDK 10.0.405 |
| NuGet restore | Passed |
| Release build | Passed — 0 warnings, 0 errors |
| Domain tests | Passed — 6 passed, 0 failed |
| Godot editor launch / rendered scene | Not yet verified |

The CI build compiled all three projects: `Napoleonic.Domain`, `Napoleonic.Domain.Tests`, and the Godot .NET application assembly `NapoleonicConquest`.

## Test coverage

- Defender wins equal dice.
- Higher attacker die causes defender loss.
- Dice are sorted before comparison.
- Attacker bonus can change a tie into a win.
- Attacker must leave one battalion behind.
- Dice values outside 1–6 are rejected.

## Scope and limitations

This validates NuGet restore, C# compilation through `Godot.NET.Sdk/4.8.0`, and the engine-independent combat tests. It does **not** prove that the Godot editor launches the project or that the scene renders correctly at runtime. TASK-001B remains open for that editor/runtime check.

The campaign map, turns, AI, campaign setup, and animated battles are not implemented in this foundation commit.
