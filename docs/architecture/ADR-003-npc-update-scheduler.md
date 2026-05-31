# ADR-003: NPC 업데이트 — 독립 NpcUpdateScheduler (Time-Slicing)

**Status**: Accepted (MVP Revision)  
**Date**: 2026-05-24  
**Revised**: 2026-05-30  
**Deciders**: 개발자

## Context

~80 NPC의 AI가 매 프레임 동시에 `Update()`를 실행하면 프레임 스파이크가 발생한다. 특히 NavMesh 경로 재계산과 Physics.OverlapSphere는 비용이 크다. 업데이트 시점을 분산시키는 전략이 필요하다.

## Decision

### MVP 결정 (2026-05-30 개정)

**MVP(NPC 3~5개) 범위에서는 개별 `MonoBehaviour.Update()` 직접 실행을 허용한다.**

- MVP 플레이어 3~4명 + NPC 3~5개 기준: 동시 Update() 부하는 무시 가능한 수준
- 프레임 스파이크 임계값: NPC ≥ 15개 초과 시 스케줄러 도입이 필요해짐
- `NpcUpdateScheduler` 구현은 **NPC 확장(Alpha 단계)으로 공식 이연**

**이연 조건**: NPC 수가 15개를 초과하거나 프로파일링에서 NPC Update 비용이 프레임 예산의 20%를 초과할 때 아래 원안 결정을 구현한다.

### 풀 비전 결정 (원안 — 이연)

**독립 NpcUpdateScheduler** 매니저를 두고 모든 NPC AI 업데이트를 이 매니저를 통해 분산 실행한다.

- NPC 개별 `MonoBehaviour.Update()` 비활성화 (`enabled = false`)
- `NpcUpdateScheduler`가 등록된 NPC를 N개씩 나눠 프레임마다 순번 실행
- 거리 기반 적응형 주기: 카메라/플레이어 근접 NPC는 더 자주, 원거리는 덜 자주

```csharp
// 개념 구조
public class NpcUpdateScheduler : NetworkBehaviour {
    private List<NpcController> _npcs;
    private int _cursor;
    private const int BatchSize = 8;  // 프레임당 8개

    void Update() {
        if (!IsServer) return;
        for (int i = 0; i < BatchSize; i++) {
            _npcs[_cursor].ManualUpdate();
            _cursor = (_cursor + 1) % _npcs.Count;
        }
    }
}
```

## Alternatives Considered

| 옵션 | 이유 |
|------|------|
| 각 NPC MonoBehaviour.Update() 직접 사용 | 80개 동시 실행 → 경로 재계산 스파이크 |
| GameNetworkManager 내부 관리 | 단일 책임 원칙 위반, 튜닝 시 네트워크 코드 수정 필요 |
| Coroutine WaitForSeconds 분산 | 코루틴 오버헤드, 정밀한 배치 제어 어려움 |

## Consequences

**긍정:**
- 프레임당 AI 업데이트 비용 예측 가능 (BatchSize로 상한 고정)
- NavMesh 경로 재계산 스파이크 제거
- 업데이트 주기 독립 튜닝 — 다른 시스템 건드릴 필요 없음
- ADR-002 FSM의 `Execute()` 호출 시점을 완전 제어

**제약:**
- NPC 반응 지연이 최대 `(NpcCount / BatchSize)` 프레임 발생 → BatchSize 튜닝 필요
- 서버 전용 실행 (`if (!IsServer) return`) 필수 — 클라이언트에서 실행 시 중복 처리

## Performance Budget

| NPC 수 | BatchSize | 업데이트 주기 (60fps 기준) |
|--------|-----------|--------------------------|
| 80 NPC | 8 / frame | 각 NPC 약 10프레임(0.17초)마다 1회 |
| 80 NPC | 16 / frame | 각 NPC 약 5프레임(0.08초)마다 1회 |

일반 NPC: BatchSize 8 (0.17초 주기) 충분  
자객 NPC: 별도 고주기 리스트로 분리 (0.1초 이하 목표)

## Implementation Notes

- `NpcUpdateScheduler`는 서버 씬에서 싱글톤으로 존재
- NPC 등록/해제: `Register(NpcController)` / `Unregister(NpcController)`
- 자객 NPC 전용 `_assassinBatch` 리스트 별도 관리 (타겟 근접 시 고주기)
- NavMesh 경로 재계산은 `ManualUpdate()` 내부에서 `remainingDistance` 임계값 기반 조건부 실행

---

## Simulation LOD — 거리 기반 갱신 주기

### 게임 디자인 제약 (필수)

**NPC는 어떤 상태에서도 절대 멈추지 않는다.**

BeTheKing의 핵심 재미는 NPC와 플레이어의 구분 불가능성이다. 플레이어가 접근 시 NPC가 갑자기 움직이기 시작하면 "활성화 반경"이 메타 단서가 되어 게임 긴장감이 무너진다. 따라서:

- **Dormant(완전 정지) 상태 금지** — 아무리 먼 NPC도 위치 이동은 유지
- **LOD 전환이 행동 변화로 감지되어선 안 됨** — 전환 반경(50m)은 플레이어 유효 시야(~15m)보다 충분히 커야 함
- **Ghost 경로가 Full AI 경로와 크게 달라선 안 됨** — 먼 거리에서 보이는 대략적 이동 방향이 일치해야

### 3단계 LOD 정의

| LOD | 조건 (최근접 플레이어 거리) | AI 내용 | 갱신 주기 |
|-----|--------------------------|---------|----------|
| **Active** | 0 ~ 50m | NavMesh + 전체 FSM + 상호작용 감지 | 프레임당 (Time-Slicing BatchSize 포함) |
| **Ghost** | 50 ~ 120m | 웨이포인트 간 `Vector3.MoveTowards` 위치 보간만 (NavMesh 없음) | 1초마다 1회 |
| **Sparse** | 120m+ | 목적지 위치값만 갱신 (이동 중인 것처럼 보간 유지) | 5초마다 1회 |

> 거리 기준은 20명 플레이어 중 **최근접 거리** 기준. 어느 한 명이라도 범위 안에 있으면 상위 LOD 유지.

### LOD 전환 규칙

- **Active → Ghost**: 위치·속도 연속성 유지 (현재 이동 방향 그대로 이어받기, 순간 이동/정지 금지)
- **Ghost → Active**: NavMesh 경로를 현재 위치에서 새로 계산 (목적지는 동일하게 유지)
- **전환은 1프레임 내 완료** — 중간 상태 없음

### 구현 스켈레톤

```csharp
public enum NpcSimLod { Active, Ghost, Sparse }

// NpcUpdateScheduler.Update() 내부
private NpcSimLod GetLod(NpcController npc) {
    float nearest = GetNearestPlayerDistance(npc.transform.position);
    if (nearest < 50f)  return NpcSimLod.Active;
    if (nearest < 120f) return NpcSimLod.Ghost;
    return NpcSimLod.Sparse;
}

// Ghost: NavMesh 없이 위치만 이동
private void GhostUpdate(NpcController npc) {
    npc.transform.position = Vector3.MoveTowards(
        npc.transform.position, npc.CurrentWaypoint, npc.WalkSpeed * GhostDeltaTime);
    if (Vector3.Distance(npc.transform.position, npc.CurrentWaypoint) < 0.5f)
        npc.PickNextWaypoint(); // 단순 다음 웨이포인트 선택
}
```
