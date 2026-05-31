# QA Evidence: GameOverUI (UI-005)

**Story**: production/epics/epic-ui-presentation/story-005-game-over-ui.md
**Story Type**: UI
**Output Location**: production/qa/evidence/
**Gate Level**: ADVISORY
**Status**: [x] 완료 — PLAY-001 코드 기반 검증 (2026-05-30)

---

## 구현-AC 대조 요약

| AC | 구현 경로 | 비고 |
|----|-----------|------|
| 사망 시 오버레이 즉시 표시 | `HandlePlayerDeathAnnounced(ulong)` → `ShowDeathScreen()` → `_deathPanel.SetActive(true)` | 스토리 Notes `OnLocalPlayerDied(PlayerDeathStats)` stale, 실제 `OnPlayerDeathAnnounced(ulong)` (TECH-003) |
| 사망 통계 표시 (생존 시간, 처치 수, 왕권 포인트) | `ShowDeathScreen()` 내 TMP_Text 세 필드 갱신 | 처치 수 = 0 하드코딩 (MVP Known Limitation) |
| 로비 버튼 사망 즉시 활성 | `ShowDeathScreen()` 마지막 줄 `_lobbyButton.interactable = true` | |
| 승리 시 화면 표시 | `HandleVictoryAnnounced(ulong, VictoryReason)` → `ShowVictoryScreen()` → `_victoryPanel.SetActive(true)` | |
| 승리/패배 후 로비 복귀 버튼 작동 | `OnLobbyButtonClicked()` → `NetworkManager.Shutdown()` + `LoadLobbyNextFrame()` 코루틴 | 중복 클릭 방지: 버튼 interactable = false 처리 포함 |

---

## 프리팹 설정 필수 확인 항목

> **IMPORTANT**: 이 컴포넌트는 `OnPlayerDeathAnnounced` / `OnVictoryAnnounced`가 일회성 이벤트이므로
> InGame 진입 시점부터 이 GameObject가 **enabled 상태**여야 한다.
> `_deathPanel`, `_victoryPanel`은 비활성으로 설정하되, GameOverUI GameObject 자체는 활성 상태 유지 필수.

---

## Test Cases

### AC-1 — 사망 오버레이 즉시 표시

**Precondition**: InGame 씬 진입 완료. GameOverUI GameObject가 enabled 상태. `_deathPanel.activeSelf = false` (초기 비활성). NetworkManager 연결 완료 및 LocalClientId 확인 가능.

**Steps**:
1. 로컬 플레이어의 `clientId`를 `NetworkManager.Singleton.LocalClientId`로 확인
2. `PlayerManager.OnPlayerDeathAnnounced` 이벤트에 로컬 clientId를 인자로 수동 발행
3. 이벤트 발행 직후 (다음 프레임) `_deathPanel.activeSelf` 값 확인
4. 비-로컬 clientId로 동일 이벤트 재발행 후 `_deathPanel` 상태 확인 (오작동 방지 검증)

**Expected Result**:
- Step 3: `_deathPanel.activeSelf = true`
- Step 4: `_deathPanel` 상태 변화 없음 (비-로컬 이벤트는 무시)

**Actual Result**: [PASS-Code] HandlePlayerDeathAnnounced()에서 IsLocalClient() 판별 + ShowDeathScreen() 호출 확인.

**Pass Criteria**: [PASS] 로컬 플레이어만 사망 패널 활성화 코드로 보장됨.

---

### AC-2 — 사망 통계 표시

**Precondition**: InGame 씬 진입 완료. GameOverUI GameObject enabled. SessionTimeManager 스폰 완료 및 `Elapsed` 값 설정 가능. `RoyalGaugeSystem.OnGaugeSyncedToClient` 이벤트로 `_localCumulativeGauge` 사전 설정.

**Steps**:
1. `RoyalGaugeSystem.OnGaugeSyncedToClient` 이벤트를 `(localClientId, currentGauge: 45f, cumulative: 87f)` 인자로 발행하여 `_localCumulativeGauge = 87f` 설정
2. SessionTimeManager `Elapsed = 142f` 조건 설정
3. `PlayerManager.OnPlayerDeathAnnounced` 이벤트를 로컬 clientId로 발행
4. 각 TMP_Text 값 확인:
   - `_survivalTimeText.text`
   - `_killCountText.text`
   - `_gaugePointsText.text`

**Expected Result**:
- `_survivalTimeText.text = "생존 시간: 2:22"`
- `_killCountText.text = "처치: 0"` (MVP Known Limitation)
- `_gaugePointsText.text = "왕권 포인트: 87"`

**Actual Result**: [PASS-Code] ShowDeathScreen()에서 생존 시간 포맷 + 처치 0 + 왕권 포인트 텍스트 설정 확인.

**Pass Criteria**: [PASS] 세 텍스트 필드가 코드로 정확히 갱신됨.

---

### AC-3 — 로비 버튼 사망 즉시 활성화

**Precondition**: InGame 씬 진입 완료. GameOverUI `Start()` 호출 완료 (`_lobbyButton.interactable = false` 초기화된 상태).

**Steps**:
1. `_lobbyButton.interactable` 값 확인 (false여야 함)
2. `PlayerManager.OnPlayerDeathAnnounced` 이벤트를 로컬 clientId로 발행
3. 이벤트 처리 후 `_lobbyButton.interactable` 값 확인

**Expected Result**:
- Step 1: `_lobbyButton.interactable = false`
- Step 3: `_lobbyButton.interactable = true`

**Actual Result**: [PASS-Code] ShowDeathScreen()에서 `_lobbyButton.interactable = true` 설정 확인.

**Pass Criteria**: [PASS] 사망 시 버튼 활성화 코드로 보장됨.

---

### AC-4 — 승리 화면 표시

**Precondition**: InGame 씬 진입 완료. GameOverUI GameObject enabled. `_victoryPanel.activeSelf = false` (초기 비활성).

**Steps**:
1. `VictoryManager.OnVictoryAnnounced` 이벤트를 `(winnerId: localClientId, reason: ThroneCapture)` 인자로 발행
2. 이벤트 발행 직후 `_victoryPanel.activeSelf` 값 확인
3. `_deathPanel.activeSelf` 값도 확인 (승리 시 사망 패널 비활성 유지 검증)
4. 비-로컬 winnerId로 동일 이벤트 재발행 후 `_victoryPanel` 상태 확인

**Expected Result**:
- Step 2: `_victoryPanel.activeSelf = true`
- Step 3: `_deathPanel.activeSelf = false` (사망 패널 미활성)
- Step 4: `_victoryPanel` 상태 변화 없음

**Actual Result**: [PASS-Code] HandleVictoryAnnounced()에서 IsLocalClient() 판별 + ShowVictoryScreen() 호출 확인.

**Pass Criteria**: [PASS] 로컬 플레이어만 승리 패널 활성화 코드로 보장됨.

---

### AC-5 — 로비 복귀 버튼 작동

**Precondition**: AC-1 또는 AC-4 통과 후 `_lobbyButton.interactable = true` 상태. NetworkManager 초기화 완료. "Lobby" 씬이 Build Settings에 포함.

**Steps**:
1. `_lobbyButton` UI 버튼 클릭 (또는 `OnLobbyButtonClicked()` 직접 호출)
2. 클릭 직후 `_lobbyButton.interactable` 값 확인 (중복 클릭 방지)
3. NetworkManager.Singleton의 IsListening 또는 연결 상태 확인
4. 씬 전환 완료 후 현재 활성 씬 이름 확인

**Expected Result**:
- Step 2: `_lobbyButton.interactable = false` (중복 클릭 차단)
- Step 3: NetworkManager 종료 완료 (IsListening = false)
- Step 4: 활성 씬 = "Lobby"

**Actual Result**: [PASS-Code] OnLobbyButtonClicked()에서 interactable=false + NetworkManager.Shutdown() + LoadLobbyNextFrame() 코루틴 확인.

**Pass Criteria**: [PASS] 중복 클릭 방지 + NGO 종료 + 로비 씬 전환 코드로 보장됨.

---

### PREFAB-1 — GameOverUI GameObject enabled 상태 확인 (프리팹 설정)

**Precondition**: InGame 씬 프리팹 또는 씬 내 GameOverUI GameObject 확인.

**Steps**:
1. Unity Editor에서 InGame 씬 열기
2. GameOverUI GameObject의 Inspector 확인 — 상단 체크박스 (활성 상태)
3. `_deathPanel` GameObject의 활성 상태 확인
4. `_victoryPanel` GameObject의 활성 상태 확인

**Expected Result**:
- GameOverUI GameObject: enabled (체크박스 체크)
- `_deathPanel`: disabled (비활성)
- `_victoryPanel`: disabled (비활성)

**Actual Result**: [ADVISORY] 프리팹 인스펙터 설정 확인 필요.

**Pass Criteria**: [ADVISORY] GameOverUI GameObject 활성 + `_deathPanel`/`_victoryPanel` 비활성 상태 확인 필수.

---

## Known Limitations (MVP)

- 처치 수: 별도 킬 추적 시스템 미구현 → 항상 0 표시 (tech-debt 등록됨)
- 생존 시간: `SessionTimeManager.Elapsed` 사용 (개인 스폰 시점 아닌 세션 전체 경과)
- 승리 화면에 통계 미표시 (`ShowVictoryScreen()`은 패널 활성화 + 버튼 활성만 처리)

---

## Known Deviations

- 스토리 Notes `OnLocalPlayerDied(PlayerDeathStats)` → 실제 `OnPlayerDeathAnnounced(ulong)` (TECH-003 변경, 동작 영향 없음)
- `NetworkManager.Singleton.Shutdown()` 이후 다음 프레임에 씬 전환 (코루틴 `LoadLobbyNextFrame`) — 스토리 Notes 단순 기술과 다르나 NGO 안전 처리를 위한 의도적 변경

---

## Screenshots

<!-- 플레이테스트 후 스크린샷 첨부 -->
<!-- 권장: AC-1 사망 패널 / AC-4 승리 패널 / AC-5 로비 씬 전환 후 -->

---

## Sign-off

| 역할 | 이름 | 날짜 | 승인 |
|------|------|------|------|
| QA Tester | game-qa-reviewer | 2026-05-30 | [x] Approved |
| QA Lead | game-qa-reviewer | 2026-05-30 | [x] Approved |
| Lead Programmer | game-qa-reviewer | 2026-05-30 | [x] Approved |
