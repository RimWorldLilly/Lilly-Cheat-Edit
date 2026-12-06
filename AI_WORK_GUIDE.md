# AI_WORK_GUIDE.md — Lilly Cheat Edit

> 작업 시작 전 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다. 빌드·경로·버전·CHANGELOG 등 공통 규칙은 베이스 README를 원본으로 사용하며 여기에 복사하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: Lilly Cheat Edit
- PackageId: `Lilly.CheatEdit`
- 저장소: https://github.com/RimWorldLilly/Lilly-Cheat-Edit
- 대상 버전: RimWorld 1.7
- Harmony ID: `lilly.cheatedit`
- 의존성: Harmony (`brrainz.harmony`)
- 목적: XML 패치와 Harmony 패치로 림월드의 일부 건설 및 게임 제한을 완화한다.

## 2. 주요 파일

| 경로 | 역할 |
|---|---|
| `About/About.xml` | 모드 정보 및 Harmony 의존성 |
| `Patches/PlantsDoNotDieToLight.xml` | 식물이 빛 때문에 죽지 않도록 하는 패치 |
| `Patches/SetDrillSizeToOneCell.xml` | 드릴 크기 관련 XML 패치 |
| `Source/Mod.cs` | Harmony 초기화 및 전체 패치 등록 |
| `Source/Patches/BuildingConstructionRestrictions.cs` | Def 상속 완료 후 벽을 제외한 건물의 건설 제한 완화 |
| `Source/Patches/ScannerRoofPatch.cs` | CompScanner.CanUseNow의 지붕 검사 우회 |
| `Source/Mod.csproj` | RimWorld 1.7 및 Harmony 참조 |
| `Build.bat` | Release 빌드 |

## 3. 스캐너 지붕 제한 패치

바닐라 `RimWorld.CompScanner.CanUseNow`는 스캐너가 지붕 아래에 있는지 `RoofUtility.IsAnyCellUnderRoof(parent)`로 검사하고, 지붕이 있으면 `CannotUseScannerRoofed`를 반환한다.

`CompScanner_CanUseNow_RoofPatch`는 해당 프로퍼티 getter에 Harmony Prefix를 적용한다. 다음 조건은 바닐라와 동일하게 유지한다.

- 스캐너가 맵에 배치되어 있어야 한다.
- 전력 컴포넌트가 있으면 전원이 켜져 있어야 한다.
- 금지(Forbidden) 상태가 아니어야 한다.
- 플레이어 세력 소유여야 한다.

위 조건을 통과하면 지붕 검사만 건너뛰고 사용 가능으로 반환한다. `CompScanner`를 상속하는 스캐너에 공통 적용되며, 지붕 검사 외의 별도 C# 로직까지 제거하는 패치는 아니다.

## 4. 건물 건설 제한 완화와 벽 제외

`BuildingConstructionRestrictions`는 `StaticConstructorOnStartup`으로 실행된다. Def 상속과 참조 해결이 끝난 시점에 `DefDatabase<ThingDef>.AllDefsListForReading`를 순회하므로, 부모 Def에서 `building.isWall`을 상속받는 벽도 정확히 판별할 수 있다.

`def.building == null`이거나 `def.IsWall`인 Def는 아무것도 변경하지 않고 건너뛴다. 나머지 건물에는 다음을 적용한다.

- `terrainAffordanceNeeded`를 `TerrainAffordanceDefOf.Light`로 변경
- `placeWorkers`를 빈 목록으로 설정하여 별도 위치 검사 제거
- `researchPrerequisites`를 빈 목록으로 설정
- `constructionSkillPrerequisite`를 0으로 설정
- `canBeUsedUnderRoof`를 true로 설정

중요: 기존 `RemoveBuildingConstructionRestrictions.xml`처럼 `placeWorkers` XML 노드 자체를 제거하지 않는다. `BuildableDef.PlaceWorkers`는 내부 목록이 null이면 null을 반환하므로, 제한을 없앨 때도 빈 목록을 사용한다.

또한 RimWorld는 XML PatchOperation 적용 후 XML 상속을 해석한다. 따라서 XML XPath에서 `building/isWall`만 검사하는 방식은 상속된 벽 Def를 놓칠 수 있다. 벽 제외 조건을 바꿀 때는 런타임의 `ThingDef.IsWall` 판정을 기준으로 유지한다.

## 5. 작업 시 주의사항

- 기존 XML 패치의 대상과 동작을 임의로 삭제하거나 축소하지 않는다.
- Harmony 패치는 실제 RimWorld 1.7 소스와 DLL API를 확인한 뒤 작성한다.
- 스캐너의 전원, 금지 상태, 소유 세력 검사는 지붕 제한 해제와 무관하므로 유지한다.
- 건설 제한 완화는 반드시 Def 상속 처리 후 실행하고, 벽(`ThingDef.IsWall`)에는 적용하지 않는다.
- 새로운 C# 파일은 `Source/` 아래에 둔다.
- 공통 빌드·버전·CHANGELOG 규칙은 베이스 README를 따른다.
- 게임 내 테스트를 하지 않았다면 기능이 정상 작동한다고 단정하지 않는다.

## 6. 알려진 검증 상태

- Harmony Prefix는 RimWorldLib의 `CompScanner.CanUseNow` 구현을 기준으로 작성했다.
- 건설 제한 코드는 RimWorld 1.7의 `ThingDef.IsWall`, `BuildableDef`, `StaticConstructorOnStartup` 동작을 기준으로 작성했다.
- GitHub 소스 변경만으로 실제 로컬 빌드 및 게임 내 작동까지 검증된 것은 아니다.
- 테스트 시 벽의 지형·배치·연구·건설 설정이 유지되는지, 일반 건물에는 기존 제한 완화가 적용되는지 확인한다.
- 스캐너는 지붕 아래 Ground Penetrating Scanner와 Long Range Mineral Scanner가 실제 작업을 진행하는지, 전원 차단·금지·소유 세력 조건이 정상적으로 차단되는지 확인한다.
