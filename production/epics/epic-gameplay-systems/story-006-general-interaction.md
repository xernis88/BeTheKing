# Story 006: GeneralInteractionSystem (Hold Gauge)

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Last Updated**: 2026-05-25
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 2h

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-013`  <!-- tr-registry.yaml에 등록됨 2026-05-25 -->

**ADR Governing Implementation**: docs/architecture/ADR-010-general-interaction-hold-timer.md
**ADR Decision Summary**: GeneralInteractionSystem이 시간제 홀드 게이지를 구현하고 완료 시 항상 SuspicionSystem.Report()를 호출

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 홀드 타이머는 서버 권위. 홀드 시간은 SerializeField (밸런스 시 확정, 기본 2초).

---

## Acceptance Criteria

- [ ] 일반 오브젝트(상자, 레버 등) 접근 시 홀드 게이지가 시작된다
- [ ] 홀드 시간(기본 2초) 동안 입력 유지 시 상호작용이 완료된다
- [ ] 홀드 중 이동·전투 입력 시 홀드가 취소된다 (PlayerController가 이동 감지 → CancelHold() 호출)
- [ ] 홀드 완료 시 SuspicionSystem.Report() 호출된다
- [ ] 홀드 중 ESC 또는 이동 입력 시 게이지 초기화된다 (키 해제로는 취소 안 됨)

---

## Implementation Notes

`GeneralInteractionSystem` 신규 구현:

```csharp
public class GeneralInteractionSystem : NetworkBehaviour
{
    [SerializeField] private float holdDuration = 2f;

    private float _holdProgress;
    private bool _isHolding;
    private IGeneralInteractable _target;

    void Update()
    {
        if (!_isHolding || !IsOwner) return;

        _holdProgress += Time.deltaTime;  // 버튼 누른 후 자동 진행
        if (_holdProgress >= holdDuration)
            CompleteHoldServerRpc(_target.NetworkObjectId);
    }

    public void StartHold(IGeneralInteractable target)
    {
        _isHolding = true;
        _target = target;
        _holdProgress = 0f;
        // PlayerController가 이동/ESC 입력 모니터링 시작
        OnHoldStarted?.Invoke();
    }

    public void CancelHold()  // ESC 또는 이동 입력 시 PlayerController가 호출
    {
        _isHolding = false;
        _holdProgress = 0f;
        OnHoldCancelled?.Invoke();
    }

    [ServerRpc]
    private void CompleteHoldServerRpc(ulong targetNetObjId)
    {
        _target.OnInteractionComplete();
        SuspicionSystem.Instance.Report(OwnerClientId, transform.position);
        _isHolding = false;
        _holdProgress = 0f;
    }
}
```

- `GeneralInteractable`: 상자·레버 등이 구현하는 인터페이스 (OnInteractionComplete 콜백)
- LootManager에서 스폰된 드롭 아이템도 GeneralInteractable을 구현

---

## Out of Scope

- 홀드 게이지 UI (epic-ui-presentation)
- 아이템 획득 처리 (LootManager와 GeneralInteractable 계약으로 처리)

---

## QA Test Cases

- **AC-1**: 홀드 완료
  - Given: 플레이어가 상자에 접근, holdDuration = 2초
  - When: 2초간 홀드 입력 유지
  - Then: 상호작용 완료, SuspicionSystem.Report() 호출됨

- **AC-2**: 이동 입력 시 홀드 취소
  - Given: 홀드 진행 중 (_holdProgress > 0)
  - When: PlayerController가 이동 입력 감지 → CancelHold() 호출
  - Then: 홀드 취소 (_holdProgress = 0, _isHolding = false), 이동 정상 처리

- **AC-3**: 홀드 취소
  - Given: 홀드 진행 중 (_holdProgress = 1.0)
  - When: ESC 입력 또는 이동 입력 → PlayerController가 CancelHold() 호출 (키 해제로는 취소 안 됨)
  - Then: _holdProgress = 0, 상호작용 미완료, SuspicionSystem 미호출

- **AC-4**: 수상함 항상 발행
  - Given: 어떤 직업이든 일반 상호작용 완료
  - When: CompleteHoldServerRpc() 실행
  - Then: SuspicionSystem.Report() 항상 호출됨

- **Edge-1**: holdDuration 정확히 도달
  - Given: _holdProgress = holdDuration (정확히 2.0)
  - When: Update() — 조건 체크
  - Then: CompleteHoldServerRpc 호출 (>= 판정 확인)

- **Edge-2**: 홀드 시작 직후 즉시 취소
  - Given: StartHold() 직후 (_holdProgress = 0)
  - When: CancelHold()
  - Then: _holdProgress = 0, _isHolding = false, 완료 이벤트 없음

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/gameplay/general_interaction_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Integration/Gameplay/general_interaction_test.cs` (14 tests)

---

## Dependencies

- Depends on: Story 004 (SuspicionSystem — 완료 시 Report)
- Depends on: epic-core-services Story 004 (LootManager — 드롭 아이템이 GeneralInteractable)
- Unlocks: epic-progression-economy (파밍 아이템 획득 이벤트)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 5/5 passing
**Deviations**: None
**Test Evidence**: Integration test at `BeTheKing/Assets/Tests/Integration/Gameplay/general_interaction_test.cs` (14 tests, 5 fixtures)
**Code Review**: Complete — APPROVED WITH SUGGESTIONS (stale doc comments fixed inline)
