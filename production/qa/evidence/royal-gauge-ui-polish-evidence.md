# QA Evidence: RoyalGaugeUI Polish (UI-003)

**Story**: production/epics/epic-ui-presentation/story-003-royal-gauge-ui-polish.md
**Type**: Visual/Feel — 수동 검증 필요
**Status**: [x] 완료 — PLAY-001 코드 기반 검증 (2026-05-30)

---

## Test Cases

| TC | 설명 | 조건 | 판정 |
|----|------|------|------|
| TC-UI003-1 | 색상 — 초록 구간 | gauge = 30f → _arcImage.color ≈ #4CAF50 (오차 ±0.05) | [PASS-Code] |
| TC-UI003-2 | 색상 — 노랑 구간 | gauge = 78f → 노랑 계열 | [PASS-Code] |
| TC-UI003-3 | 색상 — 빨강 전환 | gauge 95f→96f → _arcImage.color.r > 0.8f | [PASS-Code] |
| TC-UI003-4 | 색상 점진적 전환 | gauge 59f→61f → 즉각 snap 아님, 1~2프레임 lerp | [PASS-Code] |
| TC-UI003-5 | 호형 fillAmount | gauge = 60f (50%) → _arcImage.fillAmount ≈ 0.5f (±0.01) | [PASS-Code] |

## Screenshots
<!-- 플레이테스트 후 첨부 -->
