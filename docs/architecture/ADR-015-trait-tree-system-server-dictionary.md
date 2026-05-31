# ADR-015: TraitTreeSystem — 서버 Dictionary + ServerRpc 포인트 투자 패턴

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS |
| **Domain** | Networking |
| **Knowledge Risk** | MEDIUM — Unity 6 시리즈는 LLM 학습 컷오프 이후 |
| **References Consulted** | `docs/engine-reference/unity/modules/networking.md` |
| **Post-Cutoff APIs Used** | `NetworkBehaviour`, `[ServerRpc]`, `[ClientRpc]` — NGO 안정 패턴 |
| **Verification Required** | None — ADR-006, ADR-011과 동일 패턴 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-006 (CurrencySystem 패턴 — 동일 계열) |
| **Enables** | Story PE-003 TraitTreeSystem 구현 |
| **Blocks** | None |
| **Ordering Note** | FootprintSystem.SetAttackTraitOwner(bool) API 의존 |

## Context

### Problem Statement
GDD의 TraitTreeSystem은 스킬북 획득 시 특성 포인트를 +1 부여하고, 3방향(공격/생존/암살)에 포인트를 투자하면 해당 방향 패시브 효과가 적용된다. 공격형 투자 시 FootprintSystem 발자국 가시화가 즉시 활성화된다. 포인트 상태는 서버 권위로 관리해야 한다.

### Constraints
- 서버 권위 아키텍처 (ADR-004)
- 포인트 데이터는 서버 전용 Dictionary — 클라이언트 위변조 불가
- FootprintSystem.SetAttackTraitOwner(bool) API — clientId 파라미터 없음 (로컬 플레이어 대상)
- LootManager 미구현 — OnSkillBookAcquired 직접 호출 방식으로 연동

### Requirements
- `OnSkillBookAcquired(clientId)`: 스킬북 획득 이벤트 → Available++ → ClientRpc 동기화
- `InvestPointServerRpc(direction, clientId)`: 포인트 투자 → 패시브 효과 적용
- 공격형 투자 시 `FootprintSystem.Instance.SetAttackTraitOwner(true)` 호출

## Decision

**서버 전용 Dictionary<ulong, TraitPoints> + ServerRpc 포인트 투자 패턴을 채택한다. (ADR-006 계열)**

`OnSkillBookAcquired`는 서버 직접 호출. `InvestPointServerRpc`에서 서버가 포인트 차감 + 패시브 효과 적용. 패시브 효과 중 FootprintSystem 가시화는 `SetAttackTraitOwner(bool)` — 로컬 플레이어 기준 호출이므로 ClientRpc로 클라이언트에 전달해 실행.

### Architecture Diagram

```
Server (LootManager 스킬북 드롭 이벤트)
  └─ TraitTreeSystem.OnSkillBookAcquired(clientId)
           ↓ _traitPoints[clientId].Available++
           SyncPointsClientRpc(clientId, available)

Client (특성 포인트 투자 UI)
  └─ InvestPointServerRpc(direction, clientId)
           ↓ 서버: Available-- + Invested[dir]++
           ApplyAttackTraitClientRpc(clientId)
             → if (IsOwner) FootprintSystem.Instance?.SetAttackTraitOwner(true)
```

### Key Interfaces

```csharp
public enum TraitDirection { Attack = 0, Survival = 1, Assassin = 2 }

internal class TraitPoints
{
    public int Available;
    public int[] Invested = new int[3];
}

public class TraitTreeSystem : NetworkBehaviour
{
    public static TraitTreeSystem Instance { get; private set; }

    /// <summary>스킬북 획득 시 서버에서 직접 호출. Available++.</summary>
    public void OnSkillBookAcquired(ulong clientId);

    /// <summary>클라이언트가 포인트 투자 방향을 서버에 제출.</summary>
    [ServerRpc(RequireOwnership = false)]
    public void InvestPointServerRpc(TraitDirection direction, ulong clientId);

    /// <summary>현재 보유 포인트 조회. 서버 전용.</summary>
    public int GetAvailablePoints(ulong clientId);

    /// <summary>방향별 투자량 조회. 서버 전용.</summary>
    public int GetInvestedPoints(ulong clientId, TraitDirection direction);
}
```

### Implementation Guidelines

1. **Available 초기화**: `_traitPoints.TryAdd(clientId, new TraitPoints())` — 최초 스킬북 획득 시.
2. **포인트 부족 거부**: `pts.Available <= 0` → 즉시 return.
3. **공격형 패시브**: `ApplyAttackTraitClientRpc(clientId)` → 수신 클라이언트에서 `if (IsOwner) FootprintSystem.Instance?.SetAttackTraitOwner(true)` — null-safe.
4. **생존/암살형 패시브**: StaminaSystem / MovementSystem 연동은 별도 시스템 구현 후 추가 (현재 TODO 주석).
5. **혼합 빌드**: 방향별 Invested 배열로 독립 추적 — 어느 방향에든 자유 투자 허용.

## Alternatives Considered

### Alternative 1: NetworkVariable<int>[3] 배열
- **Description**: 방향별 NetworkVariable 배열로 포인트 동기화
- **Cons**: 3 × 20플레이어 = 60개 NetworkVariable. 타 플레이어에게 특성 노출.
- **Rejection Reason**: Dictionary + ClientRpc가 더 낮은 비용으로 동일 목적 달성

### Alternative 2: ScriptableObject 특성 설정 주입
- **Description**: TraitConfig ScriptableObject를 Inspector에서 연결
- **Decision**: 밸런스 단계에서 SerializeField로 노출 예정. 현재는 하드코딩 방지용 TODO.

## Consequences

### Positive
- ADR-006, ADR-011, ADR-012와 동일 패턴 — 코드베이스 일관성
- 포인트 데이터 서버 전용 — 클라이언트 치트 불가
- FootprintSystem null-safe로 독립성 유지

### Negative
- 생존/암살형 패시브 효과 적용은 StaminaSystem/MovementSystem 구현 후 추가 필요 (현재 TODO)

### Risks
- **FootprintSystem null**: null-safe `?.` 처리로 격리
- **ClientRpc 소유자 필터링**: `if (IsOwner)` 패턴으로 타 플레이어 발자국에 영향 주지 않음

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `03-progression-economy.md` | "스킬북 1개 = 특성 포인트 +1" | OnSkillBookAcquired → Available++ |
| `03-progression-economy.md` | "포인트를 3방향에 자유 투자" | InvestPointServerRpc + Invested[3] 배열 |
| `03-progression-economy.md` | "공격형 투자 시 발자국 가시화 해금" | ApplyAttackTraitClientRpc → SetAttackTraitOwner(true) |

## Performance Implications
- **CPU**: Dictionary 조회 2회 / 투자 이벤트 — 무시 가능
- **Network**: ServerRpc 1회(투자) + ClientRpc 1회(패시브 적용) / 투자 — 무시 가능

## Migration Plan
신규 구현 — 마이그레이션 불필요.

## Validation Criteria
- 단위 테스트: OnSkillBookAcquired → Available++
- 단위 테스트: InvestPointServerRpc → Available--, Invested[dir]++
- 단위 테스트: Available=0 시 투자 거부
- 단위 테스트: 공격형 투자 시 SetAttackTraitOwner(true) 호출
- 단위 테스트: 혼합 빌드 (3방향 모두 Invested[x]=1)

## Related Decisions
- ADR-006: CurrencySystem 서버 Dictionary (동일 계열)
- ADR-008: FootprintSystem NetworkObject (SetAttackTraitOwner API 제공)
