# Lilly Cheat Edit

[메인 페이지](README.md) | [English](README.en.md) | [AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

## 개요

Lilly Cheat Edit는 RimWorld 1.7에서 일부 건물의 건설 제한, 스캐너의 지붕 검사, 식물의 광량 사망 제한, 특정 시설의 크기를 조정하는 모드입니다. 기능 대부분은 **옵션 → 모드 설정 → Lilly Cheat Edit**에서 항목별로 제어할 수 있습니다.

모든 옵션은 기본적으로 켜져 있습니다. 따라서 처음 설치했을 때는 이전 버전의 기본 동작을 유지합니다. 설정을 끄면 모드가 변경했던 Def 값을 저장해 둔 원래 값으로 복구합니다.

## 건물 건설 제한

다음 다섯 설정은 서로 독립적으로 작동합니다. 대상은 건물 Def이며, 게임이 벽으로 판정하는 `ThingDef.IsWall` 건물은 어떤 설정을 켜도 항상 제외됩니다.

| 옵션 | 기능 |
|---|---|
| 지형 요구 완화 | 건물의 지형 요구를 `Light`로 낮춥니다. |
| 배치 검사 제거 | 건물의 별도 PlaceWorker 배치 검사를 제거합니다. |
| 연구 선행 조건 제거 | 건물 건설에 필요한 연구 선행 조건을 제거합니다. |
| 건설 기술 요구 제거 | 필요한 건설 기술 수준을 0으로 설정합니다. |
| 지붕 아래 사용 허용 | 건물을 지붕 아래에서도 사용할 수 있도록 설정합니다. |

벽은 부모 Def에서 `isWall`을 상속받은 경우도 포함해 게임의 `IsWall` 판정으로 구분합니다. 벽의 원래 지형·배치·연구·건설 조건은 유지됩니다.

## 스캐너 작동

**스캐너가 지붕 아래에서도 작동하도록 허용**을 켜면 `CompScanner.CanUseNow`의 지붕 검사만 우회합니다.

다음 바닐라 조건은 그대로 유지됩니다.

- 스캐너가 맵에 배치되어 있어야 합니다.
- 전력 컴포넌트가 있는 스캐너는 전원이 켜져 있어야 합니다.
- 금지(Forbidden) 상태가 아니어야 합니다.
- 플레이어 세력 소유여야 합니다.

이 옵션을 끄면 Harmony Prefix가 원래 getter 실행을 방해하지 않으므로 바닐라 검사가 적용됩니다. 이 설정은 스캐너의 실제 작동 조건에 관한 것이며, 아래 Ground Penetrating Scanner의 설치 Def 설정과는 별개입니다.

## 식물 광량 제한

**빛 때문에 식물이 죽지 않도록 설정**을 켜면 로드된 식물 Def의 `plant.diesToLight` 값을 false로 변경합니다. 끄면 각 식물의 원래 값을 복구합니다.

## Ground Penetrating Scanner

`GroundPenetratingScanner` Def가 존재할 때 다음 항목을 각각 제어할 수 있습니다.

| 옵션 | 기능 |
|---|---|
| 설치 크기 1x1 | 실제 점유 크기(`size`)를 1x1로 변경합니다. |
| 그래픽 크기 1x1 | 표시 크기(`graphicData.drawSize`)를 1x1로 변경합니다. |
| 상호작용 칸 이동 | 상호작용 칸 오프셋을 `(0,0,1)`로 변경합니다. |
| 지붕 아래 사용 허용 | Def의 `canBeUsedUnderRoof`를 true로 설정합니다. |
| 별도 배치 검사 제거 | Ground Penetrating Scanner의 PlaceWorker 목록을 비웁니다. |
| 지형 요구 Light로 완화 | Ground Penetrating Scanner의 지형 요구를 `Light`로 변경합니다. |

이 스캐너 전용 지붕·배치·지형 옵션은 일반 건물 설정 뒤에 적용됩니다. 따라서 Ground Penetrating Scanner에서는 전용 옵션이 일반 건물 옵션보다 우선합니다.

## 선택 모드 시설 크기

아래 설정은 해당 Def를 제공하는 모드가 설치되어 있고 Def가 실제로 로드된 경우에만 적용됩니다. 대상 Def가 없으면 아무 작업도 하지 않습니다.

### Repair Hub

`RH_RepairHub_Large`에 대해 다음 항목을 따로 설정할 수 있습니다.

- 설치 크기 1x1
- 그래픽 크기 1x1

### OmniFacilities 타워

다음 Def를 대상으로 설치 크기와 그래픽 크기를 각각 제어합니다.

- `HC_OmniMechTower`
- `HC_OmniPowerTower`
- `HC_OmniPsychicTower`
- `HC_OmniPurifierTower`
- `HC_OmniTradeTower`
- `HC_OmniTrueSightTower`
- `HC_OmniAtmosphereTower`
- `HC_OmniClimateTower`
- `HC_OmniGlowTower`

OmniFacilities는 필수 의존성이 아닙니다. 해당 모드가 없더라도 Lilly Cheat Edit는 선택 Def 변경을 건너뛰고 동작합니다.

## 설정 저장 및 적용

- 체크박스를 변경하면 해당 설정이 Def에 즉시 다시 적용됩니다.
- 설정 창을 닫을 때 RimWorld의 ModSettings 저장 과정을 통해 설정이 저장됩니다.
- Def를 수정하기 전에 원래 값을 보관합니다. 옵션을 끄면 원본 값을 복구하고, 다른 활성 옵션을 다시 적용합니다.
- 새 설정 저장값이 아직 없는 경우 기본값은 true이므로 기존 기능이 갑자기 비활성화되지 않습니다.
- 설치 크기나 그래픽 크기처럼 Def의 크기 값을 바꾸는 옵션은 게임 데이터에 즉시 반영됩니다. 이미 배치된 건물의 표시 또는 점유 상태가 갱신되지 않는다면 해당 건물을 다시 배치하거나 맵을 다시 불러와 확인하세요.

## 의존성 및 호환성

- 게임 버전: RimWorld 1.7
- 필수 모드: Harmony
- 선택 대상: `RH_RepairHub_Large` 및 `HC_Omni...` Def를 제공하는 모드
- OmniFacilities는 필수 의존성이 아니며 로드 순서만 지정되어 있습니다.

모드 옵션은 한국어와 영어 번역을 제공합니다. 다른 언어는 해당 번역 파일이 추가되기 전까지 게임의 기본 키 표시 규칙을 따릅니다.
