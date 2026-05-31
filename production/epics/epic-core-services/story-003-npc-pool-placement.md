# Story 003: NPCManager Pool & Placement

> **Epic**: Core Services
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: 4h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/01-core-services.md`
**Requirements**: `TR-CORE-003`, `TR-CORE-004`, `TR-CORE-008`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: NPCManager가 오브젝트 풀링으로 3종 NPC를 관리하고 MapManager 구역 정보로 배치

**Engine**: Unity 6.3 LTS | **Risk**: MEDIUM
**Engine Notes**: 오브젝트 풀링은 Unity 6의 `ObjectPool<T>` API 사용. 네트워크 오브젝트 풀링은 NGO 2.3.2의 `NetworkObject` 풀링 패턴 확인 필요.

---

## Acceptance Criteria

- [ ] 일반 NPC ~70명이 4구역에 구역당 17~18명씩 분산 배치된다
- [ ] 자객 NPC 8~10마리가 4구역에 구역당 2~3마리씩 분산 배치된다
- [ ] 왕자 NPC 1명이 왕좌 영역에 배치되고 3일차 전까지 비활성 상태다
- [ ] NPC 스폰·반환이 오브젝트 풀링으로 처리된다 (런타임 Instantiate 없음)
- [ ] 일반 NPC 3~4명의 NpcJobId가 스폰 시점 플레이어 직업 중 하나와 동일하게 배정된다 (비주얼 메시 적용은 DisguiseSystem 담당 — 이 스토리는 JobId 배정만)
- [ ] 100 NPC 스폰 시 프레임 드롭이 발생하지 않는다

---

## Implementation Notes

`NPCManager` 신규 구현:

```csharp
public class NPCManager : NetworkBehaviour
{
    // 풀 설정
    private ObjectPool<CivilianNPC> _civilianPool;
    private ObjectPool<AssassinNPC> _assassinPool;

    void InitPools()
    {
        _civilianPool = new ObjectPool<CivilianNPC>(
            createFunc:    () => Instantiate(civilianPrefab),
            actionOnGet:   npc => npc.gameObject.SetActive(true),
            actionOnReturn: npc => npc.gameObject.SetActive(false),
            maxSize: 80
        );
    }

    void PlaceNPCs()
    {
        foreach (ZoneId zone in Enum.GetValues(typeof(ZoneId)))
        {
            if (zone == ZoneId.Center) continue;
            for (int i = 0; i < civiliansPerZone; i++)
                PlaceCivilian(zone);
            for (int i = 0; i < assassinsPerZone; i++)
                PlaceAssassin(zone);
        }
        PlacePrince(); // 왕좌 영역, 비활성
    }
}
```

- 일반 NPC 복장 카피: `PlayerManager._identityMap`에서 직업 목록 조회 → NPC에 동일 복장 적용
- 왕자 NPC: `gameObject.SetActive(false)` 상태로 배치, CoronationTrigger에서 활성화

---

## Out of Scope

- NPC AI 행동 (epic-gameplay-systems 2-D 담당)
- 복장 카피 비주얼 (Skin/Mesh 교체는 DisguiseSystem 담당)

---

## QA Test Cases

- **AC-1**: 일반 NPC 구역 분산
  - Given: MapManager 4구역 정의됨
  - When: `PlaceNPCs()` 호출
  - Then: 각 구역에 15~20명의 일반 NPC 존재 (총 ~70명)

- **AC-2**: 자객 NPC 구역 분산
  - Given: 위와 동일
  - When: `PlaceNPCs()` 호출
  - Then: 각 구역에 2~3마리 자객 NPC, 총 8~10마리

- **AC-3**: 왕자 NPC 초기 비활성
  - Given: 게임 시작, Day 1
  - When: 왕좌 영역 확인
  - Then: 왕자 NPC가 위치하지만 `gameObject.activeSelf == false`

- **AC-4**: 오브젝트 풀링 검증
  - Given: NPCManager 초기화 완료
  - When: 80 NPC 스폰 → 전체 반환 → 재스폰
  - Then: 재스폰 시 새 Instantiate 호출 없음 (풀에서 재사용)

- **AC-5**: 성능 기준
  - Given: 씬에 플레이어 20명 + NPC 80마리
  - When: 1분간 정상 플레이
  - Then: Editor 기준 60fps 유지 (프레임 드롭 없음)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/core/npc_pool_placement_test.cs`
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 002 (구역 정보), Story 001 (직업 복장 정보)
- Unlocks: epic-gameplay-systems 2-D (NPC AI 행동)

## Completion Notes
**Completed**: 2026-05-24
**Criteria**: 4/6 passing (AC-4 풀링 재사용, AC-6 성능 기준 — DEFERRED: 플레이테스트 필요)
**Deviations**:
- ADVISORY: `PlacePrince()` Spawn 후 SetActive(false) — NGO 2.3.2 클라이언트 동기화 플레이테스트 검증 필요
- ADVISORY: `Mathf.Clamp` L.181 — `[Range(3,4)]` 중복
- ADVISORY: `GameNetworkManager.Instance` null 체크 누락 (L.179)
- ADVISORY: `CivilianNpc` 클래스 NPCManager.cs 내 정의 (별도 파일 권장)
**Test Evidence**: `tests/integration/core/npc_pool_placement_test.cs` (NUnit 7개 + 플레이테스트 3 시나리오)
**Code Review**: APPROVED WITH SUGGESTIONS (2026-05-24)
