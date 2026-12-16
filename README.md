# Napoleonic Conquest

A turn-based grand-strategy game set in the Napoleonic era, built with Godot 4.8 .NET and C#.

## Project status

The repository is being initialized. The first milestone is a native Godot vertical slice:
- Campaign map and selectable territories
- Factions, armies, and turn progression
- Risk-inspired dice combat with terrain modifiers
- Animated pixel-art battle presentation (presentation follows deterministic simulation)

## Requirements
- Godot 4.8 .NET edition
- .NET 10 SDK

Open `project.godot` with the Godot .NET editor.

## Architecture
- `src/Napoleonic.Domain`: engine-independent game rules and domain model
- `src/Napoleonic.Godot`: Godot application and scenes
- `Tests/Napoleonic.Domain.Tests`: domain tests

See [Architecture](Documentation/Architecture.md), [Agent Rules](Documentation/AgentRules.md), and [Backlog](Tasks/Backlog.md).
