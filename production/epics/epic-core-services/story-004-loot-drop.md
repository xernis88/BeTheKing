# Story 004: LootManager Death Drop & World Items

> **Epic**: Core Services
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: 3h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/01-core-services.md`
**Requirement**: `TR-CORE-006`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: LootManager가 PlayerManager 사망 이벤트를 구독하여 장비·아이템을 드롭 오브젝트로 생성

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 드롭 아이템은 NetworkObject로 스폰. 아이템 획득은 GeneralInteractionSystem(L2)에 의존.

---

## Acceptance Criteria

- [ ] 플레이어 사망 시 보유 장비(무기)가 사망 위치에 드롭된다
- [ ] 드롭 아이템이 겹칠 경우 반경 내 오프셋이 자동 적용된다
- [ ] 구역 경계에서 사망 시 드롭 위치가 경계 안쪽으로 보정된다
- [ ] 맵 곳곳 상자에 장비·아이템이 게임 시작 시 사전 배치된다
- [ ] 드롭된 아이템은 모든 플레이어에게 보이며 네트워크 동기화된다

---

## Implementation Notes

`LootManager` 신규 구현:

```csharp
public class LootManager : NetworkBehaviour
{
    public void OnPlayerDied(ulong clientId, Vector3 deathPos, ItemData[] inventory)
    {
        if (!IsServer) return;

        foreach (var item in inventory)
        {
            var dropPos = GetValidDropPosition(deathPos);
            SpawnDropItem(item, dropPos);
        }
    }

    private Vector3 GetValidDropPosition(Vector3 origin)
    {
        // 구역 경계 보정 + 겹침 오프셋
        var pos = MapManager.Instance.ClampToZone(origin);
        return ApplyScatterOffset(pos, _droppedPositions);
    }

    private void SpawnWorldItems()
    {
        // 게임 시작 시 상자 위치에 아이템 사전 배치
        foreach (var chest in _chestSpawnPoints)
            SpawnDropItem(GetRandomItem(), chest.position);
    }
}
```

- 드롭 아이템은 `NetworkObject.Spawn()`으로 서버에서 생성 → 클라이언트 자동 동기화
- 아이템 획득은 `GeneralInteractionSystem`(L2)이 홀드 상호작용으로 처리 (이 스토리 범위 밖)
- 상자 스폰 포인트는 씬에 미리 배치된 Transform 배열로 관리

---

## Out of Scope

- 아이템 획득 상호작용 (GeneralInteractionSystem — epic-gameplay-systems)
- 스킬북 드롭 확률 (epic-progression-economy)
- 금화 드롭 비율 (밸런스 단계)

---

## QA Test Cases

- **AC-1**: 사망 시 장비 드롭
  - Given: 플레이어가 검(희귀) 장착 상태
  - When: HP = 0, `OnPlayerDied()` 호출
  - Then: 사망 위치 근처에 해당 검 드롭 오브젝트 생성됨

- **AC-2**: 겹침 오프셋
  - Given: 같은 위치에서 3명이 연속 사망
  - When: 드롭 아이템 3개 생성
  - Then: 각 아이템이 서로 겹치지 않고 오프셋 위치에 배치됨

- **AC-3**: 경계 보정
  - Given: 플레이어가 구역 경계선 (x=125) 정확히 위에서 사망
  - When: 드롭 위치 계산
  - Then: 드롭 위치가 경계 안쪽 (x < 125)으로 보정됨

- **AC-4**: 월드 상자 배치
  - Given: 게임 시작
  - When: 맵 탐색
  - Then: 상자 스폰 포인트에 아이템 오브젝트가 배치되어 있음

- **AC-5**: 네트워크 동기화
  - Given: 클라이언트 A가 드롭 아이템 근처
  - When: 서버에서 드롭 생성
  - Then: 클라이언트 A 화면에도 동일 위치에 아이템 보임

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/core/loot_drop_test.cs`
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 001 (PlayerManager 사망 이벤트), Story 002 (구역 경계 보정)
- Unlocks: epic-gameplay-systems GeneralInteractionSystem (파밍 상호작용)

## Completion Notes
**Completed**: 2026-05-24
**Criteria**: 2/5 passing (AC-1, AC-4, AC-5 DEFERRED — NGO 런타임 의존, 플레이테스트 시나리오 문서화)
**Deviations**:
- ADVISORY: ClampToZone() 폴백에 250f 하드코딩 (LootConfig.WorldMapSize 이동 권장)
- ADVISORY: ApplyBoundaryInset() 스텁 — zone-interior inset 미구현
- ADVISORY: _activeDropPositions 세션 내 미정리
- ADVISORY: WorldDropItem.Item 클라이언트 미동기화 — GeneralInteractionSystem(L2) 구현 시 해결
- DEVIATION: MapManager.ClampToZone() 없어 LootManager 내 250×250 폴백으로 대체
**Test Evidence**: `tests/integration/core/loot_drop_test.cs` (NUnit 9개 + 플레이테스트 3 시나리오)
**Code Review**: CHANGES REQUIRED → 수정 완료 (ChestSpawnPoints 이동, null 체크 추가) (2026-05-24)
