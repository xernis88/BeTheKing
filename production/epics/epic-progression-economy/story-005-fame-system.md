# Story 005: FameSystem

> **Epic**: Progression & Economy
> **Status**: Complete
> **Last Updated**: 2026-05-25
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 2h

## Context

**GDD**: `design/gdd/03-progression-economy.md`
**Requirement**: `TR-PROG-004`

**ADR Governing Implementation**: docs/architecture/ADR-012-fame-system-server-dictionary.md
**ADR Decision Summary**: FameSystem이 서버 전용 Dictionary로 명성 수치를 관리하고, GainFame/LoseFame API로 타 시스템의 이벤트를 수신하여 NPC 접근 조건 체크에 사용

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 서버 전용 Dictionary 패턴 (ADR-006, ADR-011과 동일 계열)

---

## Acceptance Criteria

- [x] GainFame(clientId, amount) 호출 시 명성이 증가한다
- [x] LoseFame(clientId, amount) 호출 시 명성이 감소하며 0 미만으로 내려가지 않는다
- [x] CheckFame(clientId, required) 호출 시 현재 명성이 required 이상이면 true를 반환한다
- [x] 명성 수치는 소비되지 않는다 — CheckFame 호출 후에도 수치 유지
- [x] 서버에서만 상태가 변경된다 (IsServer 가드)

---

## Implementation Notes

`FameSystem` 신규 구현:

```csharp
public class FameSystem : NetworkBehaviour
{
    private readonly Dictionary<ulong, int> _playerFame = new();

    public static FameSystem Instance { get; private set; }

    // 명성 증가 — Collapsed NPC 돕기, 도둑 저지 등
    public void GainFame(ulong clientId, int amount);

    // 명성 감소 — 도둑질 발각, Collapsed NPC 무시 등. 하한선 0.
    public void LoseFame(ulong clientId, int amount);

    // NPC 접근 조건 체크 — 소비 없음
    public bool CheckFame(ulong clientId, int required);

    // 현재 명성 조회 (서버 전용)
    public int GetFame(ulong clientId);
}
```

- 호출처:
  - `CollapsedSystem.OnHelpComplete()` → `GainFame()`
  - `TheftSystem.OnTheftDetected()` → `LoseFame()`
  - `CollapsedSystem.OnNPCIgnored()` → `LoseFame()`
  - NPC 상호작용 진입 조건 체크 → `CheckFame()`

---

## Out of Scope

- 명성 수치 UI 표시 (epic-ui-presentation)
- 경쟁 이벤트 진입 조건 체크 로직 (경쟁 이벤트 스토리에서 처리)
- 명성 획득/감소 수치 밸런싱 (SerializeField로 노출, 밸런스 단계에서 확정)

---

## QA Test Cases

- **AC-1**: 명성 증가
  - Given: clientId 명성 = 0
  - When: GainFame(clientId, 10)
  - Then: GetFame(clientId) == 10

- **AC-2**: 명성 감소 + 0 하한선
  - Given: clientId 명성 = 5
  - When: LoseFame(clientId, 10)
  - Then: GetFame(clientId) == 0 (음수 불가)

- **AC-3**: CheckFame 통과
  - Given: clientId 명성 = 30
  - When: CheckFame(clientId, 20)
  - Then: true 반환, 이후 GetFame(clientId) == 30 (소비 없음)

- **AC-4**: CheckFame 실패
  - Given: clientId 명성 = 10
  - When: CheckFame(clientId, 20)
  - Then: false 반환

- **Edge-1**: 초기 상태(미등록) CheckFame
  - Given: clientId 딕셔너리 미등록
  - When: CheckFame(clientId, 0)
  - Then: true (명성 0 >= required 0)

- **Edge-2**: 복수 플레이어 독립
  - Given: 플레이어1 명성 50, 플레이어2 명성 10
  - When: CheckFame(player2, 20)
  - Then: false (플레이어1 명성 영향 없음)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/progression/fame_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Progression/fame_system_test.cs` (10개 NUnit)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 5/5 passing
**Deviations**: None
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Progression/fame_system_test.cs (10개 테스트, AC-1~4 + Edge-1~2 커버)
**Code Review**: Pending

---

## Dependencies

- Depends on: PE-001 (CurrencySystem 패턴 참조)
- Unlocks: GS-009 CollapsedState (FameSystem.GainFame/LoseFame 호출)
- Unlocks: GS-010 TheftSystem (FameSystem.LoseFame 호출)
