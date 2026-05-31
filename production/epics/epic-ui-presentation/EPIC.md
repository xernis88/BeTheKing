# Epic: UI & Presentation

> **Layer**: Presentation
> **GDD**: design/gdd/05-ui-presentation.md
> **Architecture Module**: UI — 인게임 화면·피드백·연출
> **Status**: Ready
> **Stories**: 5 stories

## Overview

플레이어가 보는 모든 화면과 피드백을 담당하는 최상단 레이어.
HUDManager(스태미나·금화·복장·무기), InteractionUI(스킬체크·홀드 게이지),
RoyalGaugeUI(머리 위 왕권 게이지), DayNightUI(낮/밤 전환 연출·카운트다운),
GameOverUI(사망→통계→로비 복귀)로 구성된다.
정보는 최소화하되, 게이지 하나가 차오를 때 심박수가 올라가는 시각적 피드백을 목표로 한다.

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|-----------------|-------------|
| _(없음 — 플레이스홀더)_ | ADR 미작성 | — |

> ⚠️ ADR 미추적 상태.

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-UI-001 | 스태미나 바 실시간 현재값 반영 | ❌ No ADR |
| TR-UI-002 | 스킬체크 게이지 직업 상호작용 시 표시 | ❌ No ADR |
| TR-UI-003 | 홀드 게이지 일반 상호작용 키 홀드 시 표시·이탈 시 초기화 | ❌ No ADR |
| TR-UI-004 | 왕권 게이지 영역 내 모든 플레이어 머리 위 표시 | ❌ No ADR |
| TR-UI-005 | 게이지 진행도에 따라 색상 변경 (초록→노랑→빨강) | ❌ No ADR |
| TR-UI-006 | 낮→밤 전환 시 화면 점진적 어두워짐 | ❌ No ADR |
| TR-UI-007 | 대관식 발동 시 전체 알림 표시 | ❌ No ADR |
| TR-UI-008 | 사망 시 통계 표시·로비 복귀 버튼 즉시 활성화 | ❌ No ADR |

## Definition of Done

- [ ] 모든 스토리 구현·리뷰·`/story-done` 완료
- [ ] `design/gdd/05-ui-presentation.md` 전체 Acceptance Criteria 검증
- [ ] 모든 UI 스토리 스크린샷 증거 + 리드 사인오프 (`production/qa/evidence/`)
- [ ] SpectatorSystem 포스트 MVP로 미포함 확인

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | HUDManager | UI | Ready | N/A |
| 002 | InteractionUI | UI | Ready | N/A |
| 003 | RoyalGaugeUI Polish | Visual/Feel | Ready | N/A |
| 004 | DayNightUI | Visual/Feel | Ready | N/A |
| 005 | GameOverUI | UI | Ready | N/A |

## Next Step

Run `/story-readiness production/epics/epic-ui-presentation/story-001-hud-manager.md`
