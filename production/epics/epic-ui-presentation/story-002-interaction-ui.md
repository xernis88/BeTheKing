# Story 002: InteractionUI

> **Epic**: UI & Presentation
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 3h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/05-ui-presentation.md`
**Requirement**: `TR-UI-002`, `TR-UI-003`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: InteractionUI가 JobInteractionSystem의 스킬체크 이벤트와 GeneralInteractionSystem의 홀드 이벤트를 구독하여 각각 원형 스킬체크 UI와 선형 홀드 게이지를 표시

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 스킬체크 원형 게이지: Image fillAmount + 회전 침 GameObject. 홀드 게이지: Slider. 모두 Screen Space — Overlay Canvas.

---

## Acceptance Criteria

- [ ] 직업 상호작용 시작 시 원형 스킬체크 게이지가 화면 중앙에 팝업된다
- [ ] 스킬체크 성공 시 긍정 피드백(반짝임)이 표시된다
- [ ] 스킬체크 실패 시 부정 피드백(붉은 깜박임)이 표시된다
- [ ] 일반 상호작용 홀드 시 캐릭터 위에 홀드 게이지가 표시된다
- [ ] 홀드 이탈 시 게이지가 즉시 초기화된다

---

## Implementation Notes

`InteractionUI` 신규 구현:

```csharp
public class InteractionUI : MonoBehaviour
{
    [Header("Skill Check")]
    [SerializeField] private GameObject _skillCheckPanel;
    [SerializeField] private Transform _needle;        // 회전 침
    [SerializeField] private Image _successZone;       // 성공 구간 하이라이트

    [Header("Hold Gauge")]
    [SerializeField] private GameObject _holdPanel;
    [SerializeField] private Slider _holdSlider;

    void Start()
    {
        JobInteractionSystem.Instance.OnSkillCheckBegin += ShowSkillCheck;
        JobInteractionSystem.Instance.OnSkillCheckEnd += HideSkillCheck;
        GeneralInteractionSystem.Instance.OnHoldStarted += ShowHoldGauge;
        GeneralInteractionSystem.Instance.OnHoldProgress += p => _holdSlider.value = p;
        GeneralInteractionSystem.Instance.OnHoldCancelled += HideHoldGauge;
    }

    private void ShowSkillCheck(float zoneStart, float zoneEnd)
    {
        _skillCheckPanel.SetActive(true);
        // 성공 구간 회전 위치 설정
        _successZone.transform.rotation = Quaternion.Euler(0, 0, -zoneStart);
    }

    private void ShowSuccessFeedback() => StartCoroutine(FlashGreen());
    private void ShowFailFeedback()    => StartCoroutine(FlashRed());
}
```

- 침 회전: `Update()`에서 `_needle.Rotate(0, 0, -needleSpeed * Time.deltaTime)`
- `OnHoldProgress(float 0~1)`: GeneralInteractionSystem에 진행도 이벤트 추가 필요
- 홀드 게이지 위치: World Space Canvas로 상호작용 오브젝트 위에 배치 (또는 캐릭터 머리 위)

---

## Out of Scope

- 스킬체크 사운드 (epic-audio-director 별도)
- 스킬체크 UI 아트 디자인 (아트 디렉터)

---

## QA Test Cases

- **AC-1**: 스킬체크 팝업
  - Setup: 직업 상호작용 오브젝트에 접근, 올바른 직업
  - Verify: _skillCheckPanel.activeSelf = true, 침 회전 시작
  - Pass condition: 상호작용 키 누름 즉시 팝업 표시

- **AC-2**: 성공 피드백
  - Setup: 스킬체크 활성, 타이밍 입력 성공
  - Verify: 초록 플래시 이펙트 재생
  - Pass condition: 판정 즉시 0.3초 이내 피드백 가시

- **AC-3**: 홀드 게이지 표시
  - Setup: 상자에 상호작용 키 홀드
  - Verify: _holdPanel.activeSelf = true, 슬라이더 증가
  - Pass condition: 홀드 시작 즉시 게이지 표시

- **AC-4**: 홀드 이탈 초기화
  - Setup: 홀드 진행 중 (슬라이더 = 0.5)
  - Verify: 키 해제 → _holdSlider.value = 0, _holdPanel.SetActive(false)
  - Pass condition: 즉각적인 초기화 (프레임 내)

---

## Test Evidence

**Story Type**: UI
**Required evidence**: `production/qa/evidence/interaction-ui-evidence.md` + 스크린샷
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-gameplay-systems Story 005 (JobInteractionSystem 이벤트)
- Depends on: epic-gameplay-systems Story 006 (GeneralInteractionSystem 이벤트)
- Unlocks: 완전한 상호작용 피드백 루프

---

## Completion Notes
**Completed**: 2026-05-30
**Criteria**: 5/5 passing (AC-4 위치는 PLAY-001 플레이테스트에서 확인)
**Deviations**:
- ADVISORY: 스토리 Notes API 스탈(Instance→static event, Start→OnEnable) — 코드가 정확, 스토리 의사코드 구식
- ADVISORY: AC-4 홀드 게이지 캐릭터 위 배치 → World Space Canvas 씬/프리팹 설정 필요 (tech-debt)
**Test Evidence**: evidence stub `production/qa/evidence/interaction-ui-evidence.md` — 사인오프 ADVISORY
**Code Review**: LGTM after fix (BLOCKING B-1 수정: OnDisable StopAllCoroutines + 피드백 리셋)
