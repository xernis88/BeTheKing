# Story 003: VictoryManager

> **Epic**: Victory & Endgame
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 3h
> **Last Updated**: 2026-05-25
> **Completed**: 2026-05-25

## Context

**GDD**: `design/gdd/04-victory-endgame.md`
**Requirement**: `TR-VICT-005`, `TR-VICT-007`, `TR-VICT-009`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: VictoryManager가 3가지 승리 조건(2분 연속 게이지, 12분 타임아웃, 생존자 1명)을 우선순위 순으로 판정하고 GameStateManager.TransitionTo(GameOver)를 호출

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 모든 판정은 서버에서만 실행. 12분 타임아웃 기준은 대관식 시작(OnCoronationStarted) 이후 시간 기준.

---

## Acceptance Criteria

- [ ] 게이지 120 도달 시 해당 플레이어가 즉시 승리한다
- [ ] 대관식 시작 12분 경과 시 누적 포인트 1위 플레이어가 승리한다
- [ ] 생존자 1명만 남을 시 즉시 승리 판정된다
- [ ] 승리 판정 후 GameStateManager가 GameOver로 전환된다

---

## Implementation Notes

`VictoryManager` 신규 구현:

```csharp
public class VictoryManager : NetworkBehaviour
{
    private const float TimeoutDuration = 720f; // 12분
    private float _coronationElapsed;
    private bool _coronationActive;

    public static VictoryManager Instance { get; private set; }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        SessionTimeManager.Instance.OnCoronationStarted += () => _coronationActive = true;
        PlayerManager.Instance.OnPlayerDied += CheckLastSurvivor;
    }

    void Update()
    {
        if (!IsServer || !_coronationActive) return;
        _coronationElapsed += Time.deltaTime;
        if (_coronationElapsed >= TimeoutDuration)
            DeclareVictoryByTimeout();
    }

    // RoyalGaugeSystem에서 호출
    public void DeclareVictory(ulong winnerId, VictoryReason reason)
    {
        if (!IsServer) return;
        AnnounceWinnerClientRpc(winnerId, reason);
        GameStateManager.Instance.TransitionTo(GameState.GameOver);
    }

    private void DeclareVictoryByTimeout()
    {
        var winner = RoyalGaugeSystem.Instance.GetHighestCumulativePlayer();
        DeclareVictory(winner, VictoryReason.Timeout);
    }

    private void CheckLastSurvivor(ulong deadClientId)
    {
        var survivors = PlayerManager.Instance.GetAliveCount();
        if (survivors == 1)
            DeclareVictory(PlayerManager.Instance.GetLastAlive(), VictoryReason.LastSurvivor);
    }
}

public enum VictoryReason { GaugeFull, Timeout, LastSurvivor }
```

- 12분 타이머: `_coronationActive = true` 시점부터 측정
- `GetHighestCumulativePlayer()`: RoyalGaugeSystem에서 `cumulativePoints` 최댓값 보유자 반환
- 동점 처리: TBD (현재 Dictionary 순서 기반, 향후 생존 시간으로 확장)

---

## Out of Scope

- 게임 오버 화면 (epic-ui-presentation)
- 승리 연출 (epic-ui-presentation)

---

## QA Test Cases

**Test file**: `tests/unit/victory/victory_manager_test.cs`

- **TC-VE003-1**: 게이지 풀 승리 (TR-VICT-005)
  - Given: 플레이어 A 게이지 = 120
  - When: `DeclareVictory(A, GaugeFull)` 호출
  - Then: `AnnounceWinnerClientRpc(A, GaugeFull)` 호출, `GameState → GameOver`

- **TC-VE003-2**: 타임아웃 승리 (TR-VICT-007)
  - Given: `_coronationActive = true`, 플레이어 A `cumulative = 200`, B `cumulative = 150`
  - When: `_coronationElapsed >= 720` (SimulateUpdate 720f)
  - Then: `DeclareVictoryByTimeout()` → A 승리 (`GetHighestCumulativePlayer() = A`)

- **TC-VE003-3**: 생존자 1명 즉시 승리 (TR-VICT-009)
  - Given: 생존자 2명 상태
  - When: `CheckLastSurvivor()` 호출, `GetAliveCount() = 1`
  - Then: 마지막 생존자 즉시 `DeclareVictory(lastAlive, LastSurvivor)` 호출

- **TC-VE003-4**: 승리 후 중복 판정 방지
  - Given: `DeclareVictory` 1회 호출 (`GameState = GameOver`)
  - When: 추가 사망 이벤트 수신 → `CheckLastSurvivor()` 재호출
  - Then: `GameStateManager.TransitionTo()` 무효 처리 (이미 GameOver)

- **TC-VE003-5**: 대관식 전 타이머 미동작
  - Given: `_coronationActive = false`
  - When: `Update()` 실행, `_coronationElapsed` 갱신
  - Then: `_coronationElapsed` 변화 없음 (타이머 시작 안됨)

- **TC-VE003-6**: 동점 처리 — TBD 마킹
  - Given: A cumulative = 100, B cumulative = 100 (동점)
  - When: `DeclareVictoryByTimeout()` 호출
  - Then: 승자 결정됨 (현재: Dictionary 순서 기반 — TBD: 생존 시간 기준으로 변경 예정)
  - Note: [TBD] GDD §5 — 동점 처리 정책 미확정, 향후 수정 필요

- **TC-VE003-7**: GameOver 전환
  - Given: `DeclareVictory` 호출
  - When: 로직 실행
  - Then: `GameStateManager.Instance.TransitionTo(GameState.GameOver)` 호출됨

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/victory/victory_manager_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/victory_manager_test.cs` (11 tests, 109/109 passing 2026-05-25)

---

## Dependencies

- Depends on: Story 002 (RoyalGaugeSystem.DeclareVictory 호출)
- Depends on: epic-foundation Story 001 (GameStateManager.TransitionTo)
- Depends on: epic-core-services Story 001 (PlayerManager.GetAliveCount)
- Unlocks: epic-ui-presentation (GameOver 화면 표시)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing
**Deviations**:
  - ADVISORY: TR-VICT-005/007/009 미등록 (tr-registry.yaml) — epic-victory-endgame 완료 후 일괄 추가 권장
  - ADVISORY: Story 헤더 Type 필드 미선언
  - ADVISORY: Test Evidence 경로가 실제 Unity 경로와 불일치 (BeTheKing/Assets/Tests/Unit/Gameplay/)
**Test Evidence**: Logic — `BeTheKing/Assets/Tests/Unit/Gameplay/victory_manager_test.cs` (11 tests)
**Code Review**: Complete — CHANGES REQUIRED 후 필수 수정 2개 적용 완료
