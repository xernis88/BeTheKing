# ADR-013: JobInteractionSystem — 서버 권위 스킬체크 타이밍 판정 패턴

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
| **Post-Cutoff APIs Used** | `[ServerRpc(RequireOwnership = false)]`, `[ClientRpc]` — NGO 안정 패턴 |
| **Verification Required** | ServerRpc RequireOwnership=false 동작 확인 (호스트/클라이언트 동일 동작) |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-009 (SuspicionSystem — 실패 시 Report 호출) |
| **Enables** | Story GS-005 JobInteractionSystem 구현 |
| **Blocks** | None |
| **Ordering Note** | SuspicionSystem.Instance.Report() 계약 의존 |

## Context

### Problem Statement
GDD의 JobInteractionSystem은 Dead by Daylight 스타일 스킬체크 미니게임을 제공한다. 직업 일치 오브젝트에서 회전 게이지가 회전하고, 플레이어가 타이밍에 맞춰 입력 시 성공/실패 판정. 서버 치트 방지를 위해 판정은 서버에서 확정해야 한다.

### Constraints
- 서버 권위 아키텍처 (ADR-004)
- 타이밍 판정은 서버에서 확정 — 클라이언트는 시각 효과만
- 직업 불일치 시 GeneralInteractionSystem으로 위임
- 스킬체크 구간(targetZone) 랜덤 위치는 서버에서 결정 후 클라이언트에 전달

### Requirements
- `BeginSkillCheck(clientId, target)`: 서버에서 직업 확인 + 성공 구간 결정 + 클라이언트에 게이지 정보 전달
- `SubmitInputServerRpc(currentAngle, clientId)`: 클라이언트가 서버로 입력 각도 제출 → 서버 판정
- `CancelSkillCheck()`: 이탈 시 즉시 취소, 진행도 초기화

## Decision

**ServerRpc 입력 제출 + ClientRpc 게이지 초기화 패턴을 채택한다.**

서버에서 성공 구간 랜덤 결정(`_targetZoneStart`, `_targetZoneEnd`). `BeginSkillCheckClientRpc`로 클라이언트에 게이지 파라미터 전달. 클라이언트는 `SubmitInputServerRpc`로 현재 각도를 서버에 제출. 서버가 성공 여부 판정 후 CurrencySystem.AddGold() 또는 SuspicionSystem.Report() 호출.

직업 일치 판정은 `PlayerManager.Instance.GetJob(clientId)`로 수행. PlayerManager 미구현 시 stubbed 인터페이스로 처리.

### Architecture Diagram

```
Client (플레이어 상호작용 입력)
  └─ BeginSkillCheck(clientId, target) [서버 호출]
           ↓ 직업 확인 + 구간 결정
           BeginSkillCheckClientRpc(clientId, zoneStart, zoneEnd)
           ↓
Client (게이지 회전 + 타이밍 입력)
  └─ SubmitInputServerRpc(currentAngle, clientId)
           ↓ 서버 판정
           성공: CurrencySystem.AddGold(clientId, _rewardAmount)
           실패: SuspicionSystem.Instance.Report(clientId, position)
```

### Key Interfaces

```csharp
public class JobInteractionSystem : NetworkBehaviour
{
    [SerializeField] private float _gaugeRotationSpeed = 90f;  // 초당 회전 각도
    [SerializeField] private float _successZoneSize = 40f;     // 성공 구간 크기(도)
    [SerializeField] private int _rewardAmount = 10;           // 성공 시 골드 보상

    public static JobInteractionSystem Instance { get; private set; }

    /// <summary>스킬체크 시작. 직업 확인 후 클라이언트에 게이지 정보 전달. 서버 전용.</summary>
    public void BeginSkillCheck(ulong clientId, JobInteractable target);

    /// <summary>클라이언트가 입력 각도를 서버에 제출. 서버에서 성공 여부 판정.</summary>
    [ServerRpc(RequireOwnership = false)]
    public void SubmitInputServerRpc(float currentAngle, ulong clientId);

    /// <summary>상호작용 이탈 시 진행도 초기화. 서버 전용.</summary>
    public void CancelSkillCheck(ulong clientId);
}

public class JobInteractable : MonoBehaviour
{
    [SerializeField] public JobType RequiredJob;
}

public enum JobType { Merchant, Guard, Farmer /* ... MVP: 1종 우선 */ }
```

### Implementation Guidelines

1. **직업 확인**: `PlayerManager.Instance?.GetJob(clientId)` — null-safe. PlayerManager 미구현 시 항상 일치로 처리(stub).
2. **성공 구간**: `_targetZoneStart = Random.Range(0f, 360f - _successZoneSize)` → 구간이 360도를 넘지 않도록.
3. **판정**: `currentAngle >= _targetZoneStart && currentAngle <= _targetZoneStart + _successZoneSize`.
4. **클라이언트 게이지**: `BeginSkillCheckClientRpc`에서 `targetZoneStart`, `rotationSpeed` 전달 — 클라이언트는 이 값으로 UI 게이지만 렌더링 (Out of Scope).
5. **1인 1스킬체크**: `Dictionary<ulong, SkillCheckState> _activeSessions`로 clientId별 상태 분리.

## Alternatives Considered

### Alternative 1: 클라이언트 측 판정
- **Description**: 클라이언트가 성공 여부를 판정하고 ServerRpc로 결과 전달
- **Cons**: 클라이언트가 판정 결과를 위조 가능
- **Rejection Reason**: 서버 권위 원칙 위반 (ADR-004)

### Alternative 2: 전용 미니게임 씬
- **Description**: 별도 씬에서 미니게임 진행
- **Cons**: 씬 전환 비용, 중단 시 복귀 로직 복잡
- **Rejection Reason**: 인게임 오버레이 방식이 GDD 의도("주변 상황 파악 어려움")에 부합

## Consequences

### Positive
- 서버 판정으로 타이밍 치트 불가
- 직업별 성공 구간 크기 조정 가능 (SerializeField)
- PlayerManager 의존성이 null-safe로 격리됨

### Negative
- 클라이언트-서버 각도 동기화 지연 시 미세한 판정 오차 가능 (ping 보정 미구현 — Out of Scope)

### Risks
- **PlayerManager null**: MVP에서 직업이 1종이므로 항상 일치 처리 허용
- **Random.Range 동기화**: 서버에서만 결정하므로 멀티플레이어 불일치 없음

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `02-gameplay-systems.md` | "직업 일치 오브젝트에서 스킬체크 미니게임 활성화" | BeginSkillCheck 직업 확인 |
| `02-gameplay-systems.md` | "성공 시 골드 + 의심 없음, 실패 시 SuspicionSystem.Report()" | SubmitInputServerRpc 판정 분기 |
| `02-gameplay-systems.md` | "스킬체크 중 이탈 시 진행도 초기화" | CancelSkillCheck API |

## Performance Implications
- **CPU**: Dictionary 조회 + ServerRpc 1회 / 입력 — 무시 가능
- **Network**: ClientRpc 1회(게이지 시작) + ServerRpc 1회(입력) / 스킬체크 — 무시 가능

## Migration Plan
신규 구현 — 마이그레이션 불필요.

## Validation Criteria
- 단위 테스트: 구간 내 각도 → 성공 판정
- 단위 테스트: 구간 밖 각도 → 실패 + SuspicionSystem 호출
- 단위 테스트: CancelSkillCheck 후 상태 초기화
- 단위 테스트: 경계값 (zoneStart, zoneEnd 정확히)

## Related Decisions
- ADR-009: SuspicionSystem (실패 시 Report 호출처)
- ADR-006: CurrencySystem (성공 시 골드 지급)
- ADR-004: Network Topology Host-Client (서버 권위 원칙)
