# Lilly Cheat Edit

[Main page](README.md) | [한국어](README.ko.md) | [AI work guide](AI_WORK_GUIDE.md) | [Common development guide](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

## Overview

Lilly Cheat Edit is a RimWorld 1.7 mod that adjusts selected building construction restrictions, scanner roof checks, plant light-death behavior, and facility sizes. Most features can be configured individually under **Options → Mod settings → Lilly Cheat Edit**.

All options are enabled by default to preserve the behavior of previous releases. When an option is disabled, the mod restores the original Def value it captured before applying its changes.

## Building construction restrictions

The following five options are independent. They affect building Defs, but buildings recognized by the game as walls through `ThingDef.IsWall` are always excluded, regardless of the selected options.

| Option | Effect |
|---|---|
| Relax terrain requirement | Changes the building terrain affordance requirement to `Light`. |
| Remove placement checks | Clears the building's extra PlaceWorker placement checks. |
| Remove research prerequisites | Clears research prerequisites for building construction. |
| Remove construction skill requirement | Sets the required construction skill level to 0. |
| Allow use under roofs | Allows the building to be used under a roof. |

Wall detection uses the game's `IsWall` result, including values inherited from parent Defs. Original terrain, placement, research, and construction restrictions remain intact for walls.

## Scanner operation

When **Allow scanners to operate under roofs** is enabled, the Harmony patch bypasses only the roof test in `CompScanner.CanUseNow`.

The following vanilla conditions are preserved:

- The scanner must be spawned on a map.
- A scanner with a power component must be powered on.
- The scanner must not be forbidden.
- The scanner must belong to the player faction.

When the option is disabled, the prefix allows the original getter to run, restoring the vanilla roof check. This option controls scanner operation; it is separate from the Ground Penetrating Scanner's building-Def settings below.

## Plant light restriction

When **Prevent plants from dying due to light exposure** is enabled, the mod sets `plant.diesToLight` to false for loaded plant Defs. Disabling the option restores each plant's captured original value.

## Ground Penetrating Scanner

The following options are applied only when the `GroundPenetratingScanner` Def exists.

| Option | Effect |
|---|---|
| 1x1 footprint | Changes the actual occupied size (`size`) to 1x1. |
| 1x1 graphic size | Changes the displayed size (`graphicData.drawSize`) to 1x1. |
| Move interaction cell | Changes the interaction-cell offset to `(0,0,1)`. |
| Allow use under roofs | Sets the Def's `canBeUsedUnderRoof` field to true. |
| Remove placement checks | Clears the Ground Penetrating Scanner's PlaceWorker list. |
| Relax terrain requirement | Changes the scanner's terrain requirement to `Light`. |

The scanner-specific roof, placement, and terrain options are applied after the general building options. For this Def, the scanner-specific options therefore take precedence over the general building settings.

## Optional facility size changes

These options are applied only when the relevant Def is loaded. Missing Defs are skipped safely.

### Repair Hub

The following settings independently control the `RH_RepairHub_Large` Def:

- 1x1 footprint
- 1x1 graphic size

### OmniFacilities towers

Footprint and graphic size are controlled separately for these Defs:

- `HC_OmniMechTower`
- `HC_OmniPowerTower`
- `HC_OmniPsychicTower`
- `HC_OmniPurifierTower`
- `HC_OmniTradeTower`
- `HC_OmniTrueSightTower`
- `HC_OmniAtmosphereTower`
- `HC_OmniClimateTower`
- `HC_OmniGlowTower`

OmniFacilities is not a required dependency. Lilly Cheat Edit skips these optional Def changes when the target mod is not installed.

## Saving and applying settings

- Changing a checkbox reapplies the affected Def settings immediately.
- RimWorld saves the ModSettings data when the settings dialog is closed.
- Original Def values are captured before the mod changes them. Disabling an option restores the original values and then reapplies any other enabled options.
- New settings default to true when no saved value exists, so previous features do not become disabled after updating.
- Footprint and graphic-size changes are applied to Def data immediately. If an already placed building does not refresh its appearance or occupied area, re-place it or reload the map to verify the updated Def.

## Dependencies and compatibility

- Game version: RimWorld 1.7
- Required mod: Harmony
- Optional Def targets: `RH_RepairHub_Large` and `HC_Omni...` Defs supplied by other mods
- OmniFacilities is listed for load order only and is not a required dependency.

The mod settings UI is translated into Korean and English. Other languages use the game's normal missing-key behavior until translations are added.
