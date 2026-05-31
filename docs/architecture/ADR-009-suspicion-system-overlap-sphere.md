# ADR-009: SuspicionSystem — OverlapSphereNonAlloc 기반 수상행동 이벤트 전파

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS |
| **Domain** | Physics |
| **Knowledge Risk** | MEDIUM |
| **References Consulted** | `docs/engine-reference/unity/modules/physics.md`, `docs/engine-reference/unity/deprecated-apis.md` |
| **Post-Cutoff APIs Used** | `Physics.OverlapSphereNonAlloc` — Unity 6 동일 API, PhysX 5.1 기반 |
| **Verification Required** | OverlapSphereNonAlloc 반환 count가 버퍼 크기(32) 초과 시 감지 누락 확인 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-004 (NGO Host-Client — IsServer 가드 패턴) |
| **Enables** | AssassinNPCAI 추적 로직 (ADR-002 FSM 연동) |
| **Blocks** | Story GS-004 (SuspicionSystem 구현), Story GS-005 (JobInteractionSystem), Story GS-006 (GeneralInteractionSystem) |
| **Ordering Note** | ADR-004가 Accepted 상태여야 IsServer 패턴 사용 가능 |

## Context

### Problem Statement
수상행동(비직업 상호작용, 직업 불일치, 전투)이 발생했을 때 서버가 반경 R 이내의 관찰자(자객 NPC, 플레이어)를 탐지하고 이벤트를 전파해야 한다. 탐지 API 선택과 이벤트 전파 패턴을 결정해야 한다.

### Constraints
- 서버 전용 실행 (`IsServer` 필수)
- Report()는 매 상호작용마다 호출 — 프레임마다 호출되는 hot path는 아님
- 버퍼 크기: 맵 내 최대 관찰자 수(자객 NPC 최대 10 + 플레이어 최대 20 = 30) 기준 32 충분

### Requirements
- 발생 위치 반경 R 이내 자객 NPC에게 `OnSuspicionDetected()` 직접 호출
- 반경 R 이내 플레이어에게 ClientRpc로 이벤트 전달
- 반경 외 관찰자에게 이벤트 미전달
- 서버 외 호출 시 즉시 반환

## Decision

`SuspicionSystem`은 서버 전용 NetworkBehaviour로, `Physics.OverlapSphereNonAlloc`을 사용해 반경 탐지 시 GC 할당을 제거하고, 탐지된 관찰자에게 직접 메서드 호출로 이벤트를 전파한다.

### Architecture Diagram
```
[JobInteractionSystem / GeneralInteractionSystem / CombatSystem]
  → SuspicionSystem.Report(actorClientId, position)  [서버 전용]

[Server — SuspicionSystem.Report()]
  → Physics.OverlapSphereNonAlloc(position, R, _buffer, layerMask)
  → foreach hit in buffer[0..count]:
      AssassinNPCAI → OnSuspicionDetected(actorClientId, position)
      PlayerObserver → OnSuspicionEventClientRpc(actorClientId, position)
```

### Key Interfaces
```csharp
public class SuspicionSystem : NetworkBehaviour
{
    [SerializeField] private float _detectionRadius = 10f;
    [SerializeField] private LayerMask _observerLayerMask;

    private const int OverlapBufferSize = 32;
    private readonly Collider[] _overlapBuffer = new Collider[OverlapBufferSize];

    public static SuspicionSystem Instance { get; private set; }

    // 수상행동 보고 진입점 — 서버 전용
    // actorClientId: 수상행동을 한 플레이어 ClientId
    // position: 수상행동 발생 월드 위치
    public void Report(ulong actorClientId, Vector3 position);
}
```

## Alternatives Considered

### Alternative 1: Physics.OverlapSphere (할당 버전)
- **Description**: 매 Report() 호출마다 Collider[] 배열을 힙에 새로 할당
- **Pros**: 코드가 약간 단순
- **Cons**: GC 할당. Report()가 잦아질 경우 프레임 스파이크 위험
- **Rejection Reason**: Unity 가이드라인에서 NonAlloc 권장. 같은 결과를 GC 없이 얻을 수 있음

### Alternative 2: C# 이벤트/Action 구독 패턴
- **Description**: 관찰자가 SuspicionSystem에 등록, Report() 발생 시 등록된 핸들러 호출
- **Pros**: 느슨한 결합, 관찰자 목록 유연
- **Cons**: 관찰자 등록/해제 관리 필요. NetworkObject 생성/소멸 주기와 구독 동기화 어려움
- **Rejection Reason**: 반경 기반 필터링을 이벤트 시스템으로 구현하면 복잡도 증가. OverlapSphere가 반경 탐지를 정확히 수행하므로 구독 패턴 불필요

## Consequences

### Positive
- GC 없는 반경 탐지 (NonAlloc 버퍼 재사용)
- 서버 권위 탐지 — 클라이언트 조작 불가
- 구조 단순 — 호출자가 Report() 하나만 알면 됨

### Negative
- 버퍼 크기(32) 초과 시 관찰자 감지 누락 — 현재 최대 30명으로 허용 범위
- 정적 싱글톤(`Instance`)은 테스트 시 모킹 어려움

### Risks
- **버퍼 오버플로우**: 향후 플레이어/NPC 수가 32 초과 시 감지 누락. 완화: `OverlapBufferSize` 상수로 분리, 플레이어 수 상한 변경 시 함께 조정
- **레이어 마스크 미설정**: `_observerLayerMask`가 0이면 아무것도 감지 안 됨. 완화: Awake에서 Assert 검증

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| 02-gameplay-systems.md | TR-GAME-005: 탐지 이벤트는 반경 R 이내 관찰자에게만 전달 | OverlapSphereNonAlloc으로 반경 내 오브젝트만 탐지 |
| 02-gameplay-systems.md | TR-GAME-006: 직업 일치 상호작용 성공 시 탐지 이벤트 미발행 | Report() 호출 책임을 호출자(JobInteractionSystem)에 위임 — 성공 시 미호출 |

## Performance Implications
- **CPU**: Report() 호출당 OverlapSphereNonAlloc 1회. 상호작용 이벤트 기반으로 프레임당 최대 수 회
- **Memory**: Collider[32] 고정 버퍼 — 256바이트 (참조형 8바이트 × 32)
- **Network**: 반경 내 플레이어 수만큼 ClientRpc 발송

## Validation Criteria
- Report() 호출 후 반경 내 AssassinNPCAI.OnSuspicionDetected() 호출 확인
- 반경 외 NPC에게 미전달 확인
- IsServer=false 환경에서 Report() 호출 시 OverlapSphere 미실행 확인

## Related Decisions
- ADR-004: Network Topology (NGO Host-Client, IsServer 패턴)
- ADR-002: NPC AI FSM (AssassinNPCAI.OnSuspicionDetected 수신처)
- ADR-008: FootprintSystem (동일한 서버 권위 이벤트 발행 패턴)
