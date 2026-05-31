# Story 009: CollapsedState

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Last Updated**: 2026-05-25
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 3h

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-014`, `TR-GAME-015`

**ADR Governing Implementation**: N/A — StaminaSystem ADR-005 패턴 확장 (서버 권위 상태 플래그)
**ADR Decision Summary**: StaminaSystem에 IsCollapsed NetworkVariable<bool> 추가. 스태미나 0 도달 시 서버에서 진입. 자력 회복(타이머) 또는 HelpInteraction 완료로 해제. FameSystem.GainFame() 연동.

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: NetworkVariable<bool> 상태 플래그 패턴 (ADR-005와 동일 계열)

---

## Acceptance Criteria

- [x] 스태미나 0 도달 시 IsCollapsed = true, 이동/공격/상호작용 차단
- [x] Collapsed 상태에서 일정 시간 경과 시 자력 회복 (IsCollapsed = false, 스태미나 일부 복구)
- [x] Collapsed NPC 근처에서 돕기 완료 시 빠른 회복 + FameSystem.GainFame() 호출
- [ ] Collapsed 플레이어 근처에서는 공격 버튼이 표시된다 (상호작용 버튼 아님) — UI Layer (epic-ui-presentation)
- [x] Collapsed 상태 진입/해제는 서버에서만 처리된다 (IsServer 가드)
- [x] Collapsed 상태에서 스태미나 자연회복이 차단된다

---

## Implementation Notes

`StaminaSystem` 확장 (신규 파일 없음, 기존 파일 수정):

```csharp
public class StaminaSystem : NetworkBehaviour
{
    // 기존 필드 유지
    public NetworkVariable<bool> IsCollapsed { get; } = new(false);

    [SerializeField] private float _selfRecoveryTime = 10f;     // Collapsed 자력 회복 대기 시간
    [SerializeField] private float _collapsedStaminaRestore = 30f; // 회복 시 복구 스태미나량
    [SerializeField] private float _helpStaminaRestore = 60f;   // 돕기 완료 시 복구량
    [SerializeField] private int _helpFameReward = 10;          // FameSystem 보상량

    private float _collapsedEntryTime;

    // 스태미나 0 도달 시 서버에서 자동 호출
    private void EnterCollapsed();

    // 자력 회복 타이머 체크 (Update 내)
    private void CheckSelfRecovery();

    // CollapsedState 해제 — 돕기 완료 시 외부에서 호출
    // FameSystem.GainFame(helperId, _helpFameReward) 호출
    public void OnHelpComplete(ulong helperId);

    // 현재 Collapsed 상태 여부 조회
    public bool GetIsCollapsed() => IsCollapsed.Value;
}
```

상호작용 버튼 결정 로직 (상호작용 시스템 또는 UI에서 참조):
- 대상이 NPC이고 IsCollapsed == true → 돕기 버튼
- 대상이 Player이고 IsCollapsed == true → 공격 버튼

`Update()` 내 Collapsed 자력 회복 체크:
- `IsCollapsed && Time.time - _collapsedEntryTime >= _selfRecoveryTime` → `IsCollapsed = false`, 스태미나 복구

---

## Out of Scope

- Collapsed NPC 무시 감지 (FameLoss 트리거) — 별도 스토리 또는 FameSystem 내에서 처리
- Collapsed 상태 UI 표시 (epic-ui-presentation)
- 돕기 버튼 렌더링 구현 (epic-ui-presentation)

---

## QA Test Cases

- **AC-1**: Collapsed 진입 + 차단
  - Given: 스태미나 = 1
  - When: TryConsume(1) 호출
  - Then: 스태미나 = 0, IsCollapsed = true, 이후 TryConsume() false 반환

- **AC-2**: 자력 회복
  - Given: IsCollapsed = true, _selfRecoveryTime 경과
  - When: Update() 실행
  - Then: IsCollapsed = false, 스태미나 = _collapsedStaminaRestore

- **AC-3**: 돕기 완료 회복
  - Given: IsCollapsed = true
  - When: OnHelpComplete(helperId) 호출
  - Then: IsCollapsed = false, 스태미나 = _helpStaminaRestore, FameSystem.GainFame(helperId) 호출 확인

- **AC-4**: Collapsed 중 자연회복 차단
  - Given: IsCollapsed = true, _lastConsumeTime 이후 5초 이상 경과
  - When: Update() 실행
  - Then: 스태미나 자연회복이 발생하지 않음 (IsCollapsed이므로 회복 로직 스킵)

- **AC-5**: 서버 가드
  - Given: IsServer = false
  - When: OnHelpComplete() 또는 내부 상태 변경 시도
  - Then: 상태 변경 없음

- **Edge-1**: 자력 회복 중 재소모 불가
  - Given: IsCollapsed = true
  - When: TryConsume(any) 호출
  - Then: false 반환 (Collapsed 차단 동작)

- **Edge-2**: OnHelpComplete 후 즉시 소모 가능
  - Given: IsCollapsed = true → OnHelpComplete 호출 직후
  - When: TryConsume(10)
  - Then: true 반환 (Collapsed 해제 후 정상 동작)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/gameplay/collapsed_state_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/collapsed_state_test.cs` (10개 NUnit)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 5/6 passing (공격 버튼 표시는 UI Layer로 DEFERRED)
**Deviations**: ADVISORY — AC-4 "공격 버튼 표시" UI 구현은 epic-ui-presentation으로 분리
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Gameplay/collapsed_state_test.cs (10개 테스트, AC-1/2/3/4/5 + Edge 커버)
**Code Review**: Pending

---

## Dependencies

- Depends on: GS-001 StaminaSystem (기존 파일 확장)
- Depends on: PE-005 FameSystem (OnHelpComplete → GainFame 호출)
- Unlocks: GS-010 TheftSystem (FameSystem 연동 패턴 확인용)
