# ADR-008: FootprintSystem — 단명 NetworkObject 스폰 패턴

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS (NGO 2.x) |
| **Domain** | Networking |
| **Knowledge Risk** | MEDIUM |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md` |
| **Post-Cutoff APIs Used** | `NetworkObject.Spawn()` — NGO 2.x 동일 API |
| **Verification Required** | ServerRpc → Spawn → Coroutine Despawn 정상 동작 확인 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-005 (StaminaSystem — MovementSystem이 StaminaSystem.TryConsume() 호출) |
| **Enables** | AssassinNPCAI 발자국 정보 활용 |
| **Blocks** | None |
| **Ordering Note** | StaminaSystem이 구현 완료된 후 MovementSystem 구현 가능 |

## Context

### Problem Statement
달리기 중 발자국을 모든 클라이언트에 표시하되, 공격형 특성 미보유 플레이어에게는 숨겨야 한다. 발자국은 30초 후 자동 소멸해야 한다.

### Constraints
- 서버가 발자국 생성을 권위적으로 처리해야 함
- 클라이언트별 가시 여부가 다를 수 있음
- 발자국 오브젝트가 일시적(30초)이므로 오브젝트 풀링 없이 단순 Spawn/Despawn

### Requirements
- 달리기 중 0.5초 간격으로 발자국 스폰
- 30초 후 자동 Despawn
- 공격형 특성 여부에 따라 클라이언트가 Renderer on/off

## Decision

`FootprintSystem`은 ServerRpc를 통해 서버에서 NetworkObject를 Spawn하고, 코루틴으로 30초 후 Despawn한다. 클라이언트 가시 제어는 NGO NetworkObject 가시성 API가 아닌 **Renderer.enabled** 로 처리한다.

### Architecture Diagram
```
[Client — IsOwner (모든 플레이어)]
  MovementSystem.Update()
    → SprintTickServerRpc(deltaTime, pos)  [ServerRpc]

[Server]
  MovementSystem.SprintTickServerRpc()
    → _stamina.TryConsume() → false → StopSprintClientRpc()
    → _footprint.SpawnFootprintServerRpc(pos)  [ServerRpc]
  FootprintSystem.SpawnFootprintServerRpc()
    → Instantiate(prefab) → NetworkObject.Spawn()
    → StartCoroutine(DespawnAfter(30f))

[All Clients — ClientRpc or NetworkObject sync]
  FootprintSystem.SetAttackTraitOwner(bool)
    → foreach fp → Renderer.enabled = hasAttackTrait
```

### Key Interfaces
```csharp
// MovementSystem
public class MovementSystem : NetworkBehaviour
{
    [SerializeField] private StaminaSystem _stamina;
    [SerializeField] private FootprintSystem _footprint;
    public bool IsSprinting { get; private set; }
    public void RequestSprint();
    public void StopSprint();
}

// FootprintSystem
public class FootprintSystem : NetworkBehaviour
{
    [ServerRpc] public void SpawnFootprintServerRpc(Vector3 pos);
    public void SetAttackTraitOwner(bool hasAttackTrait);
}
```

## Alternatives Considered

### Alternative 1: NGO NetworkObject.NetworkShow/Hide
- **Description**: 서버에서 클라이언트별 NetworkObject 가시 제어
- **Pros**: 네트워크 레벨에서 객체 자체를 숨김
- **Cons**: NGO 2.x에서 per-client visibility는 복잡도가 높고, 발자국처럼 단명 오브젝트에 과한 설계
- **Rejection Reason**: Renderer.enabled로 충분하며 구현이 단순

### Alternative 2: 오브젝트 풀링
- **Description**: 발자국 오브젝트를 풀에서 재사용
- **Pros**: GC 감소
- **Cons**: 발자국 최대 수(달리기 30초 × 2/초 = 60개)가 제한적이라 풀링 이득이 미미
- **Rejection Reason**: 단순 Spawn/Despawn으로 충분

## Consequences

### Positive
- 구현이 단순하고 NGO 표준 패턴 준수
- 서버 권위 스폰으로 치팅 방지

### Negative
- Renderer.enabled는 오브젝트가 클라이언트에 존재하되 안 보이는 방식 — 약간의 네트워크 오버헤드
- 발자국 수가 많아지면 NetworkObject 수 증가

### Risks
- NGO 2.x에서 단명 NetworkObject 다수 스폰 시 성능 — Footprint 최대 60개 동시 존재로 허용 범위

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| 02-gameplay-systems.md | TR-GAME-007: 달리기 중 발자국 생성/소멸 | ServerRpc Spawn + Coroutine Despawn |
| 02-gameplay-systems.md | TR-GAME-008: 공격형 특성 미보유 시 발자국 비가시 | Renderer.enabled 클라이언트 게이팅 |

## Performance Implications
- **CPU**: 코루틴 30개 이하 동시 실행 (60초 ÷ 0.5s = 최대 60 footprint, 단 이동 플레이어당)
- **Memory**: NetworkObject 최대 ~60개/플레이어
- **Network**: ServerRpc 호출 0.5초마다 (허용 범위)

## Validation Criteria
- Integration 테스트: SpawnFootprintServerRpc 호출 후 NetworkObject 존재 확인
- 30초 후 Despawn 확인
- hasAttackTrait=false 시 Renderer.enabled=false 확인

## Related Decisions
- ADR-005: StaminaSystem (TryConsume 인터페이스)
- ADR-004: Network Topology (NGO Host-Client)
