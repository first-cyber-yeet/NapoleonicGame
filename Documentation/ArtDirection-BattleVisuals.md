# Art Direction — Napoleonic Conquest

**Version:** 1.0  
**Campaign baseline:** 1 January 1800  
**Visual owner:** Kimi Code — sole project manager and visual implementation owner  
**Status:** Production direction for the first visual vertical slice; faction references remain subject to historical review.

## 1. Visual identity

Napoleonic Conquest should feel like a finely illustrated military atlas that comes alive. The visual language combines readable pixel-art miniatures, restrained period-map/cartographic motifs, and a sober strategy-game interface.

### Core pillars

1. **Period character:** uniforms, weapons, flags, equipment and architecture must be plausible for the campaign's stated date, not generic "Napoleonic-looking" material.
2. **Strategic readability:** silhouettes, faction identity, unit type, battle state and selection must be understandable at a glance.
3. **Crafted miniature world:** compact pixel-art figures and terrain, crisp edges, carefully controlled palettes and deliberate animation.
4. **Command-table atmosphere:** parchment, ink, dark blue/charcoal, aged brass and subdued campaign colours; avoid a flashy modern sci-fi HUD.
5. **Respectful historical portrayal:** avoid caricature, national stereotypes, dehumanising depictions and graphic gore. Factions should be differentiated by researched military dress and standards, not stereotypes.

## 2. Camera and rendering direction

- Campaign map: retain the existing broad geographic/cartographic presentation. Campaign tokens must remain readable at normal zoom and have a compact simplified representation at distant zoom.
- Battlefield: use a **2D elevated three-quarter / shallow-isometric view** as the first production direction. It should make formations, terrain, firing lines, cavalry approaches and artillery positions easy to read. Provide a small comparison/contact sheet before locking a radically different camera.
- Use nearest-neighbour / integer scaling. Never blur pixel-art sprites with bilinear filtering.
- Establish a consistent logical canvas and pixel grid. Propose the exact base resolution and scale in the art-bible implementation note, then use it consistently.
- Keep shadows, smoke and muzzle effects on separate layers so they do not obscure unit identity.
- Use deterministic animation timing and a readable pause/skip/fast-forward path where the battle presentation is skippable.

## 3. Palette and materials

### Foundation palette

Use these as starting design tokens, subject to contrast testing:

- Deep campaign navy / charcoal for primary surfaces.
- Warm parchment / ivory for text and document panels.
- Muted brass / aged gold for selection, headings and important controls.
- Desaturated field greens, earth browns, stone greys and restrained sky tones for battlefield terrain.
- Faction colours should be carried by uniform details, flags and markers. Do not rely on a single coloured pixel or an identical tunic recolour to make armies distinguishable.

Existing colours in `Assets/Units/catalog.json` are placeholders, not approved historical uniform research.

### UI direction

Build a reusable UI kit: headings, body text, buttons, panels, tabs, unit cards, faction badges, tooltips, dice/result panel, turn controls, selection/hover/disabled states and confirmation overlays. Use fonts only when their licence and redistribution terms are documented. Provide sensible fallbacks.

## 4. Soldiers, armies and unit scale

The existing project scale is a design constraint:

- **Infantry battalion:** 1 officer + 10 soldiers.
- **Cavalry detachment:** 1 officer + 3 riders.
- **Artillery section:** 1 officer + 1 cannon.

Keep these ratios in the data model and visual documentation. A battle scene may use representative/aggregated figures for performance, but the display must not contradict the chosen scale. Campaign-map tokens and battlefield figures are separate levels of representation and should have separate sprite definitions.

### Required visual families

- Line infantry (rank-and-file and officer).
- Light infantry / skirmisher where supported by the faction and date.
- Grenadier / elite infantry where historically appropriate.
- Cavalry: mounted trooper, officer, horse variants and sabre/lance equipment where sourced.
- Artillery: cannon, carriage, wheel, crew and officer; optional limber/caisson as a later extension.
- Command: officers, aides, standards, musicians/drummers and faction markers where they improve readability.
- Army/formation: line, column, square, skirmish screen, cavalry group and artillery battery visual arrangements.

Do not turn every faction into a recoloured copy. Use distinctive silhouettes, headgear, coats, facings, equipment, flags and formation details where the evidence supports them.

## 5. Campaign baseline and historical discipline

The initial scenario date is **1 January 1800**. Treat it as a hard art-reference date for the first campaign:

- Do not automatically use Imperial Guard imagery, post-1805 French uniforms, later Prussian reform uniforms, later shakos, or later campaign standards as though they were already universal in 1800.
- Uniform details varied by regiment, branch, region, theatre and year. Mark uncertain details rather than inventing precision.
- Differentiate regular, light, irregular, local and allied forces where appropriate, without flattening Ottoman, North African, Egyptian or other forces into exotic stereotypes.
- Include reference citations/source notes for any specific uniform, flag, weapon, equipment or standard represented as historically specific.
- Generic game abstractions are allowed, but label them as abstractions in the asset manifest.

### Initial faction scope

The initial scenario contains these 20 factions:

`fr` France; `gb` Great Britain; `at` Austria; `pr` Prussia; `ba` Bavaria; `ru` Russia; `ot` Ottoman Empire; `es` Spain; `se` Sweden; `dn` Denmark-Norway; `pt` Portugal; `ma` Morocco; `dz` Algiers; `tn` Tunis; `eg` Egypt; `br` Batavian Republic; `tu` Tuscany; `na` Kingdom of Naples; `tr` Tripolitania; `hr` Helvetic Republic.

The first vertical slice should deeply detail two opposing armies (propose France and Great Britain, but verify the 1800 visual references) and create a documented visual identity/palette/flag plan for all 20 factions. Extend full unique army sets in priority order after the first slice is reviewed. Do not make up unsupported historical palettes or flags.

## 6. Weapons and equipment

The visual library should cover, at minimum:

- Infantry flintlock musket and socket bayonet, with a consistent silhouette.
- Officer sword/sabre, scabbard and optional spyglass.
- Cavalry sabre and lance only for units for which they are historically appropriate.
- Period artillery pieces, carriage, wheels, crew tools and muzzle flash/smoke effects.
- Backpacks, cartridge boxes, crossbelts, canteens, gaiters, headgear and standards where historically attested.

These are visual/game assets. Do not add functional weapon construction detail. Keep effects non-graphic and avoid gore.

## 7. Battlefield terrain and atmosphere

Create modular, tileable or reusable battlefield assets for the first demo:

- Plains/meadow, road, field boundary, forest edge, hill/ridge and rocky ground.
- River/stream and a simple bridge or ford.
- A small village / farmstead and one fortified position or earthwork.
- Ground shadows, dust, muzzle smoke, cannon smoke and impact puffs.
- Optional weather/lighting overlays only after basic visibility and performance are correct.

A small, coherent terrain set is better than a huge unfinished catalogue.

## 8. Battle animation language

Animation is presentation only. The domain layer determines combat outcome, losses, capture and campaign state. **Animation must never roll dice, decide casualties, modify garrisons, choose winners or mutate campaign state.**

Use an event-driven presentation adapter that receives an already-resolved combat result and presentation context. If the current domain result lacks unit composition or tactical detail, create a clearly separated presentation/demo configuration; do not smuggle gameplay rules into the renderer.

### First animation sequence

1. Battle intro: armies enter/are positioned, banners and terrain establish sides.
2. Formation: infantry dress ranks; cavalry and artillery take readable positions.
3. Command cue: officer signal, drum/bugle cue or flag gesture (use a period-appropriate source).
4. Musket exchange: aim/ready → brief volley → muzzle flash → smoke expansion/drift → reload/readiness reset.
5. Artillery beat: crew prepares → cannon fires → recoil/smoke → distant impact/dust puff.
6. Close action: controlled bayonet advance or cavalry charge when selected by the presentation scenario.
7. Resolution cue: loss markers / retreat / formation break / hold / capture banner as dictated by the resolved domain result.
8. End state: show victory/defeat and result summary; then return control to the campaign.

The initial vertical slice must include an infantry volley/reload cycle, visible command figure, smoke and a clear battle result. Add artillery and cavalry sequences as the next pass. Bayonet/cavalry choreography should be readable, brief and non-graphic.

### Animation requirements

- Animation clips have stable IDs, durations, frame metadata and asset references.
- Use a timeline/event definition or a similarly testable mechanism, not hard-coded timing scattered across UI handlers.
- Support pause, fast-forward and skip where appropriate; skipped/fast-forwarded presentation must yield the exact same domain result.
- Add a sensible reduced-flash / reduced-motion option or at least avoid excessive screen shake and strobing.
- Make battlefield previews repeatable with a fixed seed or fixed presentation event list.

## 9. Asset pipeline, naming and provenance

- Extend `Assets/Units/catalog.json` or introduce a versioned asset manifest without breaking existing IDs unnecessarily.
- Organise files by purpose, faction and unit type, for example `Assets/Units/Infantry/`, `Assets/Units/Cavalry/`, `Assets/Weapons/`, `Assets/Flags/`, `Assets/Battlefield/`, `Assets/UI/`, `Assets/Effects/`.
- Use stable IDs, explicit frame rectangles/dimensions, animation clip definitions, faction palette references, scale metadata and source/licence fields.
- Prefer original project-created assets. For externally sourced references or assets, record creator, URL, licence, attribution and modifications. Do not commit copied web images without permission.
- Keep source/editable files where practical (SVG/source sprite sheets/aseprite-compatible exports where available) alongside generated runtime textures.
- Provide transparent backgrounds for sprites where appropriate and consistent anchor points/pivots.
- Add a contact sheet or preview page so a reviewer can see the library without launching the game.

## 10. Performance and readability

- Use atlases and batching where sensible; avoid one node per individual soldier in large formations unless measured and justified.
- Keep sprite memory and overdraw under control.
- Design campaign and battlefield LODs.
- Confirm silhouettes remain legible at native and zoomed-out scales.
- Add visible faction identification via flag/banner/colour/shape and do not rely solely on text.
- Ensure UI text, health/loss/result indicators and selection states meet contrast and accessibility needs.

## 11. Acceptance checklist

The first Claude visual milestone is accepted when:

- A documented art direction and palette/token sheet exists.
- The asset inventory and manifest are structured and validated.
- At least one historically researched, recognisable infantry set exists for two opposing factions, including officer, line soldier, musket, bayonet, flag/standard and a battalion representation consistent with the unit scale.
- Cavalry and artillery have at least coherent placeholder/reference assets with clear follow-up scope.
- A modular battlefield test scene includes terrain, formations, banners, smoke, volley/reload and result presentation.
- Animation is event-driven and does not change domain results.
- The asset preview/contact sheet is available.
- Godot .NET project builds; relevant scene/resource/catalog validation is automated.
- The original campaign map, GIS pipeline and Kimi's branch/work area are not modified.
- All specific historical claims and third-party asset licences are documented.
