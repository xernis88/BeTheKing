# ADR-010: GeneralInteractionSystem — 클라이언트 Hold 타이머 + ServerRpc 완료 패턴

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
| **Post-Cutoff APIs Used** | `IsOwner`, `[ServerRpc]`, `NetworkBehaviour` — NGO 안정 패턴, 검증됨 |
| **Verification Required** | `[ServerRpc]` 기본값 `RequireOwnership = true` — 플레이어 소유 컴포넌트에서 정상 동작 확인 필요 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-009 (SuspicionSystem.Report() 인터페이스 — Accepted) |
| **Enables** | Story GS-006 GeneralInteractionSystem 구현 |
| **Blocks** | None |
| **Ordering Note** | ADR-009의 `SuspicionSystem.Instance.Report(actorClientId, position)` 계약을 반드시 따라야 함 |

## Context

### Problem Statement
GDD의 일반 상호작용(상자 열기, 레버 당기기)은 X초 홀드 게이지를 요구하며, 완료 시 항상 SuspicionSystem 이벤트를 발행해야 한다. 클라이언트 응답성과 서버 권위를 동시에 확보할 타이머 구조가 필요하다.

### Constraints
- 서버 권위적 아키텍처 (ADR-004 Host-Client 토폴로지)
- SuspicionSystem.Report() 호출은 서버에서만 가능 (ADR-009)
- 클라이언트 입력 응답 지연 없어야 함 (Hold 시작/취소는 즉시 반응)

### Requirements
- 홀드 타이머는 소유 클라이언트에서 누적, 완료 시 ServerRpc 발화
- 서버가 완료를 검증하고 `SuspicionSystem.Instance.Report()` 호출
- `IGeneralInteractable` 인터페이스로 상호작용 가능 오브젝트 추상화
- Hold 시작/취소 이벤트로 PlayerController 이동 입력 모니터링 연동 (이동 감지 시 CancelHold() 호출)

## Decision

**클라이언트 소유 타이머 누적 + `CompleteHoldServerRpc` 서버 완료 패턴을 채택한다.**

`GeneralInteractionSystem : NetworkBehaviour`는 플레이어 오브젝트에 부착된다. 소유 클라이언트(`IsOwner`)가 `Update()`에서 `_holdProgress`를 누적하고, `holdDuration` 도달 시 클라이언트에서 즉시 `_isHolding = false`로 재진입을 차단한 뒤 `CompleteHoldServerRpc`를 발화한다. 서버에서 `IGeneralInteractable.OnInteractionComplete()`와 `SuspicionSystem.Instance.Report(OwnerClientId, transform.position)`를 순서대로 호출한다.

### Architecture Diagram

```
Player (IsOwner, Update)
  └─ _holdProgress += Time.deltaTime
  └─ >= holdDuration → _isHolding = false → CompleteHoldServerRpc(targetNetObjId)
                                                    ↓ (Server)
                               IGeneralInteractable.OnInteractionComplete()
                               SuspicionSystem.Instance.Report(OwnerClientId, pos)
```

### Key Interfaces

```csharp
/// <summary>
/// 일반 상호작용 가능 오브젝트가 구현하는 계약. 홀드 완료 시 서버에서 호출된다.
/// </summary>
public interface IGeneralInteractable
{
    void OnInteractionComplete();
}

/// <summary>
/// GeneralInteractionSystem 공개 API — 플레이어 NetworkObject에 부착.
/// </summary>
public class GeneralInteractionSystem : NetworkBehaviour
{
    [SerializeField] private float _holdDuration = 2f;  // TR-GAME-013 홀드 시간 (밸런스 시 확정)

    public void StartHold(IGeneralInteractable target);
    public void CancelHold();

    // PlayerController가 이동 입력 모니터링 시작/해제 구독 (이동 감지 시 CancelHold() 호출)
    public event System.Action OnHoldStarted;
    public event System.Action OnHoldCancelled;
}
```

### Implementation Guidelines

1. **중복 발화 방지**: `_isHolding = false`를 `CompleteHoldServerRpc()` 호출 **전에** 클라이언트에서 설정한다.
2. **RequireOwnership**: `[ServerRpc]`는 기본값 `RequireOwnership = true` 유지 — 플레이어 소유 컴포넌트이므로 소유자만 호출 가능.
3. **역참조**: `target`은 `ulong targetNetObjId`로 ServerRpc에 전달, 서버에서 `NetworkManager.Singleton.SpawnManager.SpawnedObjects`로 역참조. Null 체크 필수.
4. **SuspicionSystem 호출 순서**: `IGeneralInteractable.OnInteractionComplete()` → `SuspicionSystem.Instance.Report()` 순서 유지.

## Alternatives Considered

### Alternative 1: 서버 사이드 타이머
- **Description**: `StartHoldServerRpc` → 서버가 `Coroutine`으로 holdDuration 대기 → 완료 처리
- **Pros**: 치트 불가
- **Cons**: RTT 왕복 2회 필요 (시작, 완료), 취소도 ServerRpc 필요 — 체감 반응 저하
- **Rejection Reason**: 일반 상호작용은 치트 이득 없음(자신에게 수상함 발행). 응답성 저하 비용이 더 큼.

### Alternative 2: NetworkVariable<float> progress 동기화
- **Description**: 서버가 타이머를 소유하고 `NetworkVariable<float> _holdProgress`를 전파
- **Pros**: 모든 클라이언트가 진행 상황을 시각화 가능
- **Cons**: 프레임마다 NetworkVariable 변경 → 불필요한 네트워크 트래픽
- **Rejection Reason**: 홀드 UI는 Out of Scope(epic-ui-presentation). 현 단계에서 과설계.

## Consequences

### Positive
- 클라이언트 입력에 즉각 반응 (Hold 시작/취소 지연 없음)
- 서버가 SuspicionSystem.Report() 호출 — 서버 권위 유지
- 단순한 구조 — 상태 2개 (`_isHolding`, `_holdProgress`)만 관리

### Negative
- 클라이언트가 `_holdProgress` 값을 조작하면 이론상 조기 완료 가능. 게임 맥락상 이득 없음으로 허용.

### Risks
- **중복 ServerRpc 발화**: Implementation Guideline 1번으로 방지 (`_isHolding = false` 선행).
- **IGeneralInteractable 역참조 실패**: 서버에서 `targetNetObjId` 오브젝트 Null 체크 필수.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `02-gameplay-systems.md` | "시간제 홀드: X초 동안 상호작용 키를 유지하면 완료" | `_holdDuration [SerializeField]` + 클라이언트 타이머 누적 |
| `02-gameplay-systems.md` | "홀드 중 이동·전투 입력 감지 시 홀드 취소" | `OnHoldStarted` 이벤트로 PlayerController 이동 모니터링 시작, 이동 감지 시 `CancelHold()` 호출 |
| `02-gameplay-systems.md` | "모든 일반 상호작용 = 수상행동" | ServerRpc 완료 시 `SuspicionSystem.Instance.Report()` 항상 호출 |

## Performance Implications
- **CPU**: `Update()` 분기 2회 (`_isHolding`, `IsOwner`) — 무시 가능
- **Memory**: float 2개 상태 — 무시 가능
- **Network**: ServerRpc 1회/상호작용 완료 — 무시 가능

## Migration Plan
신규 구현 — 마이그레이션 불필요.

## Validation Criteria
- 통합 테스트: `_holdProgress >= holdDuration` 시 ServerRpc 1회만 발화 (중복 없음)
- 통합 테스트: `CancelHold()` 후 ServerRpc 미발화
- 통합 테스트: 완료 시 `SuspicionSystem.Report()` 호출됨

## Related Decisions
- ADR-009: SuspicionSystem OverlapSphere 패턴 (Report 호출 계약)
- ADR-004: Network Topology Host-Client (서버 권위 원칙)
