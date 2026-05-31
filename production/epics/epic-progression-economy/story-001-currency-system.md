# Story 001: CurrencySystem

> **Epic**: Progression & Economy
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 2h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/03-progression-economy.md`
**Requirement**: `TR-PROG-001`, `TR-PROG-008`

**ADR Governing Implementation**: docs/architecture/ADR-006-currency-system-server-dictionary.md
**ADR Decision Summary**: CurrencySystem이 서버 전용 Dictionary로 금화량을 관리하고, 클라이언트 요청을 ServerRpc로만 수락하여 조작을 방지

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 금화량은 서버 전용 Dictionary — NetworkVariable 미사용 (정체 격리 패턴과 동일). 클라이언트에 금화 표시는 ClientRpc로만 전달.

---

## Acceptance Criteria

- [ ] 직업 미니게임 성공 시 금화가 서버에서 지급된다
- [ ] 클라이언트가 직접 금화량을 변경할 수 없다 (ServerRpc 경유만 허용)
- [ ] 지급 후 해당 클라이언트에게 갱신된 잔액이 전달된다

---

## Implementation Notes

`CurrencySystem` 신규 구현:

```csharp
public class CurrencySystem : NetworkBehaviour
{
    private readonly Dictionary<ulong, int> _balances = new(); // 서버 전용

    public static CurrencySystem Instance { get; private set; }

    // JobInteractionSystem 성공 콜백에서 호출
    public void Award(ulong clientId, int amount)
    {
        if (!IsServer) return;
        _balances.TryAdd(clientId, 0);
        _balances[clientId] += amount;
        SyncBalanceClientRpc(clientId, _balances[clientId]);
    }

    // 비용 지불 (LevelSystem, 스킬북 구매 등)
    public bool TrySpend(ulong clientId, int amount)
    {
        if (!IsServer) return false;
        if (!_balances.TryGetValue(clientId, out var bal) || bal < amount) return false;
        _balances[clientId] -= amount;
        SyncBalanceClientRpc(clientId, _balances[clientId]);
        return true;
    }

    [ClientRpc]
    private void SyncBalanceClientRpc(ulong clientId, int newBalance)
    {
        // 해당 클라이언트만 자신의 잔액 표시 업데이트
        if (NetworkManager.Singleton.LocalClientId == clientId)
            OnBalanceUpdated?.Invoke(newBalance);
    }
}
```

- `_balances`는 서버 전용 Dictionary — 클라이언트에서 접근 불가
- 사망 시 금화 드롭: `LootManager.OnPlayerDied` 이벤트에서 `TrySpend` 후 금화 드롭 오브젝트 스폰
- 드롭 비율 TBD — SerializeField `dropRatio` (기본 0.3f)

---

## Out of Scope

- 금화 HUD 표시 (epic-ui-presentation)
- 금화 드롭 오브젝트 스폰 (LootManager 연동 — 별도 구현)

---

## QA Test Cases

- **AC-1**: 미니게임 성공 → 금화 지급
  - Given: 플레이어 금화 = 0, 직업 스킬체크 성공 (보상 10 금화)
  - When: CurrencySystem.Award(clientId, 10) 호출
  - Then: 서버 _balances[clientId] = 10, SyncBalanceClientRpc 호출됨

- **AC-2**: 서버 권위 — 클라이언트 직접 변경 불가
  - Given: 클라이언트가 ServerRpc 없이 잔액 변경 시도
  - When: 직접 필드 접근
  - Then: Dictionary가 private — 컴파일 오류 또는 런타임 접근 불가

- **AC-3**: 잔액 부족 시 TrySpend 거부
  - Given: 플레이어 금화 = 5, 레벨업 비용 = 50
  - When: TrySpend(clientId, 50) 호출
  - Then: false 반환, 잔액 변화 없음

- **Edge-1**: 신규 클라이언트 첫 Award
  - Given: clientId가 _balances에 없음
  - When: Award(clientId, 10)
  - Then: TryAdd로 0에서 시작, 잔액 = 10

- **Edge-2**: 잔액 정확히 == amount
  - Given: 잔액 = 50, TrySpend(clientId, 50)
  - When: 호출
  - Then: true 반환, 잔액 = 0 (정확히)

- **Edge-3**: Award 후 TrySpend 연속 합산 정확성
  - Given: 잔액 = 0
  - When: Award(10), Award(20), TrySpend(15)
  - Then: 잔액 = 15 (정확히)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/progression/currency_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/currency_system_test.cs` (7개 NUnit)

---

## Dependencies

- Depends on: epic-gameplay-systems Story 005 (JobInteractionSystem — 성공 이벤트)
- Unlocks: Story 002 (LevelSystem — 비용 지불)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 3/3 passing
**Deviations**: ADVISORY — Test Evidence 경로 컨벤션 차이 (story: tests/unit/progression/, actual: BeTheKing/Assets/Tests/Unit/Gameplay/)
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Gameplay/currency_system_test.cs (7개 테스트, AC-1/2/3 + Edge-1/2/3 커버)
**Code Review**: Complete — APPROVED
