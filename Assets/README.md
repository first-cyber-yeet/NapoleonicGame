# Unit assets

The first asset-library milestone establishes a data-driven structure rather than embedding unit identity in UI code.

- `Units/catalog.json` defines sprite IDs, frame rectangles, selection metadata, scale ratios and initial uniform palettes.
- `Units/sprite-atlas.svg` is a compact, crisp-edge placeholder atlas for infantry, cavalry, artillery and officers.

The intended scale is:
- 1 infantry battalion = 1 officer + 10 soldiers.
- 1 cavalry detachment = 1 officer + 3 riders.
- 1 artillery section = 1 officer + 1 cannon.

These first icons are generic prototypes. Historical regiment-specific uniforms, multi-frame animations, sprite selection in Godot and battle-scene integration remain open tasks. The game state must store unit counts and identities; the renderer only visualises them.

## Visual production workstream

The production art direction, faction identity, unit/weapon/flag assets, battlefield environment and animation requirements are defined in [Art Direction — Battle Visuals](../Documentation/ArtDirection-BattleVisuals.md). Claude's active implementation instructions are in [Tasks/CLAUDE-NEXT.md](../Tasks/CLAUDE-NEXT.md). The existing SVG sprites are placeholders until replaced by reviewed, sourced visual assets.
