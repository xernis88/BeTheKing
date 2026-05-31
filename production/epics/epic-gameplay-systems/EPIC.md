# Epic: Gameplay Systems

> **Layer**: Feature
> **GDD**: design/gdd/02-gameplay-systems.md
> **Architecture Module**: Gameplay — 전투·시야·탐지·상호작용·NPC AI
> **Status**: Ready
> **Stories**: 8 stories

## Overview

플레이어가 매 순간 경험하는 핵심 메카닉 레이어.
**2-A 전투·이동** (스태미나·전투·이동), **2-B 시야·탐지** (안개·등불·수상함·발자국),
**2-C 상호작용** (직업 미니게임·일반 홀드·변장), **2-D NPC AI** (일반·자객·왕자)
네 그룹으로 구성되며, 이 에픽이 게임의 핵심 긴장감과 재미를 결정한다.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|-----------------|-------------|
| _(없음 — 플레이스홀더)_ | ADR 미작성 | — |

> ⚠️ ADR 미추적 상태.

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-GAME-001 | 스태미나 소모 후 5초 경과 시 자동 회복 시작 | ❌ No ADR |
| TR-GAME-002 | 스태미나 0에서 공격/달리기 입력 무시 | ❌ No ADR |
| TR-GAME-003 | 낮/밤 시야 반경 전환 | ❌ No ADR |
| TR-GAME-004 | 등불 ON 시 주변에 시야 범위 노출 | ❌ No ADR |
| TR-GAME-005 | 비직업 상호작용 시 SuspicionSystem 이벤트 발행 | ❌ No ADR |
| TR-GAME-006 | 직업 일치 상호작용 성공 시 수상함 이벤트 미발행 | ❌ No ADR |
| TR-GAME-007 | 달리기 시 발자국 생성·30초 후 소멸 | ❌ No ADR |
| TR-GAME-008 | 공격형 특성 미보유자에게 발자국 비가시 | ❌ No ADR |
| TR-GAME-009 | 자객 NPC 수상행동 감지 시 추적 시작 | ❌ No ADR |
| TR-GAME-010 | 자객 NPC 일정 거리 이탈 시 추적 포기·복귀 | ❌ No ADR |
| TR-GAME-011 | 왕자 NPC 대관식 전 피해 무효 | ❌ No ADR |
| TR-GAME-012 | 데바데식 스킬체크 미니게임 직업 상호작용 | ❌ No ADR |
| TR-GAME-013 | 시간제 홀드 일반 상호작용 | ❌ No ADR |

## Definition of Done

- [ ] 모든 스토리 구현·리뷰·`/story-done` 완료
- [ ] `design/gdd/02-gameplay-systems.md` 전체 Acceptance Criteria 검증
- [ ] StaminaSystem 유닛 테스트 통과
- [ ] SuspicionSystem 유닛 테스트 통과
- [ ] 자객 NPC AI 통합 테스트 통과
- [ ] 낮/밤 시야 전환 플레이테스트 증거 (`production/qa/evidence/`)

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | StaminaSystem Core Logic | Logic | Ready | N/A |
| 002 | MovementSystem & FootprintSystem | Integration | Ready | N/A |
| 003 | VisionSystem & LanternSystem | Visual/Feel | Ready | N/A |
| 004 | SuspicionSystem | Integration | Ready | N/A |
| 005 | JobInteractionSystem | Logic | Ready | N/A |
| 006 | GeneralInteractionSystem | Integration | Ready | N/A |
| 007 | AssassinNPCAI | Integration | Ready | N/A |
| 008 | PrinceNPCAI | Logic | Ready | N/A |

## Next Step

Run `/story-readiness production/epics/epic-gameplay-systems/story-001-stamina-system.md`
