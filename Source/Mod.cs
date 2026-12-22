using System.Reflection;
using HarmonyLib;
using Lilly.CheatEdit.Patches;
using UnityEngine;
using Verse;

namespace Lilly.CheatEdit
{
    public sealed class LillyCheatEditMod : Mod
    {
        private readonly CheatEditSettings settings;
        private Vector2 settingsScrollPosition;

        public static CheatEditSettings CurrentSettings { get; private set; }

        public LillyCheatEditMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<CheatEditSettings>();
            CurrentSettings = settings;

            new Harmony("lilly.cheatedit").PatchAll(Assembly.GetExecutingAssembly());

            // Def 상속과 모든 모드의 Def 로딩이 끝난 뒤 설정을 적용한다.
            LongEventHandler.ExecuteWhenFinished(() =>
                DefSettingsApplier.ApplyIfChanged(settings, force: true));
        }

        public override string SettingsCategory()
        {
            return "LillyCheatEdit.SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Rect viewRect = new Rect(0f, 0f, inRect.width - 16f, 920f);
            Widgets.BeginScrollView(inRect, ref settingsScrollPosition, viewRect);

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(viewRect);

            listing.Label("LillyCheatEdit.SettingsIntro".Translate());
            listing.Gap(8f);

            listing.Label("LillyCheatEdit.BuildingSection".Translate());
            listing.CheckboxLabeled("LillyCheatEdit.RelaxBuildingTerrain".Translate(), ref settings.RelaxBuildingTerrainRequirement);
            listing.CheckboxLabeled("LillyCheatEdit.RemoveBuildingPlaceWorkers".Translate(), ref settings.RemoveBuildingPlaceWorkerRestrictions);
            listing.CheckboxLabeled("LillyCheatEdit.RemoveBuildingResearch".Translate(), ref settings.RemoveBuildingResearchRequirements);
            listing.CheckboxLabeled("LillyCheatEdit.RemoveBuildingSkill".Translate(), ref settings.RemoveBuildingConstructionSkillRequirement);
            listing.CheckboxLabeled("LillyCheatEdit.AllowBuildingsUnderRoof".Translate(), ref settings.AllowNonWallBuildingsUnderRoof);

            listing.Gap(8f);
            listing.Label("LillyCheatEdit.ScannerSection".Translate());
            listing.CheckboxLabeled("LillyCheatEdit.ScannerIgnoreRoof".Translate(), ref settings.ScannersIgnoreRoofCheck);

            listing.Gap(8f);
            listing.Label("LillyCheatEdit.PlantSection".Translate());
            listing.CheckboxLabeled("LillyCheatEdit.PlantsIgnoreLight".Translate(), ref settings.PlantsDoNotDieToLight);

            listing.Gap(8f);
            listing.Label("LillyCheatEdit.DrillSection".Translate());
            listing.CheckboxLabeled("LillyCheatEdit.GroundScannerSize".Translate(), ref settings.GroundScannerOneCellFootprint);
            listing.CheckboxLabeled("LillyCheatEdit.GroundScannerGraphic".Translate(), ref settings.GroundScannerOneCellGraphic);
            listing.CheckboxLabeled("LillyCheatEdit.GroundScannerInteraction".Translate(), ref settings.GroundScannerInteractionCellOffset);
            listing.CheckboxLabeled("LillyCheatEdit.GroundScannerRoof".Translate(), ref settings.GroundScannerAllowUnderRoof);
            listing.CheckboxLabeled("LillyCheatEdit.GroundScannerPlaceWorkers".Translate(), ref settings.GroundScannerRemovePlaceWorkers);
            listing.CheckboxLabeled("LillyCheatEdit.GroundScannerTerrain".Translate(), ref settings.GroundScannerRelaxTerrainRequirement);

            listing.Gap(8f);
            listing.Label("LillyCheatEdit.RepairHubSection".Translate());
            listing.CheckboxLabeled("LillyCheatEdit.RepairHubSize".Translate(), ref settings.RepairHubOneCellFootprint);
            listing.CheckboxLabeled("LillyCheatEdit.RepairHubGraphic".Translate(), ref settings.RepairHubOneCellGraphic);

            listing.Gap(8f);
            listing.Label("LillyCheatEdit.OmniSection".Translate());
            listing.CheckboxLabeled("LillyCheatEdit.OmniSize".Translate(), ref settings.OmniFacilitiesTowersOneCellFootprint);
            listing.CheckboxLabeled("LillyCheatEdit.OmniGraphic".Translate(), ref settings.OmniFacilitiesTowersOneCellGraphic);

            listing.End();
            Widgets.EndScrollView();

            // 체크박스를 변경한 프레임에 Def를 다시 적용하므로 게임 재시작 없이 설정이 반영된다.
            DefSettingsApplier.ApplyIfChanged(settings);
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            DefSettingsApplier.ApplyIfChanged(settings, force: true);
        }
    }
}
