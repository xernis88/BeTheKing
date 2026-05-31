# ADR-002: NPC AI — 직접 구현 Hierarchical FSM

**Status**: Accepted  
**Date**: 2026-05-24  
**Deciders**: 개발자

## Context

BeTheKing의 NPC는 세 종류(일반 NPC ~70, 자객 NPC 8-10, 왕자 NPC 1)로 복잡도가 다르다. AI 프레임워크 선택이 성능과 유지보수에 직접 영향을 준다.

## Decision

**직접 구현 Hierarchical FSM (계층형 유한 상태 기계)**을 채택한다.

- 외부 AI 패키지(Unity Behavior, Behavior Designer 등) 미사용
- 상태 인터페이스 `INpcState`를 정의하고 각 NPC 종류별 구체 상태 클래스 구현
- 복잡한 자객 NPC는 상위 FSM(전투/비전투) + 하위 FSM(세부 행동)으로 중첩

```csharp
public interface INpcState {
    void Enter(NpcController npc);
    void Execute(NpcController npc);
    void Exit(NpcController npc);
}
```

## Alternatives Considered

| 옵션 | 이유 |
|------|------|
| Unity Behavior package | 틱마다 그래프 순회 비용, time-slicing 제어권 제한 |
| Behavior Designer (Asset) | 외부 의존성, 라이선스 비용, 동일한 틱 제어 문제 |
| DOTS/Jobs 기반 AI | 100 에이전트 규모에서 오버킬, 학습 비용 과다 |

## Consequences

**긍정:**
- **조건 평가 비용 직접 제어** — 언제 체크할지 코드 레벨에서 결정
- **NpcUpdateScheduler와 궁합** — `Execute()` 호출 시점을 스케줄러가 완전 제어
- **디버깅 단순** — 상태가 명시적, 런타임에서 현재 상태 즉시 확인 가능
- **의존성 없음** — Unity 버전 업그레이드 시 외부 패키지 호환성 걱정 없음

**제약:**
- 상태 수가 많아지면 전이 조건 관리가 복잡해질 수 있음 → 상태 전이 테이블 문서화 필수
- 비주얼 디버깅 도구가 없으므로 `OnDrawGizmos`로 현재 상태 표시 구현 권장

## NPC별 상태 설계

| NPC 종류 | 상태 |
|---------|------|
| 일반 NPC (70) | `Idle → Wander → React → Flee` |
| 자객 NPC (8-10) | 상위: `Patrol ↔ Combat` / 하위: `Seek → Chase → Attack → Disengage` |
| 왕자 NPC (1) | `Escort → Flee → Hidden` (이벤트 기반 전이) |

## Implementation Notes

- 기반 클래스: `NpcController.cs` — 현재 상태 보유, `Execute()` 위임
- 상태 전이: 각 `Execute()` 내부에서 조건 판단 후 `TransitionTo(newState)` 호출
- 서버 권위: 모든 상태 전이는 서버에서만 발생, 클라이언트는 애니메이션만 구동
