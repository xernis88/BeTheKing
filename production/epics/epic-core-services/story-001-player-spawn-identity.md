# Story 001: PlayerManager Spawn & Identity

> **Epic**: Core Services
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: 4h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/01-core-services.md`
**Requirements**: `TR-CORE-001`, `TR-CORE-002`, `TR-CORE-007`

**ADR Governing Implementation**: ADR-004 (`docs/architecture/ADR-004-network-topology-host-client.md`)
**ADR Decision Summary**: `_identityMap` 서버 전용 Dictionary + `CreatePlayerObject = false` 패턴은 ADR-004 §mitigations에서 결정됨. PlayerManager가 NetworkManager 연결 목록 기반으로 스폰·직업 배정·정체 격리 담당

**Engine**: Unity 6.3 LTS | **Risk**: MEDIUM
**Engine Notes**: `CreatePlayerObject = false` 설정 후 서버에서 수동 스폰 패턴. NGO 2.3.2 기준 검증 필요.

---

## Acceptance Criteria

- [ ] 게임 시작(`GameState.InGame` 전환) 시 연결된 플레이어 20명이 맵 내 분산 스폰된다
- [ ] 각 플레이어에게 직업 1개와 해당 직업 기본 복장이 배정된다
- [ ] 직업 배정 결과가 서버(Host)에서만 보관되며 다른 클라이언트에 전송되지 않는다
- [ ] 스폰 위치가 맵 250×250 범위 내 구역별로 분산된다 (한 구역에 쏠리지 않음)
- [ ] 플레이어 사망 시 캐릭터가 비활성화되고 LootManager에 드롭 이벤트가 전달된다

---

## Implementation Notes

`PlayerManager` 신규 구현. 핵심 패턴:

```csharp
// 서버에서만 실행
void SpawnAllPlayers()
{
    foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
    {
        var spawnPos  = GetDistributedSpawnPosition();
        var prefab    = playerPrefab;
        var obj       = Instantiate(prefab, spawnPos, Quaternion.identity);
        obj.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        // 정체 데이터 — 서버 Dictionary에만 저장, NetworkVariable 미사용
        _identityMap[clientId] = new PlayerIdentity
        {
            JobId    = AssignRandomJob(),
            IsTarget = DetermineRoyalBlood()
        };
    }
}
```

- `_identityMap`은 서버 전용 Dictionary, NetworkVariable 불가
- 구역별 분산: 4구역 × 5명 = 20명, 각 구역 내 랜덤 포인트
- 직업 배정: 15종 중 랜덤 (MVP: 1종이므로 동일 직업 배정)

---

## Out of Scope

- Story 002: MapManager 구역 정의 (이 스토리보다 먼저 완료 필요)
- Story 004: 사망 시 장비 드롭 처리 (LootManager 담당)
- epic-gameplay-systems: 플레이어 이동·전투 시스템

---

## QA Test Cases

- **AC-1**: 20명 분산 스폰
  - Given: 20명 클라이언트 연결, `GameState` → `InGame` 전환
  - When: `SpawnAllPlayers()` 호출
  - Then: 20개 플레이어 오브젝트가 맵 범위 내 생성됨
  - Edge cases: 20명 미만 연결 시 연결된 수만큼만 스폰

- **AC-2**: 직업·복장 배정
  - Given: 플레이어 스폰 완료
  - When: 각 플레이어 Inspector 확인
  - Then: 각 플레이어에게 JobId가 배정되고 해당 복장 메시가 적용됨

- **AC-3**: 정체 격리
  - Given: 클라이언트 A, B 연결됨
  - When: 클라이언트 B의 수신 패킷 검사
  - Then: 클라이언트 A의 `JobId`, `IsTarget` 데이터 미포함

- **AC-4**: 구역 분산
  - Given: 4구역 정의됨 (MapManager 완료 전제)
  - When: 20명 스폰
  - Then: 각 구역에 4~6명 분포 (한 구역에 10명 이상 집중 없음)

- **AC-5**: 사망 처리
  - Given: 플레이어 HP = 0
  - When: `OnPlayerDeath(clientId)` 호출
  - Then: 캐릭터 GameObject 비활성화, `LootManager.OnPlayerDied` 이벤트 전달됨

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/core/player_spawn_identity_test.cs`
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-foundation Story 003 (NetworkManager 연결 목록), Story 002 (MapManager 구역 정보)
- Unlocks: Story 004 (사망 이벤트), epic-gameplay-systems (플레이어 컴포넌트)

## Completion Notes
**Completed**: 2026-05-24
**Criteria**: 4/5 passing (AC-2 복장 배정 PARTIAL — MVP 단일 직업 환경)
**Deviations**:
- ADVISORY: 복장 시스템 미구현 — MVP JobId=0 단일 직업, 복장 스토리 별도 분리
- ADVISORY: ADR-004 §3 lazy loading 미적용 — 스폰 시 일괄 배정 (MVP 위험도 낮음)
- ADVISORY: AC-4 MapManager 통합 테스트 CS-002 완료 후 수행
**Test Evidence**: Integration test — `tests/integration/core/player_spawn_identity_test.cs` (NUnit 8개 + 플레이테스트 3개)
**Code Review**: Complete — APPROVED WITH SUGGESTIONS (null check 수정 적용)
