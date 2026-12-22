using System;
using System.Collections.Generic;
using Lilly.CheatEdit;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.CheatEdit.Patches
{
    /// <summary>
    /// Stores original Def values and applies the user's options on top of them.
    /// This allows settings to be toggled back off without leaving modified Def data behind.
    /// </summary>
    [StaticConstructorOnStartup]
    internal static class DefSettingsApplier
    {
        static DefSettingsApplier()
        {
            // StaticConstructorOnStartup runs after Def inheritance and loading are complete.
            if (LillyCheatEditMod.CurrentSettings != null)
            {
                ApplyIfChanged(LillyCheatEditMod.CurrentSettings, force: true);
            }
        }

        private const string GroundScannerDefName = "GroundPenetratingScanner";
        private const string RepairHubDefName = "RH_RepairHub_Large";

        private static readonly string[] OmniFacilitiesTowerDefNames =
        {
            "HC_OmniMechTower",
            "HC_OmniPowerTower",
            "HC_OmniPsychicTower",
            "HC_OmniPurifierTower",
            "HC_OmniTradeTower",
            "HC_OmniTrueSightTower",
            "HC_OmniAtmosphereTower",
            "HC_OmniClimateTower",
            "HC_OmniGlowTower"
        };

        private static readonly Dictionary<ThingDef, ConstructionSnapshot> ConstructionSnapshots =
            new Dictionary<ThingDef, ConstructionSnapshot>();

        private static readonly Dictionary<ThingDef, LayoutSnapshot> LayoutSnapshots =
            new Dictionary<ThingDef, LayoutSnapshot>();

        private static readonly Dictionary<ThingDef, bool> PlantLightSnapshots =
            new Dictionary<ThingDef, bool>();

        private static int lastAppliedMask = -1;

        public static void ApplyIfChanged(CheatEditSettings settings, bool force = false)
        {
            if (settings == null)
            {
                return;
            }

            int currentMask = GetSettingsMask(settings);
            if (!force && currentMask == lastAppliedMask)
            {
                return;
            }

            Apply(settings);
            lastAppliedMask = currentMask;
        }

        private static void Apply(CheatEditSettings settings)
        {
            List<ThingDef> allDefs = DefDatabase<ThingDef>.AllDefsListForReading;
            CaptureOriginalValues(allDefs);
            RestoreOriginalValues();

            ApplyGeneralBuildingOptions(settings);
            ApplyGroundScannerOptions(settings);
            ApplyLayoutOptions(settings, allDefs);
            ApplyPlantOptions(settings);
        }

        private static void CaptureOriginalValues(List<ThingDef> allDefs)
        {
            foreach (ThingDef def in allDefs)
            {
                if ((def.building != null && !def.IsWall) || def.defName == GroundScannerDefName)
                {
                    if (!ConstructionSnapshots.ContainsKey(def))
                    {
                        ConstructionSnapshots.Add(def, new ConstructionSnapshot(def));
                    }
                }

                if (IsLayoutTarget(def.defName) && !LayoutSnapshots.ContainsKey(def))
                {
                    LayoutSnapshots.Add(def, new LayoutSnapshot(def));
                }

                if (def.plant != null && !PlantLightSnapshots.ContainsKey(def))
                {
                    PlantLightSnapshots.Add(def, def.plant.diesToLight);
                }
            }
        }

        private static bool IsLayoutTarget(string defName)
        {
            if (defName == GroundScannerDefName || defName == RepairHubDefName)
            {
                return true;
            }

            foreach (string towerDefName in OmniFacilitiesTowerDefNames)
            {
                if (defName == towerDefName)
                {
                    return true;
                }
            }

            return false;
        }

        private static void RestoreOriginalValues()
        {
            foreach (KeyValuePair<ThingDef, ConstructionSnapshot> pair in ConstructionSnapshots)
            {
                pair.Value.Restore(pair.Key);
            }

            foreach (KeyValuePair<ThingDef, LayoutSnapshot> pair in LayoutSnapshots)
            {
                pair.Value.Restore(pair.Key);
            }

            foreach (KeyValuePair<ThingDef, bool> pair in PlantLightSnapshots)
            {
                if (pair.Key.plant != null)
                {
                    pair.Key.plant.diesToLight = pair.Value;
                }
            }
        }

        private static void ApplyGeneralBuildingOptions(CheatEditSettings settings)
        {
            foreach (ThingDef def in ConstructionSnapshots.Keys)
            {
                if (def.building == null || def.IsWall)
                {
                    continue;
                }

                if (settings.RelaxBuildingTerrainRequirement)
                {
                    def.terrainAffordanceNeeded = TerrainAffordanceDefOf.Light;
                }

                if (settings.RemoveBuildingPlaceWorkerRestrictions)
                {
                    def.placeWorkers = new List<Type>();
                }

                if (settings.RemoveBuildingResearchRequirements)
                {
                    def.researchPrerequisites = new List<ResearchProjectDef>();
                }

                if (settings.RemoveBuildingConstructionSkillRequirement)
                {
                    def.constructionSkillPrerequisite = 0;
                }

                if (settings.AllowNonWallBuildingsUnderRoof)
                {
                    def.canBeUsedUnderRoof = true;
                }
            }
        }

        private static void ApplyGroundScannerOptions(CheatEditSettings settings)
        {
            ThingDef scanner = FindDef(GroundScannerDefName);
            if (scanner == null || !ConstructionSnapshots.TryGetValue(scanner, out ConstructionSnapshot original))
            {
                return;
            }

            // These scanner-specific controls take precedence over the general building controls.
            scanner.canBeUsedUnderRoof = settings.GroundScannerAllowUnderRoof
                ? true
                : original.CanBeUsedUnderRoof;

            scanner.placeWorkers = settings.GroundScannerRemovePlaceWorkers
                ? new List<Type>()
                : CloneList(original.PlaceWorkers);

            scanner.terrainAffordanceNeeded = settings.GroundScannerRelaxTerrainRequirement
                ? TerrainAffordanceDefOf.Light
                : original.TerrainAffordanceNeeded;
        }

        private static void ApplyLayoutOptions(CheatEditSettings settings, List<ThingDef> allDefs)
        {
            ThingDef scanner = FindDef(allDefs, GroundScannerDefName);
            ApplyLayout(scanner, settings.GroundScannerOneCellFootprint, settings.GroundScannerOneCellGraphic);

            ThingDef repairHub = FindDef(allDefs, RepairHubDefName);
            ApplyLayout(repairHub, settings.RepairHubOneCellFootprint, settings.RepairHubOneCellGraphic);

            foreach (string towerDefName in OmniFacilitiesTowerDefNames)
            {
                ThingDef tower = FindDef(allDefs, towerDefName);
                ApplyLayout(tower, settings.OmniFacilitiesTowersOneCellFootprint, settings.OmniFacilitiesTowersOneCellGraphic);
            }

            if (scanner != null && settings.GroundScannerInteractionCellOffset)
            {
                scanner.interactionCellOffset = new IntVec3(0, 0, 1);
            }
        }

        private static void ApplyLayout(ThingDef def, bool oneCellFootprint, bool oneCellGraphic)
        {
            if (def == null)
            {
                return;
            }

            if (oneCellFootprint)
            {
                def.size = new IntVec2(1, 1);
            }

            if (oneCellGraphic && def.graphicData != null)
            {
                def.graphicData.drawSize = Vector2.one;
            }
        }

        private static void ApplyPlantOptions(CheatEditSettings settings)
        {
            foreach (KeyValuePair<ThingDef, bool> pair in PlantLightSnapshots)
            {
                if (pair.Key.plant != null)
                {
                    pair.Key.plant.diesToLight = settings.PlantsDoNotDieToLight ? false : pair.Value;
                }
            }
        }

        private static ThingDef FindDef(string defName)
        {
            return FindDef(DefDatabase<ThingDef>.AllDefsListForReading, defName);
        }

        private static ThingDef FindDef(List<ThingDef> allDefs, string defName)
        {
            foreach (ThingDef def in allDefs)
            {
                if (def.defName == defName)
                {
                    return def;
                }
            }

            return null;
        }

        private static List<T> CloneList<T>(List<T> source)
        {
            return source == null ? null : new List<T>(source);
        }

        private static int GetSettingsMask(CheatEditSettings s)
        {
            int mask = 0;
            if (s.RelaxBuildingTerrainRequirement) mask |= 1 << 0;
            if (s.RemoveBuildingPlaceWorkerRestrictions) mask |= 1 << 1;
            if (s.RemoveBuildingResearchRequirements) mask |= 1 << 2;
            if (s.RemoveBuildingConstructionSkillRequirement) mask |= 1 << 3;
            if (s.AllowNonWallBuildingsUnderRoof) mask |= 1 << 4;
            if (s.ScannersIgnoreRoofCheck) mask |= 1 << 5;
            if (s.PlantsDoNotDieToLight) mask |= 1 << 6;
            if (s.GroundScannerOneCellFootprint) mask |= 1 << 7;
            if (s.GroundScannerOneCellGraphic) mask |= 1 << 8;
            if (s.GroundScannerInteractionCellOffset) mask |= 1 << 9;
            if (s.GroundScannerAllowUnderRoof) mask |= 1 << 10;
            if (s.GroundScannerRemovePlaceWorkers) mask |= 1 << 11;
            if (s.GroundScannerRelaxTerrainRequirement) mask |= 1 << 12;
            if (s.RepairHubOneCellFootprint) mask |= 1 << 13;
            if (s.RepairHubOneCellGraphic) mask |= 1 << 14;
            if (s.OmniFacilitiesTowersOneCellFootprint) mask |= 1 << 15;
            if (s.OmniFacilitiesTowersOneCellGraphic) mask |= 1 << 16;
            return mask;
        }

        private sealed class ConstructionSnapshot
        {
            public readonly TerrainAffordanceDef TerrainAffordanceNeeded;
            public readonly List<Type> PlaceWorkers;
            public readonly List<ResearchProjectDef> ResearchPrerequisites;
            public readonly int ConstructionSkillPrerequisite;
            public readonly bool CanBeUsedUnderRoof;

            public ConstructionSnapshot(ThingDef def)
            {
                TerrainAffordanceNeeded = def.terrainAffordanceNeeded;
                PlaceWorkers = CloneList(def.placeWorkers);
                ResearchPrerequisites = CloneList(def.researchPrerequisites);
                ConstructionSkillPrerequisite = def.constructionSkillPrerequisite;
                CanBeUsedUnderRoof = def.canBeUsedUnderRoof;
            }

            public void Restore(ThingDef def)
            {
                def.terrainAffordanceNeeded = TerrainAffordanceNeeded;
                def.placeWorkers = CloneList(PlaceWorkers);
                def.researchPrerequisites = CloneList(ResearchPrerequisites);
                def.constructionSkillPrerequisite = ConstructionSkillPrerequisite;
                def.canBeUsedUnderRoof = CanBeUsedUnderRoof;
            }
        }

        private sealed class LayoutSnapshot
        {
            private readonly IntVec2 size;
            private readonly IntVec3 interactionCellOffset;
            private readonly bool hasGraphicData;
            private readonly Vector2 drawSize;

            public LayoutSnapshot(ThingDef def)
            {
                size = def.size;
                interactionCellOffset = def.interactionCellOffset;
                hasGraphicData = def.graphicData != null;
                drawSize = hasGraphicData ? def.graphicData.drawSize : Vector2.one;
            }

            public void Restore(ThingDef def)
            {
                def.size = size;
                def.interactionCellOffset = interactionCellOffset;

                if (hasGraphicData && def.graphicData != null)
                {
                    def.graphicData.drawSize = drawSize;
                }
            }
        }
    }
}
