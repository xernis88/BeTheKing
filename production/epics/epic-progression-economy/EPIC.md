# Epic: Progression & Economy

> **Layer**: Feature
> **GDD**: design/gdd/03-progression-economy.md
> **Architecture Module**: Progression — 성장·자원 순환
> **Status**: Ready
> **Stories**: 4 stories

## Overview

플레이어 성장과 자원 순환을 담당하는 레이어.
LevelSystem(1일 1회 확정 스탯 성장), TraitTreeSystem(스킬북→특성 포인트→패시브 3방향),
WeaponSystem(종류·등급·파밍), CurrencySystem(서버 권위 금화), JobSystem(직업 15종, MVP: 1종)으로 구성된다.
낮에 번 돈이 밤의 성장으로 이어지는 경제 순환이 게임의 핵심 동기 구조다.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|-----------------|-------------|
| _(없음 — 플레이스홀더)_ | ADR 미작성 | — |

> ⚠️ ADR 미추적 상태.

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-PROG-001 | 직업 미니게임 성공 시 금화 지급 | ❌ No ADR |
| TR-PROG-002 | 레벨업 시 HP·공격력·스태미나 상승 | ❌ No ADR |
| TR-PROG-003 | 1일 1회 초과 레벨업 불가 | ❌ No ADR |
| TR-PROG-004 | 스킬북 획득 시 특성 포인트 +1 | ❌ No ADR |
| TR-PROG-005 | 특성 포인트 투자 시 패시브 효과 적용 | ❌ No ADR |
| TR-PROG-006 | 발자국 가시화 공격형 특성 보유 시에만 활성 | ❌ No ADR |
| TR-PROG-007 | 무기 등급별 공격력 차이 명확 존재 | ❌ No ADR |
| TR-PROG-008 | 화폐량 조작 서버에서 거부 | ❌ No ADR |

## Definition of Done

- [ ] 모든 스토리 구현·리뷰·`/story-done` 완료
- [ ] `design/gdd/03-progression-economy.md` 전체 Acceptance Criteria 검증
- [ ] LevelSystem 1일 1회 제한 유닛 테스트 통과
- [ ] TraitTreeSystem 패시브 효과 적용 유닛 테스트 통과
- [ ] CurrencySystem 서버 권위 보안 테스트 통과

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | CurrencySystem | Logic | Ready | N/A |
| 002 | LevelSystem | Logic | Ready | N/A |
| 003 | TraitTreeSystem | Integration | Ready | N/A |
| 004 | WeaponSystem | Logic | Ready | N/A |

## Next Step

Run `/story-readiness production/epics/epic-progression-economy/story-001-currency-system.md`
