using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.CheatEdit.Patches
{
    /// <summary>
    /// When enabled, bypasses only the scanner roof test.
    /// Power, spawn, forbidden, and player-faction checks remain unchanged.
    /// </summary>
    [HarmonyPatch(typeof(CompScanner), nameof(CompScanner.CanUseNow), MethodType.Getter)]
    internal static class CompScanner_CanUseNow_RoofPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(CompScanner __instance, ref AcceptanceReport __result)
        {
            if (LillyCheatEditMod.CurrentSettings?.ScannersIgnoreRoofCheck != true)
            {
                return true;
            }

            if (!__instance.parent.Spawned)
            {
                return true;
            }

            CompPowerTrader powerComp = __instance.parent.GetComp<CompPowerTrader>();
            if (powerComp != null && !powerComp.PowerOn)
            {
                return true;
            }

            CompForbiddable forbiddable = __instance.parent.GetComp<CompForbiddable>();
            if (forbiddable != null && forbiddable.Forbidden)
            {
                return true;
            }

            if (__instance.parent.Faction != Faction.OfPlayer)
            {
                return true;
            }

            __result = true;
            return false;
        }
    }
}
