# Story 001: CoronationTrigger

> **Epic**: Victory & Endgame
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 2h
> **Last Updated**: 2026-05-25

## Context

**GDD**: `design/gdd/04-victory-endgame.md`
**Requirement**: `TR-VICT-001`, `TR-VICT-002`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: CoronationTrigger가 SessionTimeManager.OnCoronationStarted 이벤트를 구독하여 MapManager 성문 개방 + PrinceNPCAI 활성화 + ThroneZoneManager 활성화를 순서대로 실행

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: CoronationTrigger는 서버에서만 실행. MapManager.OpenGates()와 PrinceNPCAI.Activate()는 이미 epic-core-services에서 구현됨 — 호출만 연결.

---

## Acceptance Criteria

- [ ] OnCoronationStarted 이벤트 수신 시 MapManager 성문이 개방된다
- [ ] OnCoronationStarted 이벤트 수신 시 왕자 NPC가 활성화된다
- [ ] OnCoronationStarted 이벤트 수신 시 ThroneZoneManager가 활성화된다
- [ ] 전체 플레이어에게 대관식 시작 알림 ClientRpc가 전송된다

---

## Implementation Notes

`CoronationTrigger` 신규 구현:

```csharp
public class CoronationTrigger : NetworkBehaviour
{
    [SerializeField] private MapManager _mapManager;
    [SerializeField] private PrinceNPCAI _prince;
    [SerializeField] private ThroneZoneManager _throneZone;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        SessionTimeManager.Instance.OnCoronationStarted += OnCoronationStarted;
    }

    private void OnCoronationStarted()
    {
        if (!IsServer) return;

        _mapManager.OpenGates();          // TR-VICT-001: 성문 개방
        _prince.Activate();               // TR-VICT-002: 왕자 활성화
        _throneZone.SetActive(true);      // ThroneZoneManager 감지 시작
        NotifyAllClientsClientRpc();       // 전체 알림 (UI 이벤트)
    }

    [ClientRpc]
    private void NotifyAllClientsClientRpc()
    {
        OnCoronationAnnounced?.Invoke(); // HUD 알림용 정적 이벤트
    }
}
```

- 실행 순서: 성문 개방 → 왕자 활성화 → 왕좌 영역 활성화 (순서 의존성 없음, 동기 처리)
- `MapManager.OpenGates()` 및 `PrinceNPCAI.Activate()`는 해당 에픽에서 이미 구현됨

---

## Out of Scope

- 대관식 연출 (epic-ui-presentation)
- 성문 개방 시각 효과 (epic-ui-presentation)

---

## QA Test Cases

**Test file**: `tests/integration/victory/coronation_trigger_test.cs`

- **TC-VE001-1**: 성문 개방
  - Given: `MapManager` 초기화, 성문 콜라이더 활성 상태
  - When: `OnCoronationStarted` 이벤트 발행
  - Then: `MapManager.OpenGates()` 호출됨, `_gateColliders` 모두 `enabled = false`

- **TC-VE001-2**: 왕자 NPC 활성화
  - Given: `PrinceNPCAI._isInvincible = true`, `gameObject.activeSelf = false`
  - When: `OnCoronationStarted` 이벤트 발행
  - Then: `_prince.Activate()` 호출됨, `_isInvincible = false`, `gameObject.activeSelf = true`

- **TC-VE001-3**: 왕좌 영역 활성화
  - Given: `ThroneZoneManager` 비활성 상태
  - When: `OnCoronationStarted` 이벤트 발행
  - Then: `_throneZone.SetActive(true)` 호출됨

- **TC-VE001-4**: 전체 클라이언트 알림 ClientRpc
  - Given: 클라이언트 연결 상태
  - When: `OnCoronationStarted` → `NotifyAllClientsClientRpc()` 호출
  - Then: 모든 클라이언트에서 `OnCoronationAnnounced` 이벤트 발행됨

- **TC-VE001-5**: 서버 권위 가드
  - Given: 클라이언트에서 직접 호출 시도
  - When: `if (!IsServer) return` 가드 동작
  - Then: 클라이언트에서 로직 실행 없음

- **TC-VE001-6**: `SessionTimeManager.Instance` null 안전 처리
  - Given: `SessionTimeManager.Instance = null`
  - When: `OnNetworkSpawn()` 실행
  - Then: `NullReferenceException` 없이 graceful 처리

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/victory/coronation_trigger_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Integration/Gameplay/coronation_trigger_test.cs` (6/6 통과)

---

## Dependencies

- Depends on: epic-foundation Story 002 (SessionTimeManager.OnCoronationStarted)
- Depends on: epic-core-services Story 002 (MapManager.OpenGates)
- Depends on: epic-gameplay-systems Story 008 (PrinceNPCAI.Activate)
- Unlocks: Story 002 (ThroneZoneManager 활성화 후 게이지 시작 가능)

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 3/4 passing (AC-4 ClientRpc DEFERRED — NGO EditMode 검증 불가, 플레이테스트 필요)
**Deviations**:
- ADVISORY: TR-VICT-001, TR-VICT-002 미등록 (tr-registry.yaml)
- ADVISORY: 테스트 경로 불일치 (Tests/Integration/Gameplay/ vs tests/integration/victory/)
- ADVISORY: AC-4 ClientRpc 플레이테스트 필요
**Test Evidence**: Integration test — `BeTheKing/Assets/Tests/Integration/Gameplay/coronation_trigger_test.cs` (6/6)
**Code Review**: Complete — 필수 4건 수정 반영 (Awake null check, DontDestroyOnLoad 제거, SetActive→Activate, LogError 추가)
