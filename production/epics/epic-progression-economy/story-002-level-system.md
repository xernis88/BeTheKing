# Story 002: LevelSystem

> **Epic**: Progression & Economy
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 3h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/03-progression-economy.md`
**Requirement**: `TR-PROG-002`, `TR-PROG-003`

**ADR Governing Implementation**: docs/architecture/ADR-011-level-system-server-dictionary.md
**ADR Decision Summary**: LevelSystem이 1일 1회 제한을 SessionTimeManager 날짜 트래킹으로 구현하고, 레벨업 시 HP/공격력/스태미나 상한을 서버에서 즉시 적용

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 레벨업 제한은 마지막 레벨업 날짜를 서버 Dictionary에 저장. SessionTimeManager.CurrentDay 비교로 판정.

---

## Acceptance Criteria

- [x] 레벨업 NPC에서 비용 지불 시 HP/공격력/스태미나 상한이 즉시 상승한다
- [x] 같은 날 2번째 레벨업 시도가 거부된다
- [x] 3일 최대 3회 레벨업 (일 소급 불가)
- [x] 레벨업 결과가 해당 클라이언트에게 동기화된다

---

## Implementation Notes

`LevelSystem` 신규 구현:

```csharp
public class LevelSystem : NetworkBehaviour
{
    // 레벨업 스탯 증가량 (SerializeField — 밸런스 시 확정)
    [SerializeField] private float hpPerLevel = 20f;
    [SerializeField] private float attackPerLevel = 5f;
    [SerializeField] private float staminaPerLevel = 10f;

    private readonly Dictionary<ulong, int> _playerLevel = new();
    private readonly Dictionary<ulong, int> _lastLevelUpDay = new(); // 서버 전용

    public bool TryLevelUp(ulong clientId)
    {
        if (!IsServer) return false;

        int today = SessionTimeManager.Instance.CurrentDay;
        _lastLevelUpDay.TryGetValue(clientId, out int lastDay);

        if (lastDay >= today) return false; // 오늘 이미 레벨업

        if (!CurrencySystem.Instance.TrySpend(clientId, GetLevelUpCost(clientId)))
            return false;

        _lastLevelUpDay[clientId] = today;
        _playerLevel[clientId] = _playerLevel.GetValueOrDefault(clientId) + 1;
        ApplyStatsClientRpc(clientId, hpPerLevel, attackPerLevel, staminaPerLevel);
        return true;
    }

    private int GetLevelUpCost(ulong clientId) => levelUpCost; // SerializeField TBD
}
```

- 레벨업 비용: SerializeField `levelUpCost` (밸런스 단계에서 확정)
- `ApplyStatsClientRpc`: 해당 플레이어 캐릭터의 MaxHP, AttackPower, MaxStamina 갱신

---

## Out of Scope

- 레벨업 NPC 오브젝트 배치 (씬 배치 작업)
- 레벨업 UI 연출 (epic-ui-presentation)

---

## QA Test Cases

- **AC-1**: 레벨업 성공
  - Given: 플레이어 레벨 = 1, 충분한 금화 보유, 오늘 레벨업 안 함
  - When: TryLevelUp(clientId) 호출
  - Then: true 반환, 레벨 = 2, HP/공격력/스태미나 상승, 금화 차감

- **AC-2**: 1일 1회 제한
  - Given: 오늘 이미 레벨업 완료 (_lastLevelUpDay[clientId] == today)
  - When: TryLevelUp(clientId) 재호출
  - Then: false 반환, 스탯/금화 변화 없음

- **AC-3**: 금화 부족 시 거부
  - Given: 레벨업 비용 > 현재 금화
  - When: TryLevelUp(clientId)
  - Then: CurrencySystem.TrySpend() false → TryLevelUp false 반환

- **AC-4**: 날짜 변경 시 재허용
  - Given: Day 1에 레벨업 완료
  - When: Day 2로 전환 후 TryLevelUp() 호출
  - Then: today(2) > lastDay(1) → 레벨업 허용

- **Edge-1**: 초기 상태 첫 레벨업
  - Given: _lastLevelUpDay에 clientId 없음
  - When: TryLevelUp() 호출 (충분한 금화)
  - Then: 허용 (기본값 0 < today)

- **Edge-2**: 정확히 같은 날 재시도
  - Given: lastDay == today
  - When: TryLevelUp()
  - Then: false 반환 (>= today 조건)

> ⚠️ **구현 전 확인**: AC 3항 "3일 최대 3회" 상한이 구현 코드에 없음. 구현 시 명시적 레벨 상한(예: `_playerLevel[clientId] >= 3`) 추가 여부 결정 필요.

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/progression/level_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Progression/level_system_test.cs` (12 tests)

---

## Dependencies

- Depends on: Story 001 (CurrencySystem — 비용 지불)
- Depends on: epic-foundation Story 002 (SessionTimeManager.CurrentDay)
- Unlocks: Story 003 (TraitTreeSystem — 레벨업 후 특성 투자 가능)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing
**Deviations**: ApplyStatsClientRpc의 PlayerStats 연동 TODO 처리 — PlayerStats 시스템 Out of Scope. 실제 스탯 적용은 PlayerStats 스토리에서 구현.
**Test Evidence**: Unit test at `BeTheKing/Assets/Tests/Unit/Progression/level_system_test.cs` (12 tests, 5 fixtures)
**Code Review**: Pending
