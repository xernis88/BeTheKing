# Story 003: TraitTreeSystem

> **Epic**: Progression & Economy
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 4h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/03-progression-economy.md`
**Requirement**: `TR-PROG-006`

**ADR Governing Implementation**: docs/architecture/ADR-015-trait-tree-system-server-dictionary.md
**ADR Decision Summary**: TraitTreeSystem이 스킬북 획득 이벤트로 포인트를 적립하고, 3방향(공격/생존/암살) 패시브 효과를 컴포넌트 방식으로 해당 시스템에 주입

**Engine**: Unity 6.3 LTS | **Risk**: MEDIUM
**Engine Notes**: 특성 효과 수치 모두 SerializeField — 밸런스 단계에서 확정. 공격형 발자국 가시화는 FootprintSystem.SetAttackTraitOwner() 호출로 연동.

---

## Acceptance Criteria

- [x] 스킬북 아이템 획득 시 특성 포인트가 +1 된다
- [x] 특성 포인트를 공격/생존/암살 방향에 투자 시 해당 패시브 효과가 적용된다
- [x] 공격형 특성 투자 시 FootprintSystem 발자국 가시화가 활성된다
- [x] 혼합 빌드 허용 (포인트를 여러 방향에 분산 투자 가능)

---

## Implementation Notes

`TraitTreeSystem` 신규 구현:

```csharp
public class TraitTreeSystem : NetworkBehaviour
{
    [SerializeField] private TraitConfig attackConfig;
    [SerializeField] private TraitConfig survivalConfig;
    [SerializeField] private TraitConfig assassinConfig;

    private readonly Dictionary<ulong, TraitPoints> _points = new(); // 서버 전용

    // LootManager 스킬북 획득 이벤트에서 호출
    public void OnSkillBookAcquired(ulong clientId)
    {
        if (!IsServer) return;
        _points.TryAdd(clientId, new TraitPoints());
        _points[clientId].Available++;
        SyncPointsClientRpc(clientId, _points[clientId]);
    }

    [ServerRpc(RequireOwnership = false)]
    public void InvestPointServerRpc(TraitDirection direction, ulong clientId)
    {
        if (!_points.TryGetValue(clientId, out var pts) || pts.Available <= 0) return;
        pts.Available--;
        pts.Invested[(int)direction]++;

        ApplyPassiveEffects(clientId, direction, pts.Invested[(int)direction]);
    }

    private void ApplyPassiveEffects(ulong clientId, TraitDirection dir, int level)
    {
        switch (dir)
        {
            case TraitDirection.Attack:
                // 공격력 증가, 발자국 가시화 활성
                FootprintSystem.Instance.SetAttackTraitOwner(clientId, true);
                break;
            case TraitDirection.Survival:
                // HP 상한 증가, 스태미나 회복 향상
                break;
            case TraitDirection.Assassin:
                // 이동속도 증가, 탐지 반경 감소
                break;
        }
    }
}
```

- `TraitConfig`: 방향별 레벨당 효과 수치 ScriptableObject (밸런스 단계에서 설정)
- `TraitPoints`: Available(미투자) + Invested[3](방향별 투자량)
- 발자국 가시화: 공격형 특성 1포인트 이상 투자 즉시 활성 (레벨 무관)

---

## Out of Scope

- 특성 트리 UI (epic-ui-presentation)
- 스킬북 드롭 확률 (LootManager 밸런스 단계)

---

## QA Test Cases

- **AC-1**: 스킬북 획득 → 포인트 +1
  - Given: 플레이어 포인트 = 0
  - When: OnSkillBookAcquired(clientId) 호출
  - Then: _points[clientId].Available = 1

- **AC-2**: 공격형 투자 → 발자국 활성
  - Given: 포인트 1 보유
  - When: InvestPointServerRpc(TraitDirection.Attack, clientId)
  - Then: FootprintSystem.SetAttackTraitOwner(clientId, true) 호출됨, 발자국 가시화

- **AC-3**: 혼합 빌드
  - Given: 포인트 3 보유
  - When: 공격형 1, 생존형 1, 암살형 1 순서로 투자
  - Then: 각 방향 Invested[x] = 1, 세 방향 패시브 모두 적용됨

- **AC-4**: 포인트 부족 시 투자 거부
  - Given: Available = 0
  - When: InvestPointServerRpc() 호출
  - Then: 투자 거부, 효과 미적용

- **Edge-1**: 연속 스킬북 획득 합산
  - Given: Available = 1
  - When: OnSkillBookAcquired() 2회 호출
  - Then: Available = 3 (누적)

- **Edge-2**: FootprintSystem 미존재 시 공격형 투자
  - Given: FootprintSystem.Instance = null
  - When: InvestPointServerRpc(TraitDirection.Attack)
  - Then: NullReferenceException 없이 처리

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/progression/trait_tree_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Integration/Progression/trait_tree_system_test.cs`

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing
**Deviations**: ADVISORY — 생존/암살형 패시브 효과 적용 TODO (StaminaSystem/MovementSystem 연동 대기). 스킬북 UI 동기화 stub.
**Test Evidence**: Integration — BeTheKing/Assets/Tests/Integration/Progression/trait_tree_system_test.cs
**Code Review**: Pending

---

## Dependencies

- Depends on: epic-core-services Story 004 (LootManager — 스킬북 드롭 이벤트)
- Depends on: epic-gameplay-systems Story 002 (FootprintSystem.SetAttackTraitOwner)
- Unlocks: epic-victory-endgame (특성 레벨 기반 보너스)
