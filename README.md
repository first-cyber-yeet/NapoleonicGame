# Napoleonic Conquest

A turn-based grand-strategy game set in the Napoleonic era, built with Godot 4.8 .NET and C#.

## Current foundation

The repository now contains a native Godot .NET project, a first main-menu scene, an engine-independent domain library, and automated combat-rule tests.

The main-menu buttons are currently scaffolding: campaign setup, save/load, and options are not implemented yet.

## Requirements

- Godot 4.8 .NET edition
- .NET 10 SDK (64-bit when using the 64-bit Godot editor)

Open `project.godot` with the Godot .NET editor. The Godot application project is `NapoleonicConquest.csproj`; the full solution is `NapoleonicConquest.sln`.

## Architecture

- `src/Napoleonic.Domain`: engine-independent game rules and domain model
- `src/Napoleonic.Godot`: Godot application scripts and scenes
- `Tests/Napoleonic.Domain.Tests`: domain tests

## Next milestone

Build the first playable campaign slice: a curated regional map, selectable territories, faction ownership, garrisons, turn progression, and dice-based attacks with terrain modifiers.

See [Architecture](Documentation/Architecture.md), [Agent Rules](Documentation/AgentRules.md), and [Backlog](Tasks/Backlog.md).
