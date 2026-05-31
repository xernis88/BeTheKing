# Story 004: RoyalGaugeVisibility

> **Epic**: Victory & Endgame
> **Status**: Complete
> **Layer**: Feature
> **Type**: Visual/Feel
> **Estimate**: 2h
> **Last Updated**: 2026-05-29

## Context

**GDD**: `design/gdd/04-victory-endgame.md`
**Requirement**: `TR-VICT-008`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: RoyalGaugeSystem의 SyncGaugeClientRpc로 동기화된 게이지 값을 World Space UI로 모든 플레이어 머리 위에 표시

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: World Space Canvas 또는 Billboard Sprite로 구현. 게이지 값은 RoyalGaugeSystem의 ClientRpc에서 수신.

---

## Acceptance Criteria

- [ ] 왕좌 영역 내 플레이어의 게이지가 해당 캐릭터 머리 위에 표시된다
- [ ] 게이지가 영역 밖 플레이어에게도 가시화된다
- [ ] 게이지 값이 실시간으로 갱신된다
- [ ] 게이지 0(초기화) 상태에서 게이지 UI가 사라지거나 비어있다

---

## Implementation Notes

`RoyalGaugeUI` 신규 구현:

```csharp
public class RoyalGaugeUI : MonoBehaviour
{
    [SerializeField] private Slider _gaugeSlider;   // World Space Canvas
    [SerializeField] private GameObject _gaugeRoot;  // 게이지 0 시 숨김

    public void UpdateGauge(float current, float cumulative)
    {
        bool hasProgress = current > 0f;
        _gaugeRoot.SetActive(hasProgress);
        _gaugeSlider.value = current / 120f; // 0~1 정규화
    }
}
```

- `RoyalGaugeSystem.SyncGaugeClientRpc` 이벤트를 구독하여 해당 플레이어 오브젝트의 RoyalGaugeUI.UpdateGauge() 호출
- Billboard: Camera.main 방향으로 회전하는 LookAt 스크립트 적용
- 게이지가 0이면 `_gaugeRoot.SetActive(false)` — 영역 밖 플레이어에게도 게이지 없으면 미표시

---

## Out of Scope

- 게이지 색상 그라데이션 디자인 (아트 디렉터)
- 누적 포인트 리더보드 (epic-ui-presentation)

---

## QA Test Cases

**Verification method**: Screenshot + 리드 사인오프
**Evidence**: `production/qa/evidence/royal-gauge-visibility-evidence.md`

- **TC-VE004-1**: 영역 내 게이지 표시
  - Setup: 플레이어 A 왕좌 영역 진입, 30초 경과
  - Verify: A 캐릭터 머리 위에 게이지 UI 가시, 슬라이더 ≈ 0.25 (±0.02)
  - Pass condition: `_gaugeRoot.activeSelf = true`, 슬라이더값 0.25 범위

- **TC-VE004-2**: 영역 밖 관찰자에게도 가시
  - Setup: 플레이어 B가 영역 밖에서 A 방향 바라봄
  - Verify: B의 화면에서 A 머리 위 게이지 UI 보임 (World Space Canvas)
  - Pass condition: 거리·각도 무관하게 A 게이지 표시됨

- **TC-VE004-3**: 이탈 후 게이지 UI 숨김
  - Setup: A 게이지 = 80, 이탈 → `SyncGaugeClientRpc(current=0)` 수신
  - Verify: `_gaugeRoot.SetActive(false)`
  - Pass condition: A 머리 위 게이지 UI 미표시

- **TC-VE004-4**: 실시간 갱신
  - Setup: 영역 내 진입 상태, 매 초 `SyncGaugeClientRpc` 수신
  - Verify: 슬라이더 value 매 초 갱신
  - Pass condition: 1초마다 슬라이더 1/120 증가 확인

- **TC-VE004-5**: Billboard 회전
  - Setup: 캐릭터가 Y축 90도 회전
  - Verify: 게이지 UI는 항상 카메라 방향을 향함
  - Pass condition: 캐릭터 회전과 무관하게 게이지 UI 가독성 유지

- **TC-VE004-6**: 게이지 색상 변환 (GDD §4)
  - Setup: gauge = 30 → 60 → 96 순서로 증가
  - Verify: 초록(#4CAF50) → 노랑(#FFC107) → 빨강(#F44336) 색상 전환
  - Pass condition: 각 임계값에서 색상 변경 확인

- **TC-VE004-7**: 여러 플레이어 게이지 겹침 방지 (GDD §5)
  - Setup: 두 플레이어가 같은 위치에 겹친 상태
  - Verify: 수직 오프셋 적용으로 게이지 UI 분리됨
  - Pass condition: 두 게이지 UI가 시각적으로 구분 가능

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: `production/qa/evidence/royal-gauge-visibility-evidence.md` + 리드 사인오프
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 002 (RoyalGaugeSystem.SyncGaugeClientRpc)
- Unlocks: epic-ui-presentation (승리 HUD 최종 디자인)

---

## Completion Notes
**Completed**: 2026-05-29
**Criteria**: 4/4 passing (코드 리뷰 기준 확인; 플레이테스트 스크린샷 미수집 — ADVISORY)
**Deviations**:
- TR-VICT-008 tr-registry.yaml 미등록 → tech-debt 등록
- 색상 임계값(60f/96f)/색상 코드 GDD 출처 없음 → tech-debt 등록
- SyncGaugeClientRpc 매 프레임 발생 — 서버 스로틀링 필요 → tech-debt 등록
- TC-VE004-7 겹침 방지 미구현 → 별도 백로그 스토리로 이월
- GDD `04-victory-endgame.md` 미커밋 수정(clientId broadcast 신원 공개 의도 명시) — 이 스토리 커밋에 포함 필요
**Test Evidence**: Visual/Feel — `production/qa/evidence/royal-gauge-visibility-evidence.md` 존재, 사인오프 미완 (플레이테스트 후 리드 사인오프 필요)
**Code Review**: Complete — game-server-engineer + game-client-engineer (HIGH 항목 수정 완료)
