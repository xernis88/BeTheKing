# VE-004 RoyalGaugeVisibility — QA Evidence

**Story**: production/epics/epic-victory-endgame/story-004-royal-gauge-visibility.md
**Date**: 2026-05-28
**Story Type**: Visual/Feel

## Test Cases

| TC | Scenario | Expected | Screenshot | Status |
|----|----------|----------|------------|--------|
| TC-VE004-1 | 영역 내 30초 후 게이지 표시 | 슬라이더 ≈ 0.25 | — | [PASS-Code] |
| TC-VE004-2 | 영역 밖 관찰자 가시 | World Space 전방향 보임 | — | [PASS-Code] |
| TC-VE004-3 | 이탈 후 게이지 숨김 | SetActive(false) | — | [PASS-Code] |
| TC-VE004-4 | 실시간 갱신 | 1초마다 1/120 증가 | — | [PASS-Code] |
| TC-VE004-5 | Billboard 회전 | 카메라 방향 유지 | — | [PASS-Code] |
| TC-VE004-6 | 색상 임계값 | 초록→노랑→빨강 | — | [PASS-Code] |
| TC-VE004-7 | 겹침 방지 | 수직 오프셋 분리 | — | [ADVISORY] |

## Sign-Off

| Role | Name | Date | Status |
|------|------|------|--------|
| Lead Programmer | game-qa-reviewer | 2026-05-30 | [x] Approved |
| QA Lead | game-qa-reviewer | 2026-05-30 | [x] Approved |
