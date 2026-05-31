# Epic: Core Services

> **Layer**: Core
> **GDD**: design/gdd/01-core-services.md
> **Architecture Module**: Core Services — 월드·플레이어·NPC 생명주기
> **Status**: Ready
> **Stories**: 4 stories

## Overview

Foundation 위에서 동작하는 서비스 레이어.
PlayerManager(스폰/사망/정체 격리), NPCManager(3종 NPC 풀링), MapManager(5구역 마름모 맵·성문 개폐),
LootManager(장비·스킬북 드롭·파밍)가 상위 게임플레이 시스템의 기반 데이터를 제공한다.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|-----------------|-------------|
| _(없음 — 플레이스홀더)_ | ADR 미작성 | — |

> ⚠️ ADR 미추적 상태.

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-CORE-001 | 게임 시작 시 플레이어 20명 맵 내 분산 스폰 | ❌ No ADR |
| TR-CORE-002 | 각 플레이어에게 직업·복장 배정 | ❌ No ADR |
| TR-CORE-003 | 일반 NPC ~70명 구역별 분산 배치 | ❌ No ADR |
| TR-CORE-004 | 자객 NPC 8~10마리 구역별 분산 배치 | ❌ No ADR |
| TR-CORE-005 | 3일차 낮 시작 시 성문 개방 | ❌ No ADR |
| TR-CORE-006 | 플레이어 사망 시 장비 해당 위치에 드롭 | ❌ No ADR |
| TR-CORE-007 | 플레이어 정체 정보 다른 클라이언트 미노출 | ❌ No ADR |
| TR-CORE-008 | NPC 오브젝트 풀링으로 런타임 Instantiate 최소화 | ❌ No ADR |

## Definition of Done

- [ ] 모든 스토리 구현·리뷰·`/story-done` 완료
- [ ] `design/gdd/01-core-services.md` 전체 Acceptance Criteria 검증
- [ ] NPC 풀링 성능 테스트 (100 NPC 스폰 시 프레임 드롭 없음)
- [ ] 정체 격리 보안 테스트 (클라이언트 패킷에 신분 데이터 미포함 확인)

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | PlayerManager Spawn & Identity | Integration | Ready | N/A |
| 002 | MapManager Zone & Gate | Integration | Ready | N/A |
| 003 | NPCManager Pool & Placement | Integration | Ready | N/A |
| 004 | LootManager Death Drop & World Items | Integration | Ready | N/A |

## Next Step

Run `/story-readiness production/epics/epic-core-services/story-001-player-spawn-identity.md`
