# Unit and army assets

The asset library uses data-driven manifests rather than embedding unit identity in UI code.

- `Units/catalog.json` defines sprite IDs, frame rectangles, selection metadata, scale ratios and initial uniform palettes.
- `Units/sprite-atlas.svg` is the current compact placeholder atlas for infantry, cavalry, artillery and officers.

The intended game scale is:
- 1 infantry battalion = 1 officer + 10 soldiers.
- 1 cavalry detachment = 1 officer + 3 riders.
- 1 artillery section = 1 officer + 1 cannon.

These first icons are generic prototypes. Kimi owns the complete visual-production workstream: art direction, historically researched faction identities, uniforms, soldiers, officers, cavalry, artillery, weapons, flags, battlefield terrain, effects, animation frames, Godot integration and asset validation.

The production art direction is documented in [Art Direction — Battle Visuals](../Documentation/ArtDirection-BattleVisuals.md). The full project assignment and priorities are in [Kimi Project Manager](../Tasks/KIMI-PROJECT-MANAGER.md).

The game state stores unit counts and identities; the renderer only visualises them. All third-party assets must have documented source and licence.
