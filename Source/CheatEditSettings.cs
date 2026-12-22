using Verse;

namespace Lilly.CheatEdit
{
    public sealed class CheatEditSettings : ModSettings
    {
        public bool RelaxBuildingTerrainRequirement = true;
        public bool RemoveBuildingPlaceWorkerRestrictions = true;
        public bool RemoveBuildingResearchRequirements = true;
        public bool RemoveBuildingConstructionSkillRequirement = true;
        public bool AllowNonWallBuildingsUnderRoof = true;

        public bool ScannersIgnoreRoofCheck = true;
        public bool PlantsDoNotDieToLight = true;

        public bool GroundScannerOneCellFootprint = true;
        public bool GroundScannerOneCellGraphic = true;
        public bool GroundScannerInteractionCellOffset = true;
        public bool GroundScannerAllowUnderRoof = true;
        public bool GroundScannerRemovePlaceWorkers = true;
        public bool GroundScannerRelaxTerrainRequirement = true;

        public bool RepairHubOneCellFootprint = true;
        public bool RepairHubOneCellGraphic = true;

        public bool OmniFacilitiesTowersOneCellFootprint = true;
        public bool OmniFacilitiesTowersOneCellGraphic = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref RelaxBuildingTerrainRequirement, "relaxBuildingTerrainRequirement", true);
            Scribe_Values.Look(ref RemoveBuildingPlaceWorkerRestrictions, "removeBuildingPlaceWorkerRestrictions", true);
            Scribe_Values.Look(ref RemoveBuildingResearchRequirements, "removeBuildingResearchRequirements", true);
            Scribe_Values.Look(ref RemoveBuildingConstructionSkillRequirement, "removeBuildingConstructionSkillRequirement", true);
            Scribe_Values.Look(ref AllowNonWallBuildingsUnderRoof, "allowNonWallBuildingsUnderRoof", true);

            Scribe_Values.Look(ref ScannersIgnoreRoofCheck, "scannersIgnoreRoofCheck", true);
            Scribe_Values.Look(ref PlantsDoNotDieToLight, "plantsDoNotDieToLight", true);

            Scribe_Values.Look(ref GroundScannerOneCellFootprint, "groundScannerOneCellFootprint", true);
            Scribe_Values.Look(ref GroundScannerOneCellGraphic, "groundScannerOneCellGraphic", true);
            Scribe_Values.Look(ref GroundScannerInteractionCellOffset, "groundScannerInteractionCellOffset", true);
            Scribe_Values.Look(ref GroundScannerAllowUnderRoof, "groundScannerAllowUnderRoof", true);
            Scribe_Values.Look(ref GroundScannerRemovePlaceWorkers, "groundScannerRemovePlaceWorkers", true);
            Scribe_Values.Look(ref GroundScannerRelaxTerrainRequirement, "groundScannerRelaxTerrainRequirement", true);

            Scribe_Values.Look(ref RepairHubOneCellFootprint, "repairHubOneCellFootprint", true);
            Scribe_Values.Look(ref RepairHubOneCellGraphic, "repairHubOneCellGraphic", true);

            Scribe_Values.Look(ref OmniFacilitiesTowersOneCellFootprint, "omniFacilitiesTowersOneCellFootprint", true);
            Scribe_Values.Look(ref OmniFacilitiesTowersOneCellGraphic, "omniFacilitiesTowersOneCellGraphic", true);
        }
    }
}
