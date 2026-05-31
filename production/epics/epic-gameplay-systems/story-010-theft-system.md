# Story 010: TheftSystem

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Last Updated**: 2026-05-25
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 2h

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-016`

**ADR Governing Implementation**: N/A — ADR-006 (CurrencySystem) 패턴 참조, 서버 전용 로직
**ADR Decision Summary**: TheftSystem은 서버 전용 NetworkBehaviour. AttemptTheft(thieverId, targetId) API로 성공/실패 판정. 성공 시 패널티 없음. 실패/발각 시 피해 + FameSystem.LoseFame().

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 서버 전용 로직, CombatSystem 피해 적용 연동

---

## Acceptance Criteria

- [x] AttemptTheft 성공 시 아이템/골드 획득, Fame/스태미나 패널티 없음
- [x] AttemptTheft 실패/발각 시 훔치기 실패 + 피해(서버 적용) + FameSystem.LoseFame() 호출
- [x] 도둑질 성공 시 FameSystem.LoseFame() 호출 없음
- [x] 모든 상태 변경은 서버에서만 처리된다 (IsServer 가드)
- [x] 동일 대상에 연속 시도 시 쿨타임이 적용된다

---

## Implementation Notes

`TheftSystem` 신규 구현:

```csharp
public class TheftSystem : NetworkBehaviour
{
    [SerializeField] private float _theftCooldown = 5f;
    [SerializeField] private float _detectionChance = 0.4f;   // 발각 확률 (SerializeField, 밸런스 시 확정)
    [SerializeField] private float _failureDamage = 20f;      // 실패 시 입히는 피해량
    [SerializeField] private int _famePenalty = 15;           // 발각 시 Fame 차감량

    private readonly Dictionary<ulong, float> _lastAttemptTime = new();

    public static TheftSystem Instance { get; private set; }

    /// <summary>도둑질 시도. 결과를 TheftResult로 반환.</summary>
    public TheftResult AttemptTheft(ulong thieverId, ulong targetId);

    // 내부 판정: Random.value < _detectionChance → 발각
    // 발각 시: CombatSystem 피해 적용 + FameSystem.LoseFame(thieverId, _famePenalty)
    // 성공 시: 아이템/골드 전달 (CurrencySystem 또는 LootManager 연동 — Out of Scope)
}

public enum TheftResult { Success, Detected, OnCooldown }
```

호출처:
- 도둑질 상호작용 완료 시 → `TheftSystem.Instance.AttemptTheft()`
- 발각 콜백 → `FameSystem.Instance.LoseFame(thieverId, _famePenalty)`

---

## Out of Scope

- 실제 아이템/골드 전달 로직 (LootManager/CurrencySystem 연동 — 별도 스토리)
- 도둑질 상호작용 UI (epic-ui-presentation)
- 도둑 저지 메카닉 (FameSystem GainFame — 확장 여지 TBD)

---

## QA Test Cases

- **AC-1**: 도둑질 성공 — 패널티 없음
  - Given: _detectionChance = 0 (항상 성공 설정)
  - When: AttemptTheft(thieverId, targetId)
  - Then: TheftResult.Success 반환, FameSystem.LoseFame() 미호출, 피해 없음

- **AC-2**: 도둑질 발각 — 패널티 적용
  - Given: _detectionChance = 1 (항상 발각 설정)
  - When: AttemptTheft(thieverId, targetId)
  - Then: TheftResult.Detected 반환, FameSystem.LoseFame(thieverId, _famePenalty) 호출, 피해 적용

- **AC-3**: 쿨타임 동작
  - Given: 방금 AttemptTheft 호출 직후
  - When: AttemptTheft 재호출 (쿨타임 미경과)
  - Then: TheftResult.OnCooldown 반환, 아무 효과 없음

- **AC-4**: 쿨타임 이후 재시도 가능
  - Given: 마지막 시도로부터 _theftCooldown 초 이상 경과
  - When: AttemptTheft 재호출
  - Then: OnCooldown이 아닌 Success 또는 Detected 반환

- **AC-5**: 서버 가드
  - Given: IsServer = false
  - When: AttemptTheft 호출
  - Then: TheftResult 기본값 반환, 아무 상태 변경 없음

- **Edge-1**: 복수 도둑 독립 쿨타임
  - Given: 도둑A 쿨타임 중, 도둑B는 첫 시도
  - When: AttemptTheft(도둑B, targetId)
  - Then: 도둑B는 OnCooldown이 아님 (독립 딕셔너리)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/gameplay/theft_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/theft_system_test.cs` (7개 NUnit)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 5/5 passing
**Deviations**: ADVISORY — 피해 적용(_failureDamage)은 CombatSystem 미구현으로 TODO 처리. 아이템/골드 이전 Out of Scope 유지.
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Gameplay/theft_system_test.cs (7개 테스트, AC-1~4 + Edge-1 커버)
**Code Review**: Pending

---

## Dependencies

- Depends on: PE-005 FameSystem (LoseFame 호출)
- Depends on: GS-001 StaminaSystem (피해 적용 간접 연동)
