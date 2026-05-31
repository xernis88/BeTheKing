# Epic: Victory & Endgame

> **Layer**: Feature
> **GDD**: design/gdd/04-victory-endgame.md
> **Architecture Module**: Victory — 승리 조건·게임 종료
> **Status**: Ready
> **Stories**: 4 stories

## Overview

게임의 피날레를 구성하는 레이어.
CoronationTrigger(3일차 성문 개방·왕자 활성화), ThroneZoneManager(왕좌 영역 감지),
RoyalGaugeSystem(왕권 게이지 상승·초기화·누적 포인트), VictoryManager(2분 연속 또는 포인트 1위 판정)
으로 구성된다. 왕권 게이지가 머리 위에 가시화되어 대관식이 자연스러운 배틀로얄 피날레가 된다.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|-----------------|-------------|
| _(없음 — 플레이스홀더)_ | ADR 미작성 | — |

> ⚠️ ADR 미추적 상태.

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-VICT-001 | 3일차 낮 시작과 동시에 성문 개방 | ❌ No ADR |
| TR-VICT-002 | 3일차 낮 시작과 동시에 왕자 NPC 활성화 | ❌ No ADR |
| TR-VICT-003 | 왕좌 영역 진입 시 게이지 상승 | ❌ No ADR |
| TR-VICT-004 | 영역 이탈 즉시 게이지 0 초기화 | ❌ No ADR |
| TR-VICT-005 | 게이지 120(2분) 도달 시 즉시 승리 | ❌ No ADR |
| TR-VICT-006 | 이탈로 초기화된 게이지가 누적 포인트에 가산 | ❌ No ADR |
| TR-VICT-007 | 12분 경과 시 누적 포인트 1위 승리 | ❌ No ADR |
| TR-VICT-008 | 모든 플레이어에게 왕권 게이지 가시화 | ❌ No ADR |
| TR-VICT-009 | 생존자 1명 시 즉시 승리 판정 | ❌ No ADR |

## Definition of Done

- [ ] 모든 스토리 구현·리뷰·`/story-done` 완료
- [ ] `design/gdd/04-victory-endgame.md` 전체 Acceptance Criteria 검증
- [ ] RoyalGaugeSystem 게이지 로직 유닛 테스트 통과
- [ ] VictoryManager 3가지 승리 조건 유닛 테스트 통과
- [ ] 대관식 플레이테스트 증거 (`production/qa/evidence/`)

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | CoronationTrigger | Integration | Ready | N/A |
| 002 | ThroneZoneManager & RoyalGaugeSystem | Logic | Ready | N/A |
| 003 | VictoryManager | Logic | Ready | N/A |
| 004 | RoyalGaugeVisibility | Visual/Feel | Ready | N/A |

## Next Step

Run `/story-readiness production/epics/epic-victory-endgame/story-001-coronation-trigger.md`
