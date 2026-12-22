# AI_WORK_GUIDE.md — Lilly Cheat Edit

> 작업 시작 전 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다. 빌드·경로·버전·CHANGELOG 등 공통 규칙은 베이스 README를 원본으로 사용한다.

## 1. 프로젝트 개요

- 모드: Lilly Cheat Edit
- PackageId: `Lilly.CheatEdit`
- 저장소: https://github.com/RimWorldLilly/Lilly-Cheat-Edit
- 대상: RimWorld 1.7
- Harmony ID: `lilly.cheatedit`
- 필수 의존성: Harmony (`brrainz.harmony`)
- 선택 Def 대상: `RH_RepairHub_Large`, OmniFacilities의 `HC_Omni*Tower` Def
- 목적: 건물 건설 제한, 스캐너 지붕 검사, 식물 광량 사망, 스캐너/시설 크기를 옵션별로 조정한다.

## 2. 핵심 파일

| 경로 | 역할 |
|---|---|
| `About/About.xml` | 모드 정보, Harmony 의존성, 모드 아이콘, 버전 |
| `Textures/Lilly_64.png` | 모드 및 옵션 항목 아이콘 |
| `Source/Mod.cs` | Mod 초기화, 설정 UI, Harmony 등록, Def 설정 최초 적용 |
| `Source/CheatEditSettings.cs` | 저장되는 ModSettings 및 기본값 |
| `Source/Patches/DefSettingsApplier.cs` | Def 원본 값 보관, 옵션 적용 및 원본 복원 |
| `Source/Patches/ScannerRoofPatch.cs` | CompScanner.CanUseNow의 지붕 검사 Prefix |
| `Source/Mod.csproj` | net10.0, RimWorld 1.7 및 Harmony 참조 |
| `Build.bat` | Release 빌드 |
| `Languages/Korean/Keyed/LillyCheatEdit.xml` | 한국어 옵션 UI |
| `Languages/English/Keyed/LillyCheatEdit.xml` | 영어 옵션 UI |

## 3. 옵션 구조

기존 기능의 기본 동작을 유지하기 위해 모든 옵션의 기본값은 활성화(true)다.

### 건설 제한 — 벽 제외

`DefSettingsApplier`는 Def 로딩 완료 후 건물을 확인한다. `ThingDef.IsWall`인 건물은 언제나 제외한다. 비벽 건물에 다음 옵션을 독립적으로 적용한다.

- `RelaxBuildingTerrainRequirement`: 지형 요구를 `TerrainAffordanceDefOf.Light`로 변경
- `RemoveBuildingPlaceWorkerRestrictions`: PlaceWorker 목록을 빈 목록으로 설정
- `RemoveBuildingResearchRequirements`: 연구 선행 조건을 빈 목록으로 설정
- `RemoveBuildingConstructionSkillRequirement`: 건설 기술 요구를 0으로 설정
- `AllowNonWallBuildingsUnderRoof`: 지붕 아래 사용 허용

### 스캐너 및 식물

- `ScannersIgnoreRoofCheck`: 켜면 CompScanner.CanUseNow의 지붕 검사만 우회한다. 스폰, 전원, 금지 여부, 플레이어 세력 검사는 그대로 통과해야 한다. 끄면 원래 바닐라 getter를 실행한다.
- `PlantsDoNotDieToLight`: 켜면 식물 ThingDef의 `plant.diesToLight`를 false로 변경한다.

### Ground Penetrating Scanner

다음 옵션은 `GroundPenetratingScanner` Def가 존재할 때만 적용한다.

- `GroundScannerOneCellFootprint`: `ThingDef.size = (1,1)`
- `GroundScannerOneCellGraphic`: `graphicData.drawSize = (1,1)`
- `GroundScannerInteractionCellOffset`: `interactionCellOffset = (0,0,1)`
- `GroundScannerAllowUnderRoof`: `canBeUsedUnderRoof = true`
- `GroundScannerRemovePlaceWorkers`: PlaceWorker 목록 제거
- `GroundScannerRelaxTerrainRequirement`: 지형 요구를 Light로 변경

스캐너 전용 지붕·배치 검사·지형 설정은 일반 비벽 건물 설정 뒤에 적용되므로 해당 Def에서는 스캐너 전용 설정이 우선한다.

### 선택적 모드 시설 크기

- `RepairHubOneCellFootprint`, `RepairHubOneCellGraphic`: `RH_RepairHub_Large`의 설치/그래픽 크기
- `OmniFacilitiesTowersOneCellFootprint`, `OmniFacilitiesTowersOneCellGraphic`: 지원되는 `HC_Omni...` 타워 Def들의 설치/그래픽 크기

대상 Def가 없으면 건너뛴다. OmniFacilities는 필수 의존성이 아니며 `loadAfter` 대상만 유지한다.

## 4. 설정 적용 및 복원

- ModSettings는 `Scribe_Values.Look`로 저장한다.
- `[StaticConstructorOnStartup]`으로 Def 상속과 모든 Def 로딩이 끝난 뒤 최초 적용한다.
- 설정 창에서 체크가 바뀌면 설정 마스크를 비교해 변경된 경우에만 Def 적용 루틴을 실행한다.
- 각 대상 ThingDef의 원본 값을 한 번 보관한다. 설정이 꺼지면 모드 적용 전 값으로 되돌린 뒤 현재 활성 옵션을 다시 적용한다.
- 여러 번 적용해도 빈 목록이나 1x1 값이 원본으로 오인되지 않도록 최초 스냅샷을 재사용한다.
- 기능을 추가하거나 Def 필드를 더 수정할 때는 스냅샷, 복원, 설정 마스크, UI, 한국어/영어 번역을 함께 갱신한다.

## 5. 작업 시 주의사항

- 벽 제외 기준은 계속 `ThingDef.IsWall`을 사용한다. XML XPath의 직접 필드 검사로 대체하지 않는다.
- `placeWorkers` 및 `researchPrerequisites` 제한을 제거할 때 null이 아닌 빈 목록을 사용한다.
- Optional Def는 정확한 DefName으로 찾아 존재하는 경우에만 변경한다.
- Harmony Prefix는 스캐너의 비지붕 조건 이외의 바닐라 검사까지 무력화하지 않는다.
- 새 설정은 기본값과 구버전 세이브의 기본값을 함께 고려한다. 기존 저장값이 없는 신규 필드는 기존 모드 동작을 유지하도록 true를 기본값으로 둔다.
- RimWorld 1.7 실제 참조 DLL API를 기준으로 작업한다. 게임 루트의 `Assembly-CSharp.dll`, `UnityStubs.dll`, Harmony 3.0의 `0Harmony.dll`을 참조한다.
- `Build.bat` 및 `Source/Mod.csproj`의 상대경로를 임의로 변경하지 않는다.
- 프로젝트 파일과 빌드 스크립트는 실제 프로젝트명 `Mod.csproj`를 유지한다.
- 게임 내 테스트를 하지 않았다면 정상 작동을 단정하지 않는다.

## 6. 알려진 검증 상태

- 원본 Def 필드 및 스캐너 getter는 RimWorldLib의 RimWorld 1.7 Assembly-CSharp 소스와 기존 모드 코드에 맞춰 사용한다.
- GitHub 소스 변경만으로 실제 로컬 빌드나 게임 내 테스트가 수행된 것은 아니다.
- 테스트 시 새 설치에서 모든 옵션이 켜진 경우 구버전과 같은 효과인지, 각 옵션을 끄면 원본 값이 복구되는지, 벽은 항상 제외되는지 확인한다.
- 선택적 Def가 없는 상태에서도 오류 없이 로드되는지 확인한다.
