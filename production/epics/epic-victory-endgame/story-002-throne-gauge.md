# Story 002: ThroneZoneManager & RoyalGaugeSystem

> **Epic**: Victory & Endgame
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 3h
> **Last Updated**: 2026-05-25

## Context

**GDD**: `design/gdd/04-victory-endgame.md`
**Requirement**: `TR-VICT-003`, `TR-VICT-004`, `TR-VICT-006`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: ThroneZoneManager가 트리거 콜라이더로 진입/이탈 이벤트를 발행하고, RoyalGaugeSystem이 1초당 1포인트 게이지를 관리하며 이탈 시 즉시 초기화 + 누적 포인트 적립

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 트리거 콜라이더 서버 전용 처리. NetworkVariable<float>으로 각 플레이어 게이지 동기화.

---

## Acceptance Criteria

- [x] 왕좌 영역 진입 시 해당 플레이어 게이지가 1초당 1씩 상승한다
- [x] 영역 이탈 즉시 게이지가 0으로 초기화된다
- [x] 이탈 시 그간 쌓인 게이지가 누적 포인트(cumulativePoints)에 가산된다
- [x] 게이지 120 도달 시 VictoryManager에 즉시 승리 이벤트를 전달한다

---

## Implementation Notes

`ThroneZoneManager` + `RoyalGaugeSystem` 신규 구현:

```csharp
public class ThroneZoneManager : NetworkBehaviour
{
    [SerializeField] private Collider _zoneTrigger;
    [SerializeField] private RoyalGaugeSystem _gaugeSystem;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;
        if (other.TryGetComponent<NetworkObject>(out var netObj))
            _gaugeSystem.OnPlayerEnter(netObj.OwnerClientId);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsServer) return;
        if (other.TryGetComponent<NetworkObject>(out var netObj))
            _gaugeSystem.OnPlayerExit(netObj.OwnerClientId);
    }
}

public class RoyalGaugeSystem : NetworkBehaviour
{
    private const float MaxGauge = 120f; // 2분

    private readonly Dictionary<ulong, float> _gauges = new();
    private readonly Dictionary<ulong, float> _cumulative = new();
    private readonly HashSet<ulong> _inZone = new();

    public void OnPlayerEnter(ulong clientId) => _inZone.Add(clientId);

    public void OnPlayerExit(ulong clientId)
    {
        _inZone.Remove(clientId);
        if (_gauges.TryGetValue(clientId, out float g))
        {
            _cumulative[clientId] = _cumulative.GetValueOrDefault(clientId) + g;
            _gauges[clientId] = 0f;
            SyncGaugeClientRpc(clientId, 0f, _cumulative[clientId]);
        }
    }

    void Update()
    {
        if (!IsServer) return;
        foreach (var clientId in _inZone)
        {
            _gauges[clientId] = _gauges.GetValueOrDefault(clientId) + Time.deltaTime;
            SyncGaugeClientRpc(clientId, _gauges[clientId], _cumulative.GetValueOrDefault(clientId));

            if (_gauges[clientId] >= MaxGauge)
                VictoryManager.Instance.DeclareVictory(clientId, VictoryReason.GaugeFull);
        }
    }
}
```

---

## Out of Scope

- 게이지 UI 표시 (Story 004)
- 왕좌 영역 내 사망 시 게이지 초기화 (VictoryManager 또는 PlayerManager 연동)

---

## QA Test Cases

**Test file**: `tests/unit/victory/throne_gauge_test.cs`
**Formulas**: 게이지 상승 = 1/초, 최대값 = 120, 누적 = Σ(이탈 전 게이지)

- **TC-VE002-1**: 게이지 상승 속도
  - Given: 플레이어 왕좌 영역 진입, `_inZone.Add(clientId)`
  - When: `SimulateUpdate(60f)` — 60초 경과
  - Then: `_gauges[clientId] ≈ 60.0f (±0.1f)`

- **TC-VE002-2**: 이탈 즉시 초기화 + 누적 적립
  - Given: `_gauges[clientId] = 80`
  - When: `OnPlayerExit(clientId)` 호출
  - Then: `_gauges[clientId] = 0`, `_cumulative[clientId] += 80`

- **TC-VE002-3**: 누적 포인트 2회 이탈
  - Given: 1차 이탈 cumulative = 50, 이후 재진입 → gauge = 30
  - When: `OnPlayerExit()` 2회 호출
  - Then: `_cumulative[clientId] = 80`

- **TC-VE002-4**: 120 도달 즉시 승리
  - Given: 플레이어 영역 내 지속
  - When: `_gauges[clientId] >= 120`
  - Then: `VictoryManager.DeclareVictory(clientId, GaugeFull)` 호출됨

- **TC-VE002-5**: SyncGaugeClientRpc 이탈 시 파라미터
  - Given: `_gauges[clientId] = 50`, `_cumulative[clientId] = 30`
  - When: `OnPlayerExit(clientId)` 호출
  - Then: `SyncGaugeClientRpc(clientId, 0f, 80f)` 정확한 파라미터로 호출됨

- **TC-VE002-6**: 게이지 119 이탈 (GDD Edge Case)
  - Given: `_gauges[clientId] = 119`, 승리 조건 미충족 상태
  - When: `OnPlayerExit(clientId)` 호출
  - Then: `_gauges = 0`, `_cumulative += 119`, `DeclareVictory` 호출 없음

- **TC-VE002-7**: 여러 플레이어 동시 진입 — 독립 게이지
  - Given: clientId A, B 동시 `_inZone`에 추가
  - When: `SimulateUpdate(30f)`
  - Then: `_gauges[A] ≈ 30`, `_gauges[B] ≈ 30` (서로 독립)

- **TC-VE002-8**: 영역 내 0명 — Update 부하 없음
  - Given: `_inZone.Count = 0`
  - When: `Update()` 실행
  - Then: `SyncGaugeClientRpc` 호출 없음

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/victory/throne_gauge_test.cs`
**Status**: [x] BeTheKing/Assets/Tests/Unit/Gameplay/throne_gauge_test.cs — 9 테스트 케이스 (TC-VE002-1 ~ TC-VE002-8 + TC-VE002-4b 재발화 방지) — 9/9 통과

---

## Dependencies

- Depends on: Story 001 (CoronationTrigger — ThroneZoneManager 활성화)
- Unlocks: Story 003 (VictoryManager.DeclareVictory 수신)
- Unlocks: Story 004 (RoyalGaugeVisibility — 게이지 값 동기화)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing
**Deviations**:
- ADVISORY: TR-VICT-003/004/006 미등록 (tech debt 등록됨)
- ADVISORY: Story Engine Notes "NetworkVariable" 기술 vs 실제 ClientRpc 구현 불일치 (tech debt 등록됨)
**Test Evidence**: Logic — `BeTheKing/Assets/Tests/Unit/Gameplay/throne_gauge_test.cs` (9/9 통과)
**Code Review**: Complete — 6개 필수 항목 수정 후 승인 (재발화 방지, cumulative 보정, SortedSet 결정성, SyncRpc internal, doc comments, Tick 분리)
