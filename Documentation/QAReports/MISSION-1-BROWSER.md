# QA Report — Mission 1 Browser Campaign Slice

## Verified CI baseline
GitHub Actions run: https://github.com/first-cyber-yeet/NapoleonicGame/actions/runs/49841751352

Results for commit `2aa1d7a7e3c5783300debb4a73551de433c48687`:
- Browser JavaScript syntax checks: passed.
- Map/scenario consistency validator: passed; **43 regions and 19 factions** for `1800-01-01`.
- Unit asset catalogue JSON parse: passed.
- .NET 10 restore: passed.
- Release build: passed with 0 warnings and 0 errors.
- xUnit: **12 passed, 0 failed**.

## Changes after this verified baseline
Mouse-wheel zoom and middle-button panning were added in commits after the verified run. A new CI run is queued/in progress for those changes; do not treat them as verified until that run completes.

## Not yet tested
- Manual browser playthrough in Firefox/Chrome/Edge.
- Visual QA at desktop and mobile sizes.
- Godot editor launch and native scene runtime.
- Natural Earth polygon import and real geographic accuracy.
- Historical review of all region ownership assignments.
- AI balance and long campaign simulations.
- Save/load recovery across browser restarts and schema versions.
- Sprite atlas visual review and integration into selectable in-game units.

## Known prototype limitations
- The board is an original schematic hex layout, not a geographically accurate map.
- The 43 regions are a small hand-authored slice, not the 4,500+ Natural Earth Admin-1 source set.
- The 1800 scenario is simplified and needs further historical research.
- The browser AI makes at most one opportunistic attack per faction per round.
- Unit sprites are placeholders and are not yet selectable in the campaign UI.
