# QA Report — Development Section 1 Domain Foundation

## Scope
Introduces a Godot-independent campaign state model for region ownership, garrisons, reinforcement deployment, turn order, adjacency validation and Risk-style attack resolution.

## Automated coverage added
- Player turn and reinforcement pool initialization
- Reinforcement deployment and pool consumption
- Successful capture and advance while leaving one battalion behind
- Rejection of non-adjacent attacks
- Symmetric adjacency validation
- Turn and round advancement

## Not yet validated
- No local .NET SDK or Godot editor execution was performed in this authoring step.
- GitHub Actions must confirm compile and test status after the changes.
- No production map geometry has been imported yet.
- No Godot map UI, configurable mouse binding screen, AI turn, or save/load is included in this domain foundation.

## Known scope limitation
The campaign model currently accepts region/faction definitions as data. It does not pretend the sample region catalogue or final historical setup is complete. Map source selection and authored geometry remain the next content task.
