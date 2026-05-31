# Story 002: Session Time Cycle

> **Epic**: Foundation
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: 3h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/00-foundation.md`
**Requirements**: `TR-FND-002`, `TR-FND-003`, `TR-FND-005`

**ADR Governing Implementation**: N/A — ADR 미작성 (플레이스홀더 에픽)
**ADR Decision Summary**: SessionTimeManager.cs에 서버 권위 시간 관리 구현됨

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: `NetworkVariable<float>` 매 프레임 업데이트는 bandwidth 주의. 5초 강제 동기화 패턴 사용.

---

## Acceptance Criteria

- [ ] 서버 기준 낮 3분 / 밤 1분 사이클이 정확히 동작한다
- [ ] 3일차 낮 시작(경과 8분) 시 `OnCoronationStarted` 이벤트가 발행된다
- [ ] `OnDayStarted(day)` / `OnNightStarted(day)` 이벤트가 올바른 일차로 발행된다
- [ ] 클라이언트의 `Elapsed` 값이 서버 기준 ±0.5초 이내로 동기화된다
- [ ] 12분(총 세션) 경과 시 `OnSessionEnded` 이벤트가 발행된다
- [ ] `PhaseRemainingTime` 프로퍼티가 현재 페이즈 남은 시간을 정확히 반환한다

---

## Implementation Notes

`SessionTimeManager.cs`는 이미 작성됨. 이 스토리는 **테스트 작성 및 동작 검증**이 목표.

핵심 공식 검증:
```
현재 일차 = floor(elapsed / 4분) + 1
현재 페이즈 = (elapsed % 4분) < 3분 ? Day : Night
대관식 = currentDay == 3 && phase == Day
```

- NetworkVariable bandwidth: `_elapsed`는 매 프레임 변경되므로 Delta 압축 고려 여부 확인
- 경계값 테스트: elapsed = 179.9초(낮 마지막), 180.0초(밤 시작), 480.0초(대관식 시작)
- `GameState.InGame`이 아닐 때 시간이 흐르지 않는지 확인

---

## Out of Scope

- Story 001: GameState FSM (GameStateManager 담당)
- Story 003: 네트워크 연결 (GameNetworkManager 담당)

---

## QA Test Cases

- **AC-1**: 낮/밤 사이클 정확도
  - Given: `GameState.InGame`, elapsed = 0
  - When: 180초 경과
  - Then: `Phase == Night`, `OnNightStarted(1)` 발행됨
  - Edge cases: elapsed = 179.99초에도 `Day` 유지, 180.00초에 `Night` 전환

- **AC-2**: 대관식 트리거
  - Given: elapsed = 479.99초
  - When: elapsed가 480.00초 도달
  - Then: `_coronation.Value == true`, `OnCoronationStarted` 발행됨
  - Edge cases: 대관식은 1회만 발행 (반복 없음)

- **AC-3**: 이벤트 발행 순서
  - Given: Day 1 시작 (elapsed = 0)
  - When: 4분 경과 (Day 2 시작)
  - Then: `OnNightStarted(1)` → `OnDayStarted(2)` 순서로 발행

- **AC-4**: 세션 종료
  - Given: elapsed = 719.99초
  - When: elapsed가 720.00초 도달
  - Then: `OnSessionEnded` 발행, 이후 시간 진행 중단

- **AC-5**: 클라이언트 동기화
  - Given: 클라이언트 연결됨
  - When: 서버에서 3분 경과
  - Then: 클라이언트의 `Elapsed` 값이 서버와 ±0.5초 이내

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/foundation/session_time_cycle_test.cs` — 작성 및 통과 필요
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 001 (GameState.InGame 상태 필요)
- Unlocks: Story 004 (대관식 트리거 이벤트 활용)
