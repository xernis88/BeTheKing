# Story 001: HUDManager

> **Epic**: UI & Presentation
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 2h
> **Last Updated**: 2026-05-29

## Context

**GDD**: `design/gdd/05-ui-presentation.md`
**Requirement**: `TR-UI-001`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: HUDManager가 StaminaSystem·CurrencySystem·WeaponSystem·PlayerManager로부터 이벤트로 값을 수신하여 상시 HUD 요소를 갱신

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: Unity UI Toolkit (UIDocument) 또는 UGUI Canvas — 현재 프로젝트 UI 표준은 확정 전. 스태미나 바는 Slider/ProgressBar로 처리.

---

## Acceptance Criteria

- [ ] 스태미나 바가 실시간으로 현재 스태미나값을 반영한다
- [ ] 보유 금화량이 수신 즉시 갱신된다
- [ ] 현재 복장/직업 아이콘이 표시된다
- [ ] 현재 무기 아이콘 + 등급이 표시된다
- [ ] 생존 인원이 "생존 X/20" 형식으로 표시된다

---

## Implementation Notes

`HUDManager` 신규 구현:

```csharp
public class HUDManager : MonoBehaviour
{
    [SerializeField] private Slider _staminaBar;
    [SerializeField] private TMP_Text _goldText;
    [SerializeField] private TMP_Text _survivorText;
    [SerializeField] private Image _weaponIcon;
    [SerializeField] private Image _jobIcon;

    void Start()
    {
        StaminaSystem.Instance.OnStaminaChanged += UpdateStamina;
        CurrencySystem.Instance.OnBalanceUpdated += gold => _goldText.text = $"{gold}";
        PlayerManager.Instance.OnSurvivorCountChanged += count =>
            _survivorText.text = $"생존 {count}/20";
    }

    private void UpdateStamina(float current, float max)
    {
        _staminaBar.value = current / max;
    }
}
```

- StaminaSystem에 `OnStaminaChanged(float current, float max)` 이벤트 추가 필요
- 복장/무기 아이콘: ScriptableObject 아이콘 참조

---

## Out of Scope

- SpectatorSystem HUD (포스트 MVP)
- 전투 중 요소 페이드 아웃 (TBD — 밸런스 단계)

---

## QA Test Cases

**Verification method**: Screenshot + 수동 체크리스트
**Evidence**: `production/qa/evidence/hud-manager-evidence.md`

- **TC-UI001-1**: 스태미나 바 실시간 반영
  - Setup: 스태미나 = 100, `StaminaSystem.TryConsume(30)` 호출
  - Verify: `_staminaBar.value = 0.7f (70%)`
  - Pass condition: 소모 즉시 바 길이 감소 (지연 없음)

- **TC-UI001-2**: 금화 텍스트 즉시 갱신
  - Setup: 금화 0, `CurrencySystem.Award(clientId, 10)` 호출
  - Verify: `_goldText.text = "10"`
  - Pass condition: 지급 이벤트 수신 즉시 텍스트 갱신

- **TC-UI001-3**: 생존 인원 표시 갱신
  - Setup: 생존자 20명 → 1명 사망
  - Verify: `_survivorText.text = "생존 19/20"`
  - Pass condition: `OnSurvivorCountChanged` 수신 즉시 갱신

- **TC-UI001-4**: 복장/직업 아이콘 표시
  - Setup: 플레이어 직업 배정됨
  - Verify: 해당 직업 아이콘이 HUD에 표시됨
  - Pass condition: 아이콘 null 오류 없이 렌더링됨

- **TC-UI001-5**: 무기 아이콘 + 등급 표시
  - Setup: 플레이어 무기 장착
  - Verify: 무기 아이콘 + 등급 레이블 HUD에 표시됨
  - Pass condition: 미장착 시 기본 표시, 장착 시 해당 아이콘으로 갱신

---

## Test Evidence

**Story Type**: UI
**Required evidence**: `production/qa/evidence/hud-manager-evidence.md` + 스크린샷
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-gameplay-systems Story 001 (StaminaSystem 이벤트)
- Depends on: epic-progression-economy Story 001 (CurrencySystem 이벤트)
- Depends on: epic-core-services Story 001 (PlayerManager 생존 인원 이벤트)
- Unlocks: 완전한 플레이어 피드백 루프

---

## Completion Notes
**Completed**: 2026-05-29
**Criteria**: 5/5 구현 확인 (코드 리뷰 기준; 플레이테스트 스크린샷 미수집 — ADVISORY)
**Deviations**:
- TR-UI-001 tr-registry.yaml 미등록 → tech-debt 등록
- 스토리 Implementation Notes API명 stale (OnStaminaChanged → OnCurrentChanged, OnSurvivorCountChanged → AliveCount.OnValueChanged) — 문서 업데이트 필요
- PlayerManager.cs, WeaponData.cs 수정 — AC 구현에 필수, 최소 변경
- 스토리 TC 번호 혼용 (TC-UI001-3 스토리 vs evidence 파일 불일치) — evidence 파일 기준 테스트
**Test Evidence**: UI — `production/qa/evidence/hud-manager-evidence.md` 존재, 사인오프 미완 (플레이테스트 후 처리)
**Code Review**: Complete — game-client-engineer + game-server-engineer (A1/A2/A3 수정 완료)
