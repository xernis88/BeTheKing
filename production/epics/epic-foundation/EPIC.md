# Epic: Foundation

> **Layer**: Foundation
> **GDD**: design/gdd/00-foundation.md
> **Architecture Module**: Foundation — 세션 수명·상태·네트워크 관리
> **Status**: Ready
> **Stories**: 4 stories created

## Overview

BeTheKing의 모든 시스템이 의존하는 최하단 레이어.
세 개의 매니저(GameStateManager, SessionTimeManager, GameNetworkManager)가
세션 전체 상태 FSM, 낮/밤 사이클 타이밍, Unity NGO 네트워크 연결을 각각 담당한다.
서버가 모든 시간과 상태에 대한 권위를 가지며, NetworkVariable로 클라이언트에 동기화한다.
**이 에픽이 안정화되기 전에 상위 레이어를 구현하지 않는다.**

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|-----------------|-------------|
| _(없음 — 플레이스홀더)_ | ADR 미작성 | — |

> ⚠️ ADR 미추적 상태. `/architecture-decision`으로 핵심 결정 문서화 권장.

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-FND-001 | 로비→로딩→인게임→게임오버 FSM 상태 전환 | ❌ No ADR |
| TR-FND-002 | 서버 기준 낮 3분/밤 1분 사이클 정확 동작 | ❌ No ADR |
| TR-FND-003 | 3일차 낮 시작 시 CoronationTrigger 이벤트 발행 | ❌ No ADR |
| TR-FND-004 | Host 이탈 시 60초 이내 Host Migration 완료 | ❌ No ADR |
| TR-FND-005 | 클라이언트 시간이 서버와 ±0.5초 이내 동기화 | ❌ No ADR |
| TR-FND-006 | 플레이어 정체 데이터가 다른 클라이언트에 미전송 | ❌ No ADR |
| TR-FND-007 | 최대 20명 연결 승인, 게임 시작 후 입장 차단 | ❌ No ADR |

## Implementation Notes

- `GameStateManager.cs`, `SessionTimeManager.cs`, `GameNetworkManager.cs` 이미 작성됨 (Phase 1 완료)
- NGO 2.3.2 패키지 manifest에 추가됨
- Steam Transport는 `STEAM_BUILD` 심볼로 격리 (포스트 MVP)

## Definition of Done

- [ ] 모든 스토리 구현·리뷰·`/story-done` 완료
- [ ] `design/gdd/00-foundation.md` 전체 Acceptance Criteria 검증
- [ ] Logic 스토리 유닛 테스트 `tests/unit/foundation/` 통과
- [ ] Host Migration 통합 테스트 통과

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Game State FSM](story-001-game-state-fsm.md) | Logic | Ready | N/A |
| 002 | [Session Time Cycle](story-002-session-time-cycle.md) | Logic | Ready | N/A |
| 003 | [Network Connection Approval](story-003-network-connection-approval.md) | Integration | Ready | N/A |
| 004 | [Host Migration](story-004-host-migration.md) | Integration | Ready | N/A |

## Next Step

Run `/story-readiness production/epics/epic-foundation/story-001-game-state-fsm.md`
