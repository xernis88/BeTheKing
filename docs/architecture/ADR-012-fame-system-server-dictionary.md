# ADR-012: FameSystem — 서버 Dictionary 축적형 조건값 패턴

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
| **Post-Cutoff APIs Used** | `NetworkBehaviour`, `[ServerRpc]` — NGO 안정 패턴 |
| **Verification Required** | None — ADR-006과 동일 패턴 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-006 (CurrencySystem 서버 Dictionary 패턴 — 동일 계열) |
| **Enables** | Story PE-005 FameSystem 구현 |
| **Blocks** | GS-009 CollapsedState (FameSystem.GainFame 호출), GS-010 TheftSystem (FameSystem.LoseFame 호출) |
| **Ordering Note** | ADR-006, ADR-011과 동일 계열 — 코드베이스 일관성 확보 |

## Context

### Problem Statement
GDD의 FameSystem은 소비되지 않는 축적형 시민 평판 수치다. Collapsed NPC 돕기/도둑질 발각 등 복수의 이벤트에서 Fame이 증감하며, 특정 NPC 접근 조건 체크에 사용된다. 수치는 체크 후에도 소비되지 않는다.

### Constraints
- 서버 권위 아키텍처 (ADR-004 Host-Client 토폴로지)
- Fame 수치는 서버 전용 — 클라이언트 위변조 불가
- 타 플레이어의 Fame 수치 노출 불필요
- 조건 체크는 소비 없이 임계값 비교만 수행
- 하한선 0 (음수 불가)

### Requirements
- `GainFame(clientId, amount)`: 서버에서만 호출, 명성 증가
- `LoseFame(clientId, amount)`: 서버에서만 호출, 명성 감소 (0 하한선)
- `CheckFame(clientId, required)`: 현재 명성 >= required 이면 true, 소비 없음
- `GetFame(clientId)`: 현재 명성 조회 (서버 전용)

## Decision

**서버 전용 Dictionary + 소비 없는 조건 체크 패턴을 채택한다. (ADR-006, ADR-011과 동일 계열)**

`FameSystem : NetworkBehaviour`는 서버에서 `Dictionary<ulong, int> _playerFame`을 관리한다. GainFame/LoseFame은 IsServer 가드 후 딕셔너리를 직접 수정한다. CheckFame은 읽기 전용 비교 — 소비(차감) 없음. LoseFame은 `Math.Max(0, current - amount)`로 하한선 0 보장.

CurrencySystem(ADR-006)의 TrySpend와 달리, CheckFame은 조건 체크만이며 값을 감소시키지 않는다.

### Architecture Diagram

```
Server (CollapsedSystem.OnHelpComplete)
  └─ FameSystem.GainFame(helperId, amount)
           ↓
           _playerFame[clientId] += amount

Server (TheftSystem.OnTheftDetected)
  └─ FameSystem.LoseFame(thieverId, amount)
           ↓
           _playerFame[clientId] = Max(0, current - amount)

Server (NPC 상호작용 진입 조건 체크)
  └─ FameSystem.CheckFame(clientId, required)
           ↓
           return GetFame(clientId) >= required  [소비 없음]
```

### Key Interfaces

```csharp
public class FameSystem : NetworkBehaviour
{
    private readonly Dictionary<ulong, int> _playerFame = new();

    public static FameSystem Instance { get; private set; }

    /// <summary>명성 증가 — Collapsed NPC 돕기, 도둑 저지 등. 서버 전용.</summary>
    public void GainFame(ulong clientId, int amount);

    /// <summary>명성 감소 — 도둑질 발각, Collapsed NPC 무시 등. 하한선 0. 서버 전용.</summary>
    public void LoseFame(ulong clientId, int amount);

    /// <summary>NPC 접근 조건 체크 — 소비 없이 임계값 비교만 수행. 서버 전용.</summary>
    public bool CheckFame(ulong clientId, int required);

    /// <summary>현재 명성 조회. 서버 전용.</summary>
    public int GetFame(ulong clientId);
}
```

### Implementation Guidelines

1. **하한선 보장**: `LoseFame` 내 `_playerFame[clientId] = Math.Max(0, current - amount)`.
2. **미등록 처리**: `GetValueOrDefault(clientId, 0)` — 미등록 플레이어 = 명성 0.
3. **CheckFame 소비 없음**: `return GetFame(clientId) >= required` — 딕셔너리 수정 없음.
4. **IsServer 가드**: GainFame/LoseFame/CheckFame 모두 `if (!IsServer) return` 또는 `return false`.
5. **ClientRpc 불필요**: Fame 수치는 클라이언트에 동기화하지 않음. NPC 상호작용 가능/불가 결과만 클라이언트에 반영 (Out of Scope).

## Alternatives Considered

### Alternative 1: NetworkVariable<int> per player
- **Description**: 플레이어별 NetworkVariable<int> Fame 배열
- **Cons**: Fame은 서버 전용 조건 체크 — 클라이언트 동기화 불필요. 트래픽 낭비.
- **Rejection Reason**: ADR-006과 동일 이유 — Dictionary가 더 낮은 비용으로 동일 목적 달성

### Alternative 2: CurrencySystem과 통합
- **Description**: Fame을 Currency의 별도 통화 단위로 관리
- **Cons**: Fame은 소비되지 않는 조건값 — CurrencySystem의 TrySpend/소비 패턴과 의미론적으로 다름
- **Rejection Reason**: 별도 시스템으로 명확히 분리하는 것이 GDD 설계 의도에 부합

## Consequences

### Positive
- ADR-006, ADR-011과 동일 패턴 — 코드베이스 일관성
- Fame 데이터가 서버에만 존재 — 클라이언트 치트 불가
- CheckFame 소비 없음 — GDD "축적형 조건값" 설계 의도 정확히 반영

### Negative
- Fame 수치가 클라이언트에 동기화되지 않음 — UI 표시 시 별도 동기화 필요 (Out of Scope)

### Risks
- **FameSystem null**: Instance null 체크 필수 (CollapsedSystem, TheftSystem에서 호출)
- **동시 다중 GainFame**: 서버 단일 스레드 보장으로 레이스 컨디션 없음

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `03-progression-economy.md` | "소비되지 않는 축적형 조건값. 골드(소비형)·XP(레벨업용)와 구별" | CheckFame 소비 없는 비교 전용 API |
| `03-progression-economy.md` | "Collapsed NPC 돕기 시 증가, 도둑질 발각/Collapsed NPC 무시 시 감소" | GainFame/LoseFame API 분리 |
| `03-progression-economy.md` | "NPC 접근 조건 체크 시 소비 없이 임계값 비교만 수행" | CheckFame = 읽기 전용 비교 |
| `03-progression-economy.md` | "하한선 0 (음수 불가)" | LoseFame Math.Max(0, ...) |

## Performance Implications
- **CPU**: Dictionary 조회 1회 / 이벤트 — 무시 가능
- **Memory**: Dictionary × 플레이어 수 — 무시 가능
- **Network**: ClientRpc 없음 — 트래픽 0

## Migration Plan
신규 구현 — 마이그레이션 불필요.

## Validation Criteria
- 단위 테스트: GainFame 후 GetFame 증가 확인
- 단위 테스트: LoseFame 하한선 0 보장
- 단위 테스트: CheckFame 소비 없음 (호출 후 GetFame 동일 값)
- 단위 테스트: 복수 플레이어 독립 관리

## Related Decisions
- ADR-006: CurrencySystem 서버 Dictionary 패턴 (동일 계열)
- ADR-011: LevelSystem 서버 Dictionary 패턴 (동일 계열)
- ADR-004: Network Topology Host-Client (서버 권위 원칙)
