# ADR-005: StaminaSystem — NetworkVariable<float> 서버 권위 동기화

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS |
| **Domain** | Networking |
| **Knowledge Risk** | MEDIUM — post-LLM-cutoff, verified against engine-reference/unity/modules/networking.md |
| **References Consulted** | `docs/engine-reference/unity/modules/networking.md`, ADR-004 |
| **Post-Cutoff APIs Used** | `NetworkVariable<float>` (NGO 2.3.2) — confirmed stable |
| **Verification Required** | `NetworkVariable.OnValueChanged` 이벤트가 클라이언트에서 정상 수신되는지 플레이테스트 확인 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-004 (NGO Host-Client 토폴로지, Accepted) |
| **Enables** | GS-001 StaminaSystem 구현, GS-002 MovementSystem (달리기 소모 API) |
| **Blocks** | None |
| **Ordering Note** | ADR-004 Accepted 상태 확인 후 구현 시작 |

## Context

### Problem Statement
20인 멀티플레이어 게임에서 스태미나는 플레이어 행동의 가장 빈번한 입력 제한 조건이다. 서버가 권위를 가지면서도 클라이언트 UI에 실시간으로 반영되어야 한다.

### Constraints
- NGO 2.3.2 Host-Client 토폴로지 (ADR-004)
- 클라이언트 예측 없음 — 간단 구현 우선 (Sprint 2 Must Have)
- 스태미나 조작 방지: 클라이언트가 스태미나를 직접 올릴 수 없어야 함

### Requirements
- `TryConsume(float amount)`: 서버에서 소모 시도, 성공 시 true
- `CanAct`: 스태미나 > 0 여부 반환 (다른 시스템이 행동 가능 여부 확인용)
- 마지막 소모로부터 5초 경과 시 자동 회복 시작
- 스태미나 최대값(100) 초과 불가

## Decision

`StaminaSystem : NetworkBehaviour`에 `NetworkVariable<float> _current`를 사용해 서버가 권위를 갖고, 클라이언트는 읽기 전용으로 동기화한다. 회복 타이머와 소모 로직은 서버 Update() 내에서만 실행된다.

### Architecture Diagram

```
[Client: Input]
    │  TryConsume(amount)  — IsServer guard로 서버에서만 실행
    ▼
[Server: StaminaSystem]
    ├─ _current (NetworkVariable<float>) ──► [All Clients: UI read via OnValueChanged]
    ├─ _lastConsumeTime (server-only float)
    └─ Update(): recovery timer → _current += RecoveryRate × dt (if delay elapsed)
```

### Key Interfaces

```csharp
public class StaminaSystem : NetworkBehaviour
{
    public const float Max = 100f;
    private const float RecoveryDelay = 5f;          // 튜닝 가능: GDD 3~8초 범위
    [SerializeField] private float RecoveryRate = 10f; // 튜닝 가능, 밸런스 시 확정

    // 서버-쓰기 / 클라이언트-읽기 (NGO 기본 권한)
    private NetworkVariable<float> _current = new(Max);
    private float _lastConsumeTime = float.NegativeInfinity; // 서버 전용

    /// <summary>스태미나 > 0 여부. 다른 시스템이 행동 가능 여부 확인에 사용.</summary>
    public bool CanAct => _current.Value > 0f;

    /// <summary>
    /// 서버에서만 유효 (IsServer guard). 소모 가능하면 차감 후 true 반환.
    /// MovementSystem, CombatSystem 등이 호출한다.
    /// </summary>
    public bool TryConsume(float amount) { /* 서버만 실행 */ }
}
```

### Implementation Guidelines

1. `TryConsume()` 진입부에 `if (!IsServer) return false;` 가드 필수
2. `Update()` 진입부에 `if (!IsServer) return;` 가드 필수
3. `_current.Value` 쓰기는 서버 코드 경로에서만 — 클라이언트 UI는 `OnValueChanged` 이벤트 구독으로만 접근
4. `RecoveryRate`는 `[SerializeField]`로 Inspector에서 조정 가능하게 노출
5. `_lastConsumeTime`은 서버 전용 필드 — `NetworkVariable` 불필요

## Alternatives Considered

### Alternative B: 서버 Dictionary + ClientRpc 푸시 (CurrencySystem 패턴)
- **Description**: 서버 `Dictionary<ulong, float>`에 저장, 변경 시 ClientRpc로 개별 푸시
- **Pros**: 네트워크 데이터 구조 패턴 일관성
- **Cons**: 스태미나는 회복 중 매 프레임 변경 → ClientRpc 폭탄 발생 가능
- **Rejection Reason**: 연속 변경 float에는 NetworkVariable이 더 적합; NGO가 delta 최적화 처리

### Alternative C: 클라이언트 예측 + 서버 교정
- **Description**: 클라이언트가 로컬에서 즉시 소모를 반영, 서버가 사후 교정
- **Pros**: 입력 응답성 향상 (RTT 지연 제거)
- **Cons**: reconciliation 로직 필요, 구현 복잡도 급증
- **Rejection Reason**: 스태미나 특성상 수십ms 지연은 게임플레이에 무해; 복잡도 가치 없음

## Consequences

### Positive
- 서버 권위 — 클라이언트가 스태미나를 직접 조작 불가
- NGO의 NetworkVariable delta 최적화로 효율적인 동기화
- 단순 구현 — 회복 로직이 서버 Update() 한 곳에 집중

### Negative
- 클라이언트 UI 반응에 최대 RTT/2 지연 (일반적으로 20~50ms, 허용 범위)
- 서버 Update()에서 매 프레임 타이머 체크 발생 (비용 최소, ~0.01ms)

### Risks
- **NetworkVariable.OnValueChanged 미구독**: 클라이언트 UI가 변경을 놓칠 수 있음 → `OnNetworkSpawn`에서 반드시 구독
- **RecoveryDelay 도중 Despawn**: 타이머 상태가 Despawn 시 소멸 → 현재 구현에서는 재참가 없으므로 무해

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `02-gameplay-systems.md` | 스태미나 소모 행동 5초 경과 후 자동 회복 | `_lastConsumeTime` 서버 트래킹으로 5초 딜레이 구현 |
| `02-gameplay-systems.md` | 스태미나 0 상태에서 달리기/공격 불가 | `CanAct` 프로퍼티 + `TryConsume` false 반환으로 상위 시스템이 입력 차단 |

## Performance Implications
- **CPU**: 서버 Update() 1회 체크 + Mathf.Min 연산 (~0.01ms/frame, 무시 가능)
- **Memory**: NetworkVariable<float> 1개 per 플레이어 (무시 가능)
- **Network**: 회복 중 초당 최대 60회 NetworkVariable 업데이트 → NGO delta 최적화로 실제 전송 최소화
- **Load Time**: 없음

## Migration Plan
신규 구현 — 마이그레이션 없음.

## Validation Criteria
- 단위 테스트: `TryConsume` 성공/실패, RecoveryDelay 경과/미경과, CanAct 정확성
- 통합 테스트: 클라이언트에서 `_current.Value` 변경 감지 (NetworkVariable OnValueChanged)
- 플레이테스트: 달리기 후 5초 딜레이 체감이 자연스러운가

## Related Decisions
- ADR-004: NGO Host-Client 토폴로지 (전제 조건)
