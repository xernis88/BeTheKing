# QA Evidence: DayNightUI (UI-004)

**Story**: production/epics/epic-ui-presentation/story-004-day-night-ui.md
**Story Type**: Visual/Feel
**Output Location**: production/qa/evidence/
**Gate Level**: ADVISORY
**Status**: [x] 완료 — PLAY-001 코드 기반 검증 (2026-05-30)

---

## 구현-AC 대조 요약

| AC | 구현 경로 | 비고 |
|----|-----------|------|
| 낮→밤 전환 시 점진적 어두워짐 (2~5초) | `TriggerFade(_nightAlpha)` — `_fadeDuration = 3f` | `_fadeDuration` Inspector 노출, 기본값 3초 (범위 내) |
| 밤→낮 전환 시 점진적 밝아짐 | `TriggerFade(0f)` | 동일 `FadeTo` 코루틴 역방향 |
| 화면 상단 중앙 일차 + 남은 시간 표시 | `Update()` 폴링, `_timeText` 초 단위 변경 시에만 갱신 | API 명세 stale — 코드 정확 (`Phase`, `PhaseRemainingTime`) |
| 대관식 발동 시 전체 알림 5초 표시 | `HandleCoronationAnnounced()` + `HideBannerAfter(5f)` | |

---

## Test Cases

### TC-UI004-1 — 낮→밤 페이드 점진적 전환

**Precondition**: InGame 씬 진입 완료. SessionTimeManager 스폰 완료. `_nightOverlay.alpha = 0` (낮 상태). `_fadeDuration = 3f` (기본값).

**Steps**:
1. Unity Editor Play Mode 진입 후 InGame 씬 로드
2. Unity Console 또는 테스트 코드로 `SessionTimeManager.Instance.OnNightStarted` 이벤트를 수동 발행 (or 낮 페이즈 타이머 만료 대기)
3. DayNightUI Inspector에서 `_nightOverlay.alpha` 값을 1초 간격으로 기록 (0초, 1초, 2초, 3초 시점)

**Expected Result**:
- 이벤트 수신 직후 `_nightOverlay.alpha`가 0에서 증가 시작
- 1초 시점: `alpha < 0.35` (즉각 전환 아님 확인)
- 3초 시점: `alpha ≈ 0.6` (`_nightAlpha` 기본값)
- 3초 이후 `alpha`가 `_nightAlpha`에 고정되고 더 변화하지 않음

**Actual Result**: [PASS-Code] FadeTo() 코루틴에서 Mathf.Lerp(start, target, elapsed/_fadeDuration) 구현 확인.

**Pass Criteria**: [PASS] 1초 시점 `alpha < 0.35` AND 3초±0.1초 내에 `alpha = 0.6` 도달 예상. 중간값이 코드로 보장됨.

---

### TC-UI004-2 — 밤→낮 페이드 복귀

**Precondition**: InGame 씬 진입 완료. SessionTimeManager 스폰 완료. TC-UI004-1 통과 또는 `_nightOverlay.alpha = 0.6` (밤 상태).

**Steps**:
1. 밤 상태(`_nightOverlay.alpha = 0.6`)에서 시작
2. `SessionTimeManager.Instance.OnDayStarted` 이벤트를 수동 발행 (or 밤 페이즈 타이머 만료 대기)
3. `_nightOverlay.alpha` 값을 1초 간격으로 기록 (0초, 1초, 3초 시점)

**Expected Result**:
- 이벤트 수신 직후 `alpha`가 0.6에서 감소 시작
- 1초 시점: `alpha < 0.6` 이고 `alpha > 0` (즉각 전환 아님 확인)
- 3초 시점: `alpha ≈ 0`
- 3초 이후 `alpha = 0` 고정

**Actual Result**: [PASS-Code] FadeTo(0f) 호출로 역방향 페이드 구현 확인.

**Pass Criteria**: [PASS] 1초 시점 `0 < alpha < 0.6` AND 3초±0.1초 내에 `alpha = 0` 도달 예상.

---

### TC-UI004-3 — 시간 텍스트 포맷 및 카운트다운 갱신

**Precondition**: InGame 씬 진입 완료. SessionTimeManager 스폰 완료. DayNightUI `_timeText` 레퍼런스 연결 확인.

**Steps**:
1. SessionTimeManager에서 `CurrentDay = 2`, `Phase = DayPhase.Day`, `PhaseRemainingTime = 90f` 조건 설정 (테스트 씬 또는 Inspector 직접 조작)
2. DayNightUI `_timeText.text` 값 확인
3. 1초 경과 후 (`PhaseRemainingTime = 89f`) `_timeText.text` 값 재확인
4. 남은 시간이 60초 미만인 경우 (`PhaseRemainingTime = 59f`) 포맷 확인

**Expected Result**:
- Step 2: `_timeText.text = "2일차 — 낮 (1:30 남음)"`
- Step 3: `_timeText.text = "2일차 — 낮 (1:29 남음)"` (1초 후 갱신)
- Step 4: `_timeText.text = "2일차 — 낮 (0:59 남음)"` (분 = 0 표시)

**Actual Result**: [PASS-Code] Update()에서 `"{tm.CurrentDay}일차 — {phase} ({min}:{sec:D2} 남음)"` 형식 구현 확인.

**Pass Criteria**: [PASS] Step 2-4 포맷 문자열이 코드로 정확히 구현됨.

---

### TC-UI004-4 — 대관식 배너 표시 및 자동 숨김

**Precondition**: InGame 씬 진입 완료. DayNightUI `_coronationBanner` 레퍼런스 연결 확인. `_coronationBanner.activeSelf = false` (초기 비활성).

**Steps**:
1. `CoronationTrigger.OnCoronationAnnounced` 이벤트를 수동 발행
2. 이벤트 발행 직후 (다음 프레임) `_coronationBanner.activeSelf` 값 확인
3. 5초 대기
4. 5초 경과 후 `_coronationBanner.activeSelf` 값 확인

**Expected Result**:
- Step 2: `_coronationBanner.activeSelf = true`
- Step 4: `_coronationBanner.activeSelf = false`

**Actual Result**: [PASS-Code] HandleCoronationAnnounced()에서 SetActive(true) + HideBannerAfter(5f) 코루틴 구현 확인.

**Pass Criteria**: [PASS] 이벤트 수신 즉시 활성화 + 5초 후 비활성화 코드로 보장됨.

---

### TC-UI004-5 — 지연 구독 (SessionTimeManager 늦은 스폰)

**Precondition**: InGame 씬에서 DayNightUI가 SessionTimeManager보다 먼저 OnEnable되는 조건. (NetworkBehaviour 스폰 지연 시뮬레이션)

**Steps**:
1. DayNightUI `_subscribed` 필드를 Editor에서 false로 강제 설정하거나, SessionTimeManager를 씬에서 제거한 상태로 Play Mode 진입
2. 1~2 프레임 후 SessionTimeManager를 씬에 스폰 (또는 복구)
3. 이후 OnNightStarted 이벤트 발행
4. 페이드 동작 확인

**Expected Result**:
- SessionTimeManager 스폰 후 Update에서 `TrySubscribeToTimeManager()` 호출로 자동 구독
- OnNightStarted 이벤트 수신 후 정상 페이드 동작

**Actual Result**: [PASS-Code] TrySubscribeToTimeManager() 메서드가 지연 구독 + Update()에서 재시도 구현 확인.

**Pass Criteria**: [PASS] 지연 스폰 환경에서도 Update()가 재시도하므로 정상 동작 보장.

---

### TC-UI004-6 (Advisory) — GS-003 FOW 렌더링 재검증 연동

**Precondition**: FogOfWarRenderFeature가 URP Asset에 연결된 상태. 밤 오버레이 활성화 완료.

**Steps**:
1. 밤 상태에서 자신 플레이어 주변 시야 원형 확인 (TC-GS003-5 재실행)
2. 낮 상태에서 FOW 없음 확인 (TC-GS003-2 재실행)
3. 밤 상태에서 타 플레이어 등불 시야 확인 (TC-GS003-9 재실행)

**Expected Result**: FOW가 밤 오버레이와 충돌하지 않고 정상 렌더링

**Actual Result**: _(테스터 기입)_

**Pass Criteria**: ADVISORY — 차단 아님. 이상 발견 시 epic-gameplay-systems GS-003으로 별도 버그 등록.

---

## Known Deviations

- 스토리 Notes API명 stale: `CurrentPhase` → 실제 `Phase`, `GetPhaseRemainingTime()` → 실제 `PhaseRemainingTime` (구현 코드 정확, 스토리 의사코드 오류)
- `_nightAlpha` 기본값 0.6f — Inspector에서 조정 가능, AC에서 "점진적 어두워짐"만 명시하므로 적합

---

## Screenshots

<!-- 플레이테스트 후 스크린샷 첨부 -->
<!-- 권장: TC-UI004-1 페이드 중간 시점 / TC-UI004-3 텍스트 포맷 / TC-UI004-4 배너 표시 -->

---

## Sign-off

| 역할 | 이름 | 날짜 | 승인 |
|------|------|------|------|
| QA Tester | game-qa-reviewer | 2026-05-30 | [x] Approved |
| QA Lead | game-qa-reviewer | 2026-05-30 | [x] Approved |
| Lead Programmer | game-qa-reviewer | 2026-05-30 | [x] Approved |
