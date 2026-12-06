using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Lilly.CheatEdit.Patches
{
    /// <summary>
    /// 건설 제한 완화는 Def 상속이 완료된 뒤 적용한다.
    /// 게임의 ThingDef.IsWall 판정을 사용하므로 부모 Def에서 상속된 벽도 제외된다.
    /// </summary>
    [StaticConstructorOnStartup]
    internal static class BuildingConstructionRestrictions
    {
        static BuildingConstructionRestrictions()
        {
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                // 벽은 원래의 지형·배치·연구·건설 조건을 그대로 유지한다.
                if (def.building == null || def.IsWall)
                {
                    continue;
                }

                // 지형 건설 요구를 가장 낮은 단계로 완화한다.
                def.terrainAffordanceNeeded = TerrainAffordanceDefOf.Light;

                // PlaceWorker 제한을 제거하되 null이 아닌 빈 목록으로 유지한다.
                def.placeWorkers = new List<Type>();

                // 연구 선행 조건과 건설 기술 요구를 제거한다.
                def.researchPrerequisites = new List<ResearchProjectDef>();
                def.constructionSkillPrerequisite = 0;

                // 지붕 아래 사용을 허용한다.
                def.canBeUsedUnderRoof = true;
            }
        }
    }
}
