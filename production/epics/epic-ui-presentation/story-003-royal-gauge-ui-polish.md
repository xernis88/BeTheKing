# Story 003: RoyalGaugeUI Polish

> **Epic**: UI & Presentation
> **Status**: Complete
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: 2h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/05-ui-presentation.md`
**Requirement**: `TR-UI-004`, `TR-UI-005`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: epic-victory-endgame Story 004에서 구현된 기본 RoyalGaugeUI에 색상 그라데이션(초록→노랑→빨강)과 호형(arc) 시각 디자인을 적용

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: Image type = Filled (radial 360) 또는 커스텀 Arc 쉐이더. 색상 lerp는 Color.Lerp 또는 Gradient.

---

## Acceptance Criteria

- [ ] 게이지 0~50%(0~60초)에서 초록색
- [ ] 게이지 50~80%(60~96초)에서 노란색
- [ ] 게이지 80~100%(96~120초)에서 빨간색
- [ ] 색상 전환이 즉각적이 아닌 점진적으로 변화한다
- [ ] 게이지 형태가 원형 호(arc) 디자인이다

---

## Implementation Notes

`RoyalGaugeUI`(epic-victory-endgame Story 004 기반) 색상 로직 추가:

```csharp
// RoyalGaugeUI.UpdateGauge()에 추가
private static readonly Color Green  = new Color(0.298f, 0.686f, 0.314f); // #4CAF50
private static readonly Color Yellow = new Color(1.000f, 0.757f, 0.027f); // #FFC107
private static readonly Color Red    = new Color(0.957f, 0.263f, 0.212f); // #F44336

private void UpdateColor(float gauge)
{
    Color target;
    if      (gauge < 60f)  target = Color.Lerp(Green,  Yellow, (gauge - 0f)  / 60f);
    else if (gauge < 96f)  target = Color.Lerp(Yellow, Red,    (gauge - 60f) / 36f);
    else                   target = Red;

    _arcImage.color = Color.Lerp(_arcImage.color, target, Time.deltaTime * 5f);
}
```

- 호형 게이지: `Image` type을 Filled(Radial 360)로 설정 후 fillAmount = gauge/120
- 세계 공간 Billboard 회전은 LookAt으로 항상 카메라 방향 유지 (Story 004 기존 구현)

---

## Out of Scope

- 게이지 애니메이션 (맥박 효과 등 — 포스트 MVP)

---

## QA Test Cases

- **AC-1**: 색상 초록 구간
  - Setup: gauge = 30 (25%)
  - Verify: _arcImage.color가 초록 계열 (#4CAF50 ± 오차)
  - Pass condition: RGB 비교 허용 오차 0.05

- **AC-2**: 색상 빨강 전환
  - Setup: gauge 95 → 96으로 증가
  - Verify: 색상이 Red 방향으로 lerp 시작
  - Pass condition: _arcImage.color.r > 0.8f

- **AC-3**: 호형 fillAmount 연동
  - Setup: gauge = 60 (50%)
  - Verify: _arcImage.fillAmount ≈ 0.5f
  - Pass condition: 허용 오차 0.01

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: `production/qa/evidence/royal-gauge-ui-polish-evidence.md` + 스크린샷
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-victory-endgame Story 004 (RoyalGaugeUI 기본 구현)
- Unlocks: 완전한 왕권 게이지 시각 피드백

---

## Completion Notes
**Completed**: 2026-05-30
**Criteria**: 5/5 passing
**Deviations**:
- ADVISORY: _gaugeSlider + _arcImage 동시 연결 시 fillAmount 중복 업데이트 (기능 버그 없음, tech-debt)
- ADVISORY: 스토리 Notes 구간별 Lerp 그라데이션 vs 실제 스냅+전환Lerp 방식 차이 — AC 요구사항 충족
**Test Evidence**: evidence stub `production/qa/evidence/royal-gauge-ui-polish-evidence.md` — 사인오프 ADVISORY
**Code Review**: LGTM (QA-lead dual review)
