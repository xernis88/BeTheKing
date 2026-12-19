# GAME_QA_Checklist — BeTheKing

재발 패턴·함정·시스템별 주의사항 누적 문서. 리뷰 전 해당 시스템 섹션 먼저 확인.
형식: **[System/Category]** — [Pattern/Trap] — [How to detect] — [First seen in story]

---

## Game Loop / State Flow

- **[GameStateManager]** — `Lobby→Loading→InGame` 전환을 트리거하는 프로덕션 코드 경로가 없음. `TransitionTo`의 InGame 방향 호출자가 어디에도 존재하지 않으면 플레이어 스폰(`PlayerManager.HandleStateChanged`)이 영원히 트리거되지 않는다. — `grep -rn "TransitionTo(GameState.Loading\|TransitionTo(GameState.InGame)"` 결과가 0건이면 게임 진입 불가 — First seen: PLAY-003 준비 (2026-06-03)
- **[Playtest Harness]** — 이전 플레이테스트가 MCP `execute_code`로 상태 전환을 직접 주입한 경우, "플레이 가능"이 아니라 "엔진 외부 주입으로만 검증됨"이다. exe 단독 실행 가능 여부와 혼동 금지. — playtest evidence에 "execute_code", "TransitionTo 직접 호출" 언급이 있으면 사용자 진입점 미검증 — First seen: PLAY-002 / PLAY-003

## Scene Management

- **[GameOverUI]** — `_lobbySceneName` 기본값 "Lobby"이지만 Build Settings에 Lobby 씬이 없음(`SampleScene`, `_DevScene`만 등록). 로비 복귀 버튼 클릭 시 `SceneManager.LoadScene` 예외 → 루프 미완성. — Build Settings 씬 목록과 코드의 씬 이름 문자열 대조 — First seen: PLAY-003 준비 (2026-06-03)
- **[Build Config]** — 빌드 씬이 `_DevScene`(Dev 전용)로 지정됨. Dev HUD/AutoConnect가 프로덕션 빌드에 포함됨. — `EditorBuildSettings.asset` path 항목에 `_DevScene` 또는 `Dev/` 스크립트 포함 여부 확인 — First seen: PLAY-003 준비 (2026-06-03)

## Networking / Connection

- **[NetworkAutoConnect]** — exe 실행 즉시 `StartClient()` 자동 호출. Host가 먼저 떠 있지 않으면 연결 실패. 빌드 단독으로는 Host가 될 수 없음 — 2-instance 테스트에서 Editor가 항상 Host여야 한다는 암묵 전제. — `Application.isEditor` 가드 + StartClient 자동 호출 패턴 — First seen: PLAY-002
- **[PlayerManager.SpawnAllPlayers]** — Host clientId 누락 방지를 위해 `NetworkManager.Singleton.ConnectedClientsIds` 직접 순회(GameNetworkManager 래퍼 우회). 래퍼 사용 시 Host 미스폰(ROOT-006). — 스폰 루프가 커스텀 래퍼 목록을 쓰면 의심 — First seen: PLAY-002 RUN4

## Identity Hiding (신원 은폐)

- **[PlayerManager._identityList]** — `NetworkList` ReadPermission=Owner(서버). 클라이언트는 정체 데이터 미수신 — 신원 은폐 invariant 충족. 이 권한이 Everyone으로 바뀌면 즉시 BLOCKING. — NetworkList/NetworkVariable 권한이 Owner/Server인지 확인 — First seen: PLAY-003 리뷰 (2026-06-03)
