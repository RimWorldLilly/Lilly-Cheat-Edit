using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.CheatEdit.Patches
{
    /// <summary>
    /// CompScanner의 지붕 검사만 우회한다.
    /// 전원, 금지 상태, 플레이어 소유 여부 검사는 바닐라와 동일하게 유지한다.
    /// </summary>
    [HarmonyPatch(typeof(CompScanner), nameof(CompScanner.CanUseNow), MethodType.Getter)]
    internal static class CompScanner_CanUseNow_RoofPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(CompScanner __instance, ref AcceptanceReport __result)
        {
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

            // 지붕 여부만 무시하고, 나머지 사용 조건은 모두 통과한 상태로 반환한다.
            __result = true;
            return false;
        }
    }
}
