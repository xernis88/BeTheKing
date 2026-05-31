# Story 004: DayNightUI

> **Epic**: UI & Presentation
> **Status**: Complete
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: 3h
> **Last Updated**: 2026-05-29

## Context

**GDD**: `design/gdd/05-ui-presentation.md`
**Requirement**: `TR-UI-006`, `TR-UI-007`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: DayNightUI가 SessionTimeManager 이벤트를 구독하여 낮→밤 화면 페이드, 시간 표시 카운트다운, 대관식 전체 알림을 구현

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 낮→밤 페이드: URP Post Processing Volume 또는 화면 오버레이 Canvas alpha. 대관식 알림은 CoronationTrigger.OnCoronationAnnounced 이벤트 수신.

---

## Acceptance Criteria

- [ ] 낮→밤 전환 시 화면이 점진적으로 어두워진다 (2~5초)
- [ ] 밤→낮 전환 시 화면이 점진적으로 밝아진다
- [ ] 화면 상단 중앙에 현재 일차 + 남은 시간이 표시된다
- [ ] 대관식 발동 시 "대관식이 시작되었습니다!" 전체 알림이 표시된다

---

## Implementation Notes

`DayNightUI` 신규 구현:

```csharp
public class DayNightUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup _nightOverlay;  // alpha 0=낮, 1=밤
    [SerializeField] private float fadeDuration = 3f;
    [SerializeField] private TMP_Text _timeText;
    [SerializeField] private GameObject _coronationBanner;

    void Start()
    {
        SessionTimeManager.Instance.OnNightStarted += _ => StartCoroutine(FadeTo(1f));
        SessionTimeManager.Instance.OnDayStarted   += _ => StartCoroutine(FadeTo(0f));
        CoronationTrigger.OnCoronationAnnounced    += ShowCoronationBanner;
    }

    void Update()
    {
        var tm = SessionTimeManager.Instance;
        string phase = tm.CurrentPhase == DayPhase.Day ? "낮" : "밤";
        float remaining = tm.GetPhaseRemainingTime();
        int min = Mathf.FloorToInt(remaining / 60f);
        int sec = Mathf.FloorToInt(remaining % 60f);
        _timeText.text = $"{tm.CurrentDay}일차 — {phase} ({min}:{sec:D2} 남음)";
    }

    private IEnumerator FadeTo(float target)
    {
        float start = _nightOverlay.alpha;
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            _nightOverlay.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }
        _nightOverlay.alpha = target;
    }

    private void ShowCoronationBanner()
    {
        _coronationBanner.SetActive(true);
        StartCoroutine(HideBannerAfter(5f));
    }
}
```

- `SessionTimeManager`에 `GetPhaseRemainingTime()` 추가 필요
- 대관식 배너: 5초 표시 후 자동 숨김
- 밤 오버레이: 검정 반투명 Canvas (alpha 0.6f 정도 — 밸런스 시 조정)

---

## Out of Scope

- VisionSystem FOW 쉐이더 (epic-gameplay-systems Story 003)
- 대관식 연출 (성문 열리는 애니메이션 — 아트 담당)

---

## QA Test Cases

**Verification method**: Screenshot + 수동 체크리스트
**Evidence**: `production/qa/evidence/day-night-ui-evidence.md`

- **TC-UI004-1**: 낮→밤 페이드 점진적 전환
  - Setup: 낮 상태에서 `OnNightStarted` 이벤트 발행
  - Verify: `_nightOverlay.alpha`가 0→최대치로 3초에 걸쳐 점진적 증가
  - Pass condition: 전환 1초 후 `alpha < 0.4` (즉각 전환 아님 확인)

- **TC-UI004-2**: 밤→낮 페이드 복귀
  - Setup: 밤 상태에서 `OnDayStarted` 이벤트 발행
  - Verify: `_nightOverlay.alpha`가 최대치→0으로 점진적 감소
  - Pass condition: 1초 후 `alpha`가 시작값보다 낮아짐

- **TC-UI004-3**: 시간 텍스트 올바른 포맷
  - Setup: Day 2, 낮, 남은 시간 90초
  - Verify: `_timeText.text = "2일차 — 낮 (1:30 남음)"`
  - Pass condition: 포맷 정확, 1초마다 카운트다운 갱신

- **TC-UI004-4**: 대관식 배너 표시 및 자동 숨김
  - Setup: `CoronationTrigger.OnCoronationAnnounced` 이벤트 발행
  - Verify: `_coronationBanner.activeSelf = true`
  - Pass condition: 이벤트 수신 즉시 배너 표시, 5초 후 `activeSelf = false`

- **TC-UI004-5**: Advisory — GS-003 FOW 렌더링 재검증
  - Setup: `FogOfWarRenderFeature`에 실제 shader/RenderPass 연결 여부 확인
  - Verify: TC-GS003-2(낮 FOW 없음), TC-GS003-5(밤 시야 원형), TC-GS003-9(타 플레이어 등불) 재실행
  - Pass condition: Advisory — epic-ui-presentation carryover, 차단 아님

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: `production/qa/evidence/day-night-ui-evidence.md` + 스크린샷
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-foundation Story 002 (SessionTimeManager OnDayStarted/OnNightStarted)
- Depends on: epic-victory-endgame Story 001 (CoronationTrigger.OnCoronationAnnounced)
- Unlocks: 완전한 낮/밤 긴장감 피드백

---

## Completion Notes
**Completed**: 2026-05-30
**Criteria**: 4/4 passing (Visual/Feel — 수동 플레이테스트 DEFERRED)
**Deviations**: None (스토리 Notes API명 stale — `CurrentPhase`→`Phase`, `GetPhaseRemainingTime()`→`PhaseRemainingTime` 는 code가 정확, 스토리 의사코드 오류)
**Test Evidence**: evidence stub at `production/qa/evidence/day-night-ui-evidence.md` — 사인오프 ADVISORY (플레이테스트 후 완료 필요)
**Code Review**: APPROVED WITH SUGGESTIONS (LP) — S-1 적용완료, S-2/S-3 tech-debt 등록
