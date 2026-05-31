# Story 001: Game State FSM

> **Epic**: Foundation
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: 2h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/00-foundation.md`
**Requirement**: `TR-FND-001`

**ADR Governing Implementation**: N/A — ADR 미작성 (플레이스홀더 에픽)
**ADR Decision Summary**: GameStateManager.cs에 패턴 매칭 기반 FSM 구현됨

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: NetworkVariable<GameState>는 NGO 2.3.2에서 byte enum 직렬화 지원. 검증 필요.

---

## Acceptance Criteria

- [ ] `Lobby → Loading → InGame → GameOver → Lobby` 순서 전환이 서버에서 정상 동작한다
- [ ] 유효하지 않은 전환 (`Lobby → GameOver` 등)이 거부되고 경고 로그가 출력된다
- [ ] 상태 변경 시 `OnStateChanged(prev, next)` 이벤트가 서버·클라이언트 모두에서 발행된다
- [ ] 클라이언트는 서버의 상태를 `NetworkVariable`로 올바르게 수신한다

---

## Implementation Notes

`GameStateManager.cs`는 이미 작성됨. 이 스토리는 **테스트 작성 및 동작 검증**이 목표.

- 유닛 테스트: `IsValidTransition()` 패턴 매칭 커버리지 100%
- 네트워크 동기화 검증: 로컬 호스트 환경에서 클라이언트가 상태 변경을 수신하는지 확인
- `DontDestroyOnLoad` 동작 확인 (씬 전환 후에도 Instance 유지)

---

## Out of Scope

- Story 002: 세션 시간·낮/밤 전환 (SessionTimeManager 담당)
- Story 003: 네트워크 연결 승인 (GameNetworkManager 담당)

---

## QA Test Cases

- **AC-1**: 유효 전환 허용
  - Given: GameStateManager가 `Lobby` 상태
  - When: 서버에서 `TransitionTo(Loading)` 호출
  - Then: `_state.Value == Loading`, `OnStateChanged(Lobby, Loading)` 발행
  - Edge cases: 클라이언트에서 호출 시 무시되어야 함

- **AC-2**: 유효하지 않은 전환 거부
  - Given: `Lobby` 상태
  - When: `TransitionTo(GameOver)` 호출
  - Then: 상태 변경 없음, 경고 로그 출력
  - Edge cases: 동일 상태로 전환 시도 (`Lobby → Lobby`) 도 거부

- **AC-3**: 이벤트 발행 확인
  - Given: 구독자가 `OnStateChanged`에 등록됨
  - When: 유효 전환 발생
  - Then: 구독자의 콜백이 정확한 `(prev, next)` 값으로 호출됨

- **AC-4**: 클라이언트 동기화
  - Given: 클라이언트가 서버에 연결됨
  - When: 서버에서 상태 전환
  - Then: 클라이언트의 `Current` 프로퍼티가 동일한 상태를 반환

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/foundation/game_state_fsm_test.cs` — 작성 및 통과 필요
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: 없음 (Foundation 최초 스토리)
- Unlocks: Story 002, Story 003, Story 004
