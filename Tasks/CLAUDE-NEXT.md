# Claude — Active Assignment: Visual Design, Armies & Battle Animations

**Workstream:** Visual production / battle presentation  
**Priority:** High — parallel workstream to M1 GIS  
**Status:** Ready for implementation  
**Base branch:** current `main`  
**Working branch:** `agent/claude-visuals-battle`  
**Owner:** Claude (art direction, assets, Godot presentation)  
**Game Director:** ChatGPT / project owner

## 0. Start sequence — mandatory

1. Read the root `AGENTS.md`.
2. Read this task completely.
3. Read `Documentation/ArtDirection-BattleVisuals.md`.
4. Inspect the existing unit asset catalogue and sprite atlas:
   - `Assets/README.md`
   - `Assets/Units/catalog.json`
   - `Assets/Units/sprite-atlas.svg`
5. Inspect the Godot architecture and current application:
   - `Documentation/Architecture.md`
   - `src/Napoleonic.Godot/Main.cs`
   - `src/Napoleonic.Godot/PolygonMapView.cs`
   - `src/Napoleonic.Godot/Scenes/Main.tscn`
   - `src/Napoleonic.Domain/CombatResolver.cs`
   - `src/Napoleonic.Domain/CampaignState.cs`
6. Inspect `Tasks/Backlog.md` and the existing QA reports.

Once you have read and understood the assignment and the responsibility boundaries, your first user-facing response must be exactly:

`Napoleon`

Write that word on its own line. Immediately continue with the assigned work in the same session. Do not wait for another confirmation.

## 1. Your responsibility

You own the game's **visual design and battle presentation layer**:

- Visual identity / art direction and reusable UI design.
- Soldiers, officers, armies, uniforms and faction identity.
- Infantry, cavalry and artillery sprites.
- Weapons and military equipment as visual game assets.
- Flags, banners, standards and faction markers.
- Battlefield terrain, props, effects and atmosphere.
- Animation sequences for automatic 2D battles.
- Godot scenes, animation controllers, presentation adapters, asset catalogues and visual QA.
- Asset provenance, licences, previews and automated asset validation.

You do **not** own:

- GIS imports, polygon curation, historical region selection or the BKG work assigned to Kimi Code.
- Political sovereignty or ownership decisions in the 1800 scenario.
- Combat rules, dice outcomes, casualty calculations, ownership changes, garrisons, AI decisions or turn progression.
- Changes to the domain model unless the Game Director explicitly asks for a separate interface proposal.

The Game Director owns product direction and final visual/historical acceptance. You may research and recommend uniform/flag/weapon interpretations, but record evidence and uncertainty. Do not present unsupported historical assumptions as fact.

## 2. Current baseline

The project is Godot 4.8 .NET / C# targeting .NET 10.

The current art foundation is only a placeholder:

- `Assets/Units/sprite-atlas.svg`: 128 × 32 SVG with four 32 × 32 placeholder sprites (infantry, cavalry, artillery, officer).
- `Assets/Units/catalog.json`: schema version 1, initial unit scale and seven provisional colour palettes.
- No integrated faction-specific battlefield units, animation clips, battlefield scene, weapons library or production UI kit exists yet.
- `src/Napoleonic.Godot/Main.cs` contains a code-built early menu and polygon-map QA screen.
- `src/Napoleonic.Domain/CombatResolver.cs` resolves dice comparisons and losses.
- `CampaignState.Attack` updates campaign state and returns a `CampaignAttackResult`.

The existing unit scale is a project requirement:

- 1 infantry battalion = 1 officer + 10 soldiers.
- 1 cavalry detachment = 1 officer + 3 riders.
- 1 artillery section = 1 officer + 1 cannon.

Keep these ratios explicit in the asset manifest and visual documentation. Campaign-map unit tokens and larger battlefield figures are separate visual representations.

## 3. Required visual direction

Use `Documentation/ArtDirection-BattleVisuals.md` as the project's visual north star.

The intended style is a coherent, handcrafted Napoleonic military atlas brought to life:

- Crisp pixel art with nearest-neighbour scaling.
- Elevated three-quarter / shallow-isometric 2D battlefield camera for the first visual slice.
- Restrained parchment, deep navy/charcoal, aged brass, muted earth and field-green palette.
- Strong silhouettes and legible faction identity.
- Historically researched 1800 appearance, not generic later-Napoleonic imagery.
- Sober, readable UI; no flashy sci-fi styling or gratuitous gore.

Establish and document a logical resolution, pixel grid, scale, sprite dimensions, anchors/pivots, animation frame rate and colour tokens before producing a large quantity of assets. If an alternative camera or resolution is materially better, present a comparison and rationale first in the branch documentation.

## 4. Work package A — asset audit and art bible

1. Audit the current assets and document the gap between placeholders and production needs.
2. Refine the art-direction document into implementation-ready specifications: logical resolution, scale, palette tokens, outlines, lighting, shadow, perspective, sprite dimensions and UI typography.
3. Create a visual contact sheet / gallery that can be reviewed without opening Godot.
4. Establish stable naming and directory conventions. Suggested structure:
   - `Assets/Units/Infantry/`
   - `Assets/Units/Cavalry/`
   - `Assets/Units/Artillery/`
   - `Assets/Officers/`
   - `Assets/Weapons/`
   - `Assets/Flags/`
   - `Assets/Battlefield/Terrain/`
   - `Assets/Battlefield/Props/`
   - `Assets/Effects/`
   - `Assets/UI/`
   Adapt the layout if the repository has a better convention, but document it.

## 5. Work package B — armies, soldiers and equipment

### Required unit families

Create a reusable asset set, not just isolated decorative icons:

- Line infantry: officer and rank-and-file soldiers.
- Light infantry / skirmishers where supported by historical evidence.
- Grenadiers / elite infantry where appropriate.
- Cavalry: mounted troopers, officer, horses and appropriate weapon variants.
- Artillery: cannon, carriage, wheels, crew and officer.
- Command/army identity: officers, aides, drummers or musicians where useful, flags, standards and banners.
- Formation variants or arrangement definitions for line, column, square, skirmish screen, cavalry group and artillery battery.

### Weapons and equipment

At minimum, create visual assets or sprite components for:

- Flintlock infantry musket and socket bayonet.
- Officer sword/sabre, scabbard and optional spyglass.
- Cavalry sabre and lance only for units where period/faction references justify them.
- Period cannon, carriage and visible artillery crew.
- Backpacks, cartridge boxes, crossbelts, canteens, gaiters and historically supported headgear.
- Flags, colours, standards and flag poles.

These are game-art assets only. Do not add functional weapon construction instructions or technical weapon specifications.

### Faction coverage

The initial 1800 scenario contains 20 factions:

`fr` France; `gb` Great Britain; `at` Austria; `pr` Prussia; `ba` Bavaria; `ru` Russia; `ot` Ottoman Empire; `es` Spain; `se` Sweden; `dn` Denmark-Norway; `pt` Portugal; `ma` Morocco; `dz` Algiers; `tn` Tunis; `eg` Egypt; `br` Batavian Republic; `tu` Tuscany; `na` Kingdom of Naples; `tr` Tripolitania; `hr` Helvetic Republic.

Create a faction visual identity sheet for all 20: source-backed palette direction, flag/standard reference, uniform silhouette/headgear notes, unit types represented, and confidence/source notes.

For the first detailed production set, use two opposing armies (France and Great Britain are the suggested starting pair, subject to period-correct 1800 source verification). Each should include at least line infantry, an officer, a battalion representation, musket, bayonet, flag/standard and identifiable faction markers. Provide a clear follow-up plan for the remaining factions; do not make 20 shallow recolours and call them complete.

### Historical discipline

- The campaign begins on 1 January 1800. Do not use later Imperial Guard / post-1805 French imagery, later Prussian reform uniforms, or later headgear as if universal in 1800.
- Uniforms vary by regiment, branch, region, theatre and year. Cite sources for specific designs and label generic abstractions.
- Treat Ottoman, North African, Egyptian and other non-Western forces with researched specificity and respect. Avoid exoticising stereotypes or generic costume shortcuts.
- Keep source references, dates, confidence and uncertainty with the faction identity catalogue.
- Do not use third-party art or fonts unless the licence permits the intended use and redistribution. Prefer original project-created assets.

## 6. Work package C — battlefield environment

Create a compact, modular battlefield kit that can support several battles without requiring a new background for every fight:

- Plains/meadow, road, field boundary, forest edge, hill/ridge and rocky ground.
- River/stream plus bridge or ford.
- Village/farmstead and one fortified position or earthwork.
- Ground shadows, dust, muzzle smoke, cannon smoke and impact puffs.
- Reusable tile/prop sets with consistent scale and collision/placement metadata where needed.

Do not attempt a huge terrain catalogue before the first scene works. Prioritise one polished test battlefield.

## 7. Work package D — automatic battle animation

Build a reusable Godot battlefield presentation scene and an event-driven animation pipeline.

### Mandatory rule: presentation never decides combat

- The domain layer resolves dice, losses, capture and campaign state.
- Your presentation receives an already-resolved result and displays it.
- Do not roll dice, calculate casualties, change ownership, change garrisons or decide victory in animation scripts.
- Do not call `CampaignState.Attack` twice to construct or replay an animation.
- If presentation needs unit types/composition not exposed by the current domain result, provide an explicit presentation DTO/configuration or demo harness. Keep it separate from gameplay rules.
- Skipping or speeding up an animation must never change the resolved result.

### Battle sequence to implement

1. Battle intro and army placement.
2. Infantry forms or holds a readable line/column.
3. Officer command cue, standard/flag motion and drum signal where appropriate.
4. Musket ready/aim → volley → brief muzzle flash → expanding/drifting smoke → reload/readiness reset.
5. Artillery crew preparation → cannon fire/recoil → smoke → distant dust/impact cue.
6. Optional close-action beat: controlled bayonet advance or cavalry charge when the presentation scenario selects it.
7. Resolution cue that matches the actual result: hold, retreat, formation break, loss marker or captured flag.
8. Victory/defeat and result panel, then return to the campaign view.

The first integrated vertical slice must include a convincing infantry exchange (formation, officer cue, volley, smoke, reload) and an unmistakable result display. Add artillery and cavalry sequences within the same milestone if practical; otherwise implement reusable, catalogued first-pass clips and document exactly what remains.

### Animation system requirements

- Stable animation IDs, clip metadata, duration, frame rate, loop/one-shot mode and asset references.
- Use Godot AnimationPlayer/AnimationLibrary, AnimatedSprite2D, a timeline resource or another maintainable data-driven approach. Explain the chosen design.
- Separate soldier, horse, flag, weapon, smoke, dust and camera layers where appropriate.
- Add pause, skip and fast-forward controls; support reduced-motion/reduced-flash settings or avoid excessive flash/shake by default.
- Keep animations repeatable using a fixed event sequence or presentation seed.
- Do not use gore. Losses should be represented by restrained retreat, formation changes or abstract markers.

## 8. Work package E — graphic design and UI kit

Create a coherent style for the main menu and future campaign/battle UI.

Required components:

- Main menu background and typographic hierarchy.
- Primary/secondary/disabled buttons and focus/hover states.
- Panels, tabs, cards, tooltips and confirmation overlays.
- Faction badge, flag/standard display and army/unit cards.
- Unit selection and hover treatment.
- Dice/combat result presentation.
- Battle status, event log, victory/defeat and return-to-campaign controls.
- Map and battlefield labels with contrast that survives zoom and resolution changes.

Do not redesign or remove the current map QA functionality. Keep the existing map screen accessible and improve its styling without changing the map data pipeline.

## 9. Asset catalogue and technical integration

- Extend `Assets/Units/catalog.json` or introduce a versioned, validated manifest.
- Preserve existing IDs where possible or provide a migration path.
- Record sprite paths, dimensions, frame rectangles, pivots/anchors, faction IDs, unit types, scale ratios, animation clips, variants, provenance, source licence and confidence notes.
- Add automated validation: every manifest reference resolves; frame rectangles are in bounds; IDs are unique; dimensions and clip metadata are valid; source/licence fields exist where required.
- Prefer editable source assets (SVG or equivalent) alongside runtime-ready textures.
- Configure nearest-neighbour filtering and appropriate import settings.
- Add a contact sheet/gallery and a dedicated battle test scene.
- Keep visual code in the Godot presentation layer. Do not put battle outcomes or campaign rules inside visual scripts.

## 10. Tests and validation

Before opening the PR:

- Validate JSON/catalogue schemas and all sprite/animation references.
- Check atlas frame bounds and missing resources.
- Run the .NET build and existing unit tests.
- Run available Godot headless import/scene checks; clearly report if the Godot executable/editor is unavailable.
- Add a repeatable scene/demo configuration for the battle sequence.
- Confirm the animation cannot mutate domain state or alter an already-resolved `CampaignAttackResult`.
- Check pixel-art scaling and readability at intended zoom levels.
- Confirm no GIS, Kimi task, map geometry or scenario ownership files were changed.
- Do not claim visual runtime QA unless the scene was actually launched and inspected.

## 11. Deliverables and branch workflow

1. Create/use branch `agent/claude-visuals-battle` from the latest `main`.
2. Work only on this branch. Do not commit directly to `main`.
3. Do not use or modify Kimi's `agent/m1-bavaria-gis` branch.
4. Keep commits focused and understandable.
5. Open a pull request into `main`.

The PR must contain:

- Implemented art-direction guide and visual tokens.
- Faction visual identity sheet for all 20 factions with evidence/uncertainty.
- Detailed first two faction unit sets and asset previews.
- Unit, weapon, flag, terrain and effects assets with catalogue/provenance.
- Godot battlefield test scene and event-driven battle animation.
- Reusable UI kit / menu styling.
- Asset validation tests and CI/build results.
- Screenshots or contact sheets from the actual running scene where possible.
- A concise list of unfinished factions/assets and known issues.

## 12. Out of scope

- GIS polygon edits, region merges/splits, map-source changes or Bavaria geometry.
- 1800 sovereignty / ownership corrections.
- Changes to dice rules, campaign combat resolution, AI or garrison data.
- Browser campaign rules or map changes.
- A complete battle simulator with pathfinding and tactical AI. This work presents already-resolved strategic combat; it is not a new real-time tactics game.

## 13. First actions after acknowledgement

After writing `Napoleon`, immediately:

1. Create/check out `agent/claude-visuals-battle` from latest `main`.
2. Audit the current assets and Godot runtime capabilities.
3. Confirm the current toolchain/build status.
4. Produce a concise implementation checklist and identify any historical-reference blockers.
5. Start with the asset catalogue and first infantry visual vertical slice; do not spend the entire task only writing more plans.
