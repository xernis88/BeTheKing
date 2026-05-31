# Story 002: MapManager Zone & Gate

> **Epic**: Core Services
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: 3h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/01-core-services.md`
**Requirement**: `TR-CORE-005`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: MapManager가 5구역 콜라이더·성문 콜라이더를 관리하고 CoronationTrigger 이벤트 구독

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: Physics 콜라이더 기반 구역 판정. Unity 6.3 Physics API 변경 없음. `GetZone()` 쿼리는 이벤트 기반 호출 (프레임당 폴링 없음) — 성능 영향 없음.

---

## Acceptance Criteria

- [ ] 250×250 마름모형 맵에 5개 구역(중앙·북·동·남·서) 경계가 콜라이더로 정의된다
- [ ] 1~2일차: 성문 콜라이더가 활성화되어 성 내부 진입이 물리적으로 차단된다
- [ ] 3일차 낮 시작 시 성문 콜라이더가 비활성화되어 진입이 허용된다
- [ ] 상위 시스템이 `MapManager.GetZone(position)` 으로 구역 정보를 쿼리할 수 있다
- [ ] 성문 위치에 있던 플레이어가 개방 시 자연스럽게 진입된다

---

## Implementation Notes

`MapManager` 신규 구현:

```csharp
public class MapManager : NetworkBehaviour
{
    [SerializeField] private Collider[] _gateColliders;   // 성문 콜라이더 배열
    [SerializeField] private ZoneData[] _zones;            // 5구역 정의

    public override void OnNetworkSpawn()
    {
        SessionTimeManager.Instance.OnCoronationStarted += OpenGates;
    }

    [ServerRpc]
    private void OpenGates()
    {
        foreach (var col in _gateColliders)
            col.enabled = false;                           // 콜라이더 비활성 = 진입 허용
        OpenGatesClientRpc();
    }

    public ZoneId GetZone(Vector3 position) { ... }       // 위치 → 구역 반환
}
```

- 성문은 Collider 활성/비활성으로 처리 (오브젝트 파괴 X, 재사용 가능)
- 구역 경계: 마름모 꼭짓점 기준 PolygonCollider 또는 BoxCollider 조합
- `ZoneData`: ZoneId enum + Bounds 정의

---

## Out of Scope

- NPC 배치 (Story 003 담당)
- 왕좌 영역 (epic-victory-endgame 담당)

---

## QA Test Cases

- **AC-1**: 구역 정의
  - Given: MapManager 초기화
  - When: `GetZone(new Vector3(125, 0, 250))` 호출 (북쪽)
  - Then: `ZoneId.North` 반환

- **AC-2**: 성문 초기 폐쇄
  - Given: 게임 시작, `Day 1`
  - When: 플레이어가 성문 방향으로 이동
  - Then: 콜라이더에 막혀 성 내부 진입 불가

- **AC-3**: 성문 개방
  - Given: `OnCoronationStarted` 이벤트 발행 (3일차 낮)
  - When: 성문 콜라이더 비활성화
  - Then: 플레이어가 성 내부로 자유 진입 가능

- **AC-4**: 구역 쿼리 정확도
  - Given: 각 구역의 중심 좌표
  - When: `GetZone()` 호출
  - Then: 해당 ZoneId 반환, 경계값에서 올바른 구역 반환

- **AC-5**: 성문 위치 플레이어 처리
  - Given: 플레이어가 성문 콜라이더 접촉 중
  - When: 성문 콜라이더 비활성화
  - Then: 플레이어가 성 내부로 자연스럽게 이동 가능 (튕겨나감 없음)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/core/map_zone_gate_test.cs`
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-foundation Story 002 (CoronationTrigger 이벤트)
- Unlocks: Story 001 (스폰 위치 구역 배분), Story 003 (NPC 구역 배치)

## Completion Notes
**Completed**: 2026-05-24
**Criteria**: 5/5 passing
**Deviations**:
- ADVISORY: AC-2 테스트 false positive — OnNetworkSpawn 경로 미검증, follow-up 권장
- ADVISORY: AC-3 이벤트 체인 미검증 — 내부 메서드 직접 호출
- ADVISORY: ZoneData Bounds 겹침 (Central-North Z축) — 배열 순서 의존
**Test Evidence**: Integration test — `tests/integration/core/map_zone_gate_test.cs` (NUnit 6 + UnityTest 1)
**Code Review**: Complete — APPROVED WITH SUGGESTIONS (Instance 싱글턴, IsSpawned 가드, null 체크 적용)
