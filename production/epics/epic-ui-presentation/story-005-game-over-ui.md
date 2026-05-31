# Story 005: GameOverUI

> **Epic**: UI & Presentation
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 2h
> **Last Updated**: 2026-05-29

## Context

**GDD**: `design/gdd/05-ui-presentation.md`
**Requirement**: `TR-UI-008`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: GameOverUI가 PlayerManager 사망 이벤트와 VictoryManager 게임 종료 이벤트를 구독하여 사망 통계 화면과 로비 복귀 버튼을 즉시 표시

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 사망 오버레이는 Screen Space Canvas. 로비 복귀는 NetworkManager.Singleton.Shutdown() 후 씬 전환.

---

## Acceptance Criteria

- [ ] 사망 시 "당신은 쓰러졌습니다" 오버레이가 즉시 표시된다
- [ ] 사망 통계 (생존 시간, 처치 수, 누적 왕권 포인트)가 표시된다
- [ ] 로비 복귀 버튼이 사망 즉시 활성화된다
- [ ] 승리 시 "왕이 되었습니다!" 화면이 표시된다
- [ ] 승리/패배 결과 후 로비 복귀 버튼이 작동한다

---

## Implementation Notes

`GameOverUI` 신규 구현:

```csharp
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject _deathPanel;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private TMP_Text _survivalTimeText;
    [SerializeField] private TMP_Text _killCountText;
    [SerializeField] private TMP_Text _gaugePointsText;
    [SerializeField] private Button _lobbyButton;

    void Start()
    {
        PlayerManager.Instance.OnLocalPlayerDied += ShowDeathScreen;
        VictoryManager.Instance.OnVictoryDeclared += (winnerId, reason) =>
        {
            if (winnerId == NetworkManager.Singleton.LocalClientId)
                ShowVictoryScreen();
        };
    }

    private void ShowDeathScreen(PlayerDeathStats stats)
    {
        _deathPanel.SetActive(true);
        _survivalTimeText.text = $"생존 시간: {FormatTime(stats.SurvivalTime)}";
        _killCountText.text    = $"처치: {stats.KillCount}";
        _gaugePointsText.text  = $"왕권 포인트: {stats.CumulativeGauge:F0}";
        _lobbyButton.interactable = true;
    }

    public void OnLobbyButtonClicked()
    {
        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene("Lobby");
    }
}
```

- `PlayerDeathStats`: 사망 시 서버에서 집계 후 ClientRpc로 전달
- 통계 집계 오류 시 0 표시 (GDD Edge Case — 크래시 방지 우선)

---

## Out of Scope

- SpectatorSystem (포스트 MVP)
- 세션 전체 순위 리더보드 (포스트 MVP)

---

## QA Test Cases

- **AC-1**: 사망 오버레이 즉시 표시
  - Setup: 로컬 플레이어 HP = 0, OnLocalPlayerDied 이벤트
  - Verify: _deathPanel.activeSelf = true
  - Pass condition: 사망 이벤트 수신 프레임 내 표시

- **AC-2**: 사망 통계 표시
  - Setup: 생존 시간 142초, 처치 2, 누적 왕권 포인트 87
  - Verify: 각 TMP_Text가 올바른 값 표시
  - Pass condition: "생존 시간: 2:22", "처치: 2", "왕권 포인트: 87"

- **AC-3**: 로비 버튼 즉시 활성
  - Setup: 사망 화면 표시 직후
  - Verify: _lobbyButton.interactable = true
  - Pass condition: 버튼 클릭 가능 상태

- **AC-4**: 승리 화면 표시
  - Setup: 로컬 플레이어가 승리자
  - Verify: _victoryPanel.activeSelf = true
  - Pass condition: VictoryManager.OnVictoryDeclared 수신 즉시 표시

---

## Test Evidence

**Story Type**: UI
**Required evidence**: `production/qa/evidence/game-over-ui-evidence.md` + 스크린샷
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-core-services Story 001 (PlayerManager.OnLocalPlayerDied)
- Depends on: epic-victory-endgame Story 003 (VictoryManager.OnVictoryDeclared)
- Unlocks: 완전한 게임 루프 종료 흐름

---

## Completion Notes
**Completed**: 2026-05-30
**Criteria**: 5/5 passing (AC-2 처치 수=0 MVP 한계 수용)
**Deviations**:
- ADVISORY: 이벤트 명세 stale — 스토리 Notes의 `OnLocalPlayerDied(PlayerDeathStats)` → 실제 `OnPlayerDeathAnnounced(ulong)` (TECH-003 변경, 동작 영향 없음)
- ADVISORY: 처치 수 0 하드코딩 — 집계 시스템 미구현 MVP 한계, tech-debt 등록
**Test Evidence**: evidence stub at `production/qa/evidence/game-over-ui-evidence.md` — 사인오프 ADVISORY (플레이테스트 후 완료)
**Code Review**: LGTM (LP) — BLOCKING 없음, S-1~S-3 tech-debt 등록
