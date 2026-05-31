# ADR-006: CurrencySystem — 서버 전용 Dictionary + ClientRpc 동기화

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS |
| **Domain** | Networking |
| **Knowledge Risk** | MEDIUM — NGO 2.3.2, verified against networking module reference |
| **References Consulted** | `docs/engine-reference/unity/modules/networking.md`, ADR-004 |
| **Post-Cutoff APIs Used** | `[ClientRpc]` (NGO 2.3.2) — confirmed stable |
| **Verification Required** | ClientRpc 대상 클라이언트 필터링(OwnerClientId)이 정상 동작하는지 플레이테스트 확인 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-004 (NGO Host-Client 토폴로지, Accepted) |
| **Enables** | PE-001 CurrencySystem, PE-002 LevelSystem (비용 지불) |
| **Blocks** | None |
| **Ordering Note** | ADR-004 Accepted 상태 확인 후 구현 시작 |

## Context

### Problem Statement
금화는 서버에서만 증감하고 조작 방지가 필요하다. 스태미나와 달리 매 프레임이 아닌 이벤트 기반으로 변경되므로 NetworkVariable보다 서버 Dictionary + 푸시 패턴이 더 적합하다.

### Constraints
- 클라이언트가 직접 잔액을 변경할 수 없어야 함 (서버 권위)
- 잔액 변경 시 해당 클라이언트에만 동기화 (타인의 금화 노출 방지)
- NGO 2.3.2 Host-Client 토폴로지 (ADR-004)

## Decision

서버 전용 `Dictionary<ulong, int> _balances`로 금화를 관리하고, 변경 시 ClientRpc로 해당 클라이언트에만 푸시한다. `NetworkVariable`을 쓰지 않는 이유: 금화 잔액은 이벤트 기반 변경이므로 ClientRpc 폭탄 위험 없음. 타인의 잔액 노출 방지를 위해 ClientRpc에서 `OwnerClientId` 필터링.

### Key Interfaces

```csharp
public class CurrencySystem : NetworkBehaviour
{
    private readonly Dictionary<ulong, int> _balances = new(); // 서버 전용

    public void Award(ulong clientId, int amount)   // 서버에서만 호출
    public bool TrySpend(ulong clientId, int amount) // 서버에서만 호출

    [ClientRpc]
    private void SyncBalanceClientRpc(ulong clientId, int newBalance)
    // → 수신 클라이언트가 자신의 clientId와 일치할 때만 처리
}
```

### Implementation Guidelines
1. `Award()`, `TrySpend()` 진입부에 `if (!IsServer) return` 가드 필수
2. `_balances`는 `private readonly` — 외부 직접 접근 불가
3. `SyncBalanceClientRpc`에서 `NetworkManager.Singleton.LocalClientId == clientId` 체크 후 UI 이벤트 발행
4. Singleton: `public static CurrencySystem Instance` + `OnNetworkSpawn`/`OnNetworkDespawn` 관리

## Alternatives Considered

### NetworkVariable<int> per Player
- **Rejection Reason**: 전체 클라이언트에 잔액이 동기화되어 타인 금화 노출 위험. 보안 요건 위반.

## Consequences

### Positive
- 타인의 잔액 완전 격리 (Dictionary는 서버 메모리에만 존재)
- 이벤트 기반 변경 → ClientRpc 폭탄 없음

### Negative
- 서버 메모리에만 존재 → Host Migration 시 복구 필요 (현재 범위 외)

### Risks
- 호스트가 메모리 덤프 시 모든 플레이어 잔액 열람 가능 — ADR-004 수용 리스크

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `03-progression-economy.md` | 금화 획득·소비가 서버 권위로 처리된다 | 서버 전용 Dictionary + IsServer 가드 |
| `03-progression-economy.md` | 클라이언트가 직접 금화량 변경 불가 | private _balances + ServerRpc 경유만 허용 |

## Performance Implications
- **CPU**: 이벤트 기반 Dictionary 조회 — 무시 가능
- **Network**: 잔액 변경 시 ClientRpc 1회 — 무시 가능

## Migration Plan
신규 구현 — 마이그레이션 없음.

## Related Decisions
- ADR-004: NGO Host-Client 토폴로지
- ADR-005: StaminaSystem (동일한 서버 권위 패턴)
