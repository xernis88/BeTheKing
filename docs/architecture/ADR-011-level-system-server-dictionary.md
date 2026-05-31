# ADR-011: LevelSystem — 서버 Dictionary + ClientRpc 스탯 동기화 패턴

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
| **Post-Cutoff APIs Used** | `NetworkBehaviour`, `[ClientRpc]`, `[ServerRpc]` — NGO 안정 패턴 |
| **Verification Required** | `[ClientRpc]`에서 특정 clientId 필터링 동작 확인 필요 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-006 (CurrencySystem.TrySpend — 레벨업 비용 차감) |
| **Enables** | Story PE-002 LevelSystem 구현 |
| **Blocks** | None |
| **Ordering Note** | ADR-006의 `CurrencySystem.Instance.TrySpend(clientId, amount)` 계약을 따름 |

## Context

### Problem Statement
GDD의 LevelSystem은 XP 축적 → 역치 도달 시 자동 레벨업 방식이다 (골드 비용 없음, 1일 제한 없음). 레벨업 시 HP·공격력·스태미나 상한을 해당 클라이언트에 즉시 동기화해야 한다. XP는 직업 상호작용·의심 활동·경쟁 이벤트에서 발생하며 여러 시스템에서 GainXP()를 호출한다.

### Constraints
- 서버 권위 아키텍처 (ADR-004 Host-Client 토폴로지)
- XP·레벨 데이터는 서버 전용 — 클라이언트 위변조 불가
- 타 플레이어의 레벨 노출 불필요 (수신자 필터링)
- 레벨업 요구 XP는 레벨마다 증가 (스케일링)

### Requirements
- `GainXP(clientId, amount)`: 서버에서만 호출, XP 누적 후 역치 도달 시 자동 레벨업
- 레벨업 시 ApplyStatsClientRpc로 해당 클라이언트에만 스탯 증분 동기화
- xpToNextLevel(level) = baseXpPerLevel × level 공식

## Decision

**서버 전용 Dictionary + ClientRpc 스탯 동기화 패턴을 채택한다. (ADR-006과 동일 계열)**

`LevelSystem : NetworkBehaviour`는 서버에서 `Dictionary<ulong, int> _playerLevel`과 `Dictionary<ulong, int> _playerXP`를 관리한다. `GainXP()`는 XP를 누적하고 `xpToNextLevel(currentLevel + 1)` 역치 도달 시 레벨을 올리고 잉여 XP를 이월한다. 레벨업 성공 시 `ApplyStatsClientRpc`로 해당 클라이언트에만 스탯 증분을 전달한다.

### Architecture Diagram

```
Server (JobInteractionSystem / GeneralInteractionSystem / CombatSystem)
  └─ LevelSystem.GainXP(clientId, amount)
           ↓
           currentXP += amount
           if currentXP >= xpToNextLevel(level + 1):
             currentXP -= threshold
             level++
             ↓
           ApplyStatsClientRpc(clientId, hpDelta, attackDelta, staminaDelta)
             → 수신자 필터링: clientId == OwnerClientId
             → PlayerStats.MaxHP += hpDelta, ...
```

### Key Interfaces

```csharp
public class LevelSystem : NetworkBehaviour
{
    [SerializeField] private float _hpPerLevel = 20f;
    [SerializeField] private float _attackPerLevel = 5f;
    [SerializeField] private float _staminaPerLevel = 10f;
    [SerializeField] private int _baseXpPerLevel = 100;  // 레벨 1→2 기준

    public static LevelSystem Instance { get; private set; }

    // xpToNextLevel(level) = baseXpPerLevel × level
    public int GetXpToNextLevel(int level);

    // 서버 전용 — JobInteractionSystem·GeneralInteractionSystem·CombatSystem에서 호출
    public void GainXP(ulong clientId, int amount);

    public int GetLevel(ulong clientId);
    public int GetXP(ulong clientId);
}
```

### Implementation Guidelines

1. **XP 누적**: `_playerXP.GetValueOrDefault(clientId) + amount` → 역치 비교.
2. **잉여 XP 이월**: 레벨업 시 `currentXP -= required`로 초과분 다음 레벨로 이월.
3. **1회 GainXP = 최대 1레벨업**: 단일 호출에서 역치를 크게 초과해도 1레벨만 상승 (루프 없음).
4. **ClientRpc 필터링**: `ApplyStatsClientRpc`에서 `if ((ulong)OwnerClientId != clientId) return;` 패턴 (ADR-006과 동일).
5. **NetworkVariable 미사용**: XP·레벨은 이벤트 기반 변경 — ClientRpc가 적절.

## Alternatives Considered

### Alternative 1: NetworkVariable<int> per player
- **Description**: 플레이어별 `NetworkVariable<int> _xp`, `_level` 배열
- **Cons**: 프레임 단위 변경 가능성 있는 XP를 NetworkVariable로 동기화하면 불필요한 트래픽. 타 플레이어 노출.
- **Rejection Reason**: 서버 Dictionary + ClientRpc가 동일 목적을 더 낮은 비용으로 달성

### Alternative 2: 각 시스템이 직접 레벨업 처리
- **Description**: JobInteractionSystem 등이 레벨업 로직을 내부에서 처리
- **Cons**: XP 수치와 레벨업 정책이 여러 시스템에 분산 → 수정 시 다중 파일 변경 필요
- **Rejection Reason**: LevelSystem 단일 진입점이 정책 일관성 확보에 유리

## Consequences

### Positive
- ADR-006과 동일 패턴 — 코드베이스 일관성
- 레벨 데이터가 서버에만 존재 — 클라이언트 치트 불가
- ClientRpc 수신자 필터링으로 타 플레이어 레벨 노출 없음

### Negative
- 레벨 조회 API가 서버 전용 — 클라이언트 UI에서 레벨 표시 시 별도 동기화 필요 (Out of Scope)

### Risks
- **SessionTimeManager null**: `SessionTimeManager.Instance?.CurrentDay` null-safe 접근 필요
- **CurrencySystem null**: `CurrencySystem.Instance` null 체크 필수

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `03-progression-economy.md` | "XP 역치 도달 시 자동 레벨업, HP/공격력/스태미나 상한 상승" | GainXP() → 역치 비교 → ApplyStatsClientRpc |
| `03-progression-economy.md` | "레벨마다 요구 XP 증가 (스케일링)" | xpToNextLevel(level) = baseXpPerLevel × level |
| `03-progression-economy.md` | "레벨업 결과가 해당 클라이언트에만 동기화" | ApplyStatsClientRpc clientId 필터링 |

## Performance Implications
- **CPU**: Dictionary 조회 2회 + ServerRpc 1회 / 레벨업 이벤트 — 무시 가능
- **Memory**: Dictionary 2개 × 플레이어 수 — 무시 가능
- **Network**: ClientRpc 1회 / 레벨업 — 무시 가능

## Migration Plan
신규 구현 — 마이그레이션 불필요.

## Validation Criteria
- 단위 테스트: XP 역치 도달 시 자동 레벨업
- 단위 테스트: 잉여 XP 이월 (역치 초과분 다음 레벨로)
- 단위 테스트: 레벨마다 요구 XP 스케일링 (레벨 2→3이 1→2보다 큼)
- 단위 테스트: 1회 GainXP = 최대 1레벨업

## Related Decisions
- ADR-006: CurrencySystem 서버 Dictionary 패턴 (동일 계열)
- ADR-004: Network Topology Host-Client (서버 권위 원칙)
- ADR-005: StaminaSystem NetworkVariable (비교 — 레벨은 이벤트 기반이라 다름)
