# Tech Debt Register

- **2026-05-27** (AssassinNPCAI — GS-007): TR-GAME-009, TR-GAME-010이 `docs/architecture/tr-registry.yaml`에 미등록 — gameplay-systems 요구사항 backfill 필요 — tracked from `production/epics/epic-gameplay-systems/story-007-assassin-npc-ai.md`
- **2026-05-27** (AssassinNPCAI — GS-007): AC-5 LootManager 스텁 — 처치 보상 드롭 미구현 (`AssassinNPCAI.cs:276`), LootManager 구현 후 연동 필요 — tracked from `production/epics/epic-gameplay-systems/story-007-assassin-npc-ai.md`
- **2026-05-27** (AssassinNPCAI — GS-007): 테스트 파일 경로 불일치 — 스토리 기재(`tests/integration/gameplay/`) vs 실제 위치(`BeTheKing/Assets/Tests/Integration/Gameplay/`) — tracked from `production/epics/epic-gameplay-systems/story-007-assassin-npc-ai.md`
- **2026-05-25** (PrinceNPCAI — Story 008): TR-GAME-011이 `docs/architecture/tr-registry.yaml`에 미등록 — `tr-registry.yaml`에 backfill 필요 — tracked from `production/epics/epic-gameplay-systems/story-008-prince-npc-ai.md`
- **2026-05-25** (PrinceNPCAI — Story 008): ADR 미작성 — PrinceNPCAI 서버 권위 패턴 및 무적 플래그 설계를 ADR로 문서화 필요 — tracked from `production/epics/epic-gameplay-systems/story-008-prince-npc-ai.md`
- **2026-05-25** (PrinceNPCAI — Story 008): `gameObject.SetActive(true)` NGO 동기화 우려 — NPCManager(Story 003) 구현 시 `NetworkObject.NetworkShow/NetworkHide` 패턴으로 교체 검토 필요 — tracked from `production/epics/epic-gameplay-systems/story-008-prince-npc-ai.md`
- **2026-05-25** (CoronationTrigger — VE-001): TR-VICT-001, TR-VICT-002가 `docs/architecture/tr-registry.yaml`에 미등록 — victory-endgame 시스템 요구사항 backfill 필요 — tracked from `production/epics/epic-victory-endgame/story-001-coronation-trigger.md`
- **2026-05-25** (CoronationTrigger — VE-001): 테스트 파일 경로 불일치 — 스토리 Test Evidence(`tests/integration/victory/`) vs 실제 위치(`BeTheKing/Assets/Tests/Integration/Gameplay/`) — tracked from `production/epics/epic-victory-endgame/story-001-coronation-trigger.md`
- **2026-05-25** (CoronationTrigger — VE-001): AC-4 ClientRpc 미검증 — `NotifyAllClientsClientRpc` NGO 동작은 플레이테스트에서만 확인 가능 — tracked from `production/epics/epic-victory-endgame/story-001-coronation-trigger.md`
- **2026-05-25** (ThroneZoneManager & RoyalGaugeSystem — VE-002): TR-VICT-003, TR-VICT-004, TR-VICT-006 미등록 — `tr-registry.yaml`에 victory-endgame 요구사항 backfill 필요 — tracked from `production/epics/epic-victory-endgame/story-002-throne-gauge.md`
- **2026-05-25** (ThroneZoneManager & RoyalGaugeSystem — VE-002): Story Engine Notes "NetworkVariable<float>" 기술 vs 실제 구현 ClientRpc 방식 불일치 — 스토리 Engine Notes 업데이트 필요 — tracked from `production/epics/epic-victory-endgame/story-002-throne-gauge.md`
- **2026-05-27** (QA Sprint 3 — game-client-engineer): VE-002/VE-003 ClientRpc 이벤트 패턴 미비 — RoyalGaugeSystem에 `OnGaugeSyncedToClient` static event, VictoryManager에 `OnVictoryAnnounced` static event 추가 필요. UI-001/VE-004 착수 전 선행 필수 — tracked from `production/qa/qa-signoff-sprint-3-2026-05-27.md`
- **2026-05-27** (QA Sprint 3 — game-server-engineer): VictoryManager.cs:55 `_alivePlayers` 컬렉션 Host Migration 시 휘발 가능 — 멀티플레이 안정화 Sprint 전 NetworkVariable 패턴으로 교체 검토 필요 — tracked from `production/qa/qa-signoff-sprint-3-2026-05-27.md`

## Sprint 4 / 전체 코드 리뷰 (2026-05-28)

### Foundation Layer (ADVISORY — 수정 권장)
- **2026-05-28** (Foundation — GameNetworkManager): `_connectedClients` List → HashSet 전환 권장 (O(n) Contains 불필요) — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Foundation — GameStateManager): 후발 클라이언트 접속 시 `OnStateChanged` 초기 이벤트 미발행 — `OnNetworkSpawn`에서 초기 상태 발행 권장 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Foundation — SessionTimeManager): `float` deltaTime 누적 드리프트 (720초 범위 ±0.3~0.5s) — 중장기 `double` 누적 검토 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Foundation — HostMigrationController): `FastBufferWriter(64)` 하드코딩 버퍼 — 필드 추가 시 런타임 예외 위험, 상수 관리 또는 sizeof 기반 교체 권장 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Foundation — MigrationSnapshot): `Capture()`에 IsServer 가드 없음 — `Debug.Assert(NetworkManager.Singleton.IsServer)` 추가 권장 — tracked from code-review sprint-4-2026-05-28

### Sprint 8 예정 — Inventory Screen (story-006, 2026-05-31)

- **2026-05-31** (InventoryScreen — UI-006): `WeaponSystem.EquipWeaponServerRpc(weaponDataId)` 서버 직접 호출 시 `RequireOwnership=true` 충돌 — Host≠owner 케이스에서 RPC 드롭 발생. WeaponSystem에 서버 전용 `EquipWeaponOnServer(ulong clientId, int weaponDataId)` API 추가 후 `InventoryEquipComponent.cs:284` 교체 필요 — tracked from `production/epics/epic-ui-presentation/story-006-inventory-screen.md`
- **2026-05-31** (InventoryScreen — UI-006): AC-4/13 DEFERRED — 서버 인벤토리 소유 레코드 미구현으로 모든 장착 RejectedNotOwned 거부. 인벤토리 레코드 시스템 스토리 완료 후 `InventoryEquipComponent.OwnsCostume()/TryResolveWeapon()` 연동 필요 — tracked from `production/epics/epic-ui-presentation/story-006-inventory-screen.md`
- **2026-05-31** (InventoryScreen — UI-006): AC-5 DEFERRED — `CombatSystem.IsInCombat()` 미구현으로 서버 전투 차단 비활성. `InventoryEquipComponent.ResolveInCombat():return false` → CombatSystem 구현 후 연동 필요 — tracked from `production/epics/epic-ui-presentation/story-006-inventory-screen.md`
- **2026-05-31** (InventoryScreen — UI-006): AC-8 DEFERRED — `TraitTreeSystem.InvestPoint(clientId, direction)` API 부재. `InventoryEquipComponent.InvestTraitNodeServerRpc()`에서 포인트 차감만 발생하고 TraitTreeSystem 미연동. API 추가 후 연동 필요 — tracked from `production/epics/epic-ui-presentation/story-006-inventory-screen.md`
- **2026-05-31** (InventoryScreen — UI-006): `Input.GetKeyDown` Legacy Input — Update()에서 레거시 Input Manager 사용. New Input System InputAction으로 전환 필요 — tracked from `production/epics/epic-ui-presentation/story-006-inventory-screen.md`

### Core Services Layer (ADVISORY)
- **2026-05-28** (Core Services — PlayerManager): IsTarget 배정 로직 (`identityList.Count == 0` = 첫 번째만 true) — GDD 인텐트 확인 필요: 모든 플레이어가 왕족이면 `true` 고정, 1인 타겟이면 랜덤 배정으로 교체 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Core Services — LootManager): `_activeDropPositions` 세션 간 미정리 — 픽업/세션 종료 시 Clear 필요 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Core Services — MapManager): DontDestroyOnLoad 없음 — 씬 전환 시 싱글턴 손실 가능, 씬 단위 오브젝트로 의도됐다면 주석 명시 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Core Services — LootManager): 250f 맵 크기 하드코딩 — LootConfig.WorldMapSize 이관 필요 — tracked from code-review sprint-4-2026-05-28

### Gameplay Systems (ADVISORY)
- **2026-05-28** (Gameplay — RoyalGaugeSystem): 매 프레임 SyncGaugeClientRpc 발행 (4명 동시 = 초당 240 RPC) — 0.1초 인터벌 throttle 권장 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Gameplay — PrinceNPCAI): FindNearestPlayer()에서 Physics.OverlapSphere 매 프레임 호출 — NonAlloc + 고정 간격(0.2s) 갱신 권장 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Gameplay — SuspicionSystem): NotifySuspicionClientRpc 전체 브로드캐스트 — ClientRpcParams로 특정 클라이언트만 전송하면 bandwidth 효율 개선 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Gameplay — JobInteractionSystem): 실패 위치 Vector3.zero 전달 — 상호작용 오브젝트 월드 좌표로 교체 권장 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Gameplay — AssassinNPCAI): UpdateAttack() 실제 데미지 미구현 (MVP TODO) — 전투 스프린트에서 처리 필요 — tracked from code-review sprint-4-2026-05-28
- **2026-05-28** (Gameplay — CurrencySystem): Award() 음수 amount 검증 없음 — `if (amount <= 0) return;` 가드 추가 권장 — tracked from code-review sprint-4-2026-05-28

### VE-004 RoyalGaugeVisibility (ADVISORY — 2026-05-29)
- **2026-05-29** (VE-004 — RoyalGaugeUI): TR-VICT-008이 `docs/architecture/tr-registry.yaml`에 미등록 — victory-endgame 요구사항 backfill 필요 — tracked from `production/epics/epic-victory-endgame/story-004-royal-gauge-visibility.md`
- **2026-05-29** (VE-004 — RoyalGaugeUI): 색상 임계값(60f/96f) 및 색상 코드(#4CAF50/#FFC107/#F44336) GDD 출처 없음 — `design/gdd/04-victory-endgame.md`에 색상 스펙 섹션 추가 또는 ScriptableObject 이관 필요 — tracked from `production/epics/epic-victory-endgame/story-004-royal-gauge-visibility.md`
- **2026-05-29** (VE-004 — RoyalGaugeUI/RoyalGaugeSystem): TC-VE004-7 겹침 방지(수직 오프셋) 미구현 — 이 컴포넌트 범위 초과, 별도 `GaugeOverlayManager` 스토리로 분리 필요 — tracked from `production/epics/epic-victory-endgame/story-004-royal-gauge-visibility.md`
- **2026-05-29** (VE-004 — 플레이테스트): QA evidence 사인오프 미완 — 플레이테스트 세션 후 TC-VE004-1~6 스크린샷 수집 + 리드 사인오프 필요 — tracked from `production/qa/evidence/royal-gauge-visibility-evidence.md`

### UI-003 RoyalGaugeUI Polish (ADVISORY — 2026-05-30)
- **2026-05-30** (UI-003 — RoyalGaugeUI): `_gaugeSlider` + `_arcImage` 동시 Inspector 연결 시 fillAmount 중복 업데이트 — 후속 스프린트에서 `_gaugeSlider` deprecated 처리 또는 `_arcImage` 전용으로 통합 검토 — tracked from `production/epics/epic-ui-presentation/story-003-royal-gauge-ui-polish.md`
- **2026-05-30** (UI-003 — QA): RoyalGaugeUI Polish evidence 사인오프 미완 — 플레이테스트 후 TC-UI003-1~5 스크린샷 + 리드 사인오프 — tracked from `production/qa/evidence/royal-gauge-ui-polish-evidence.md`

### UI-002 InteractionUI (ADVISORY — 2026-05-30)
- **2026-05-30** (UI-002 — InteractionUI): AC-4 홀드 게이지 "캐릭터 위에" 배치 미검증 — InGame 씬에서 World Space Canvas 위치 설정 확인 필요 (PLAY-001 플레이테스트 시 확인) — tracked from `production/epics/epic-ui-presentation/story-002-interaction-ui.md`
- **2026-05-30** (UI-002 — InteractionUI): zoneEnd 파라미터 미사용 — 성공 구간 폭 시각화 미구현 (현재 주석으로 reserved 표시) — tracked from `production/epics/epic-ui-presentation/story-002-interaction-ui.md`
- **2026-05-30** (UI-002 — QA): InteractionUI evidence 사인오프 미완 — 플레이테스트 후 TC-UI002-1~5 스크린샷 + 리드 사인오프 — tracked from `production/qa/evidence/interaction-ui-evidence.md`

### UI-005 GameOverUI (ADVISORY — 2026-05-30)
- **2026-05-30** (UI-005 — GameOverUI): 처치 수 하드코딩 0 — 집계 시스템(KillTracker) 구현 후 `PlayerManager.OnPlayerDeathAnnounced` 기반 카운터 연동 필요 — tracked from `production/epics/epic-ui-presentation/story-005-game-over-ui.md`
- **2026-05-30** (UI-005 — GameOverUI): `Start()` 초기화 → `Awake()`로 이동 — `OnEnable`보다 앞서 실행 보장 필요 — tracked from `production/epics/epic-ui-presentation/story-005-game-over-ui.md`
- **2026-05-30** (UI-005 — GameOverUI): 사망/승리 화면 중복 호출 가드 미구현 — `_screenShown` 플래그 추가로 재발화 시 이중 패널 활성화 방지 권장 — tracked from `production/epics/epic-ui-presentation/story-005-game-over-ui.md`
- **2026-05-30** (UI-005 — GameOverUI): 씬 이름 "Lobby" 하드코딩 — `[SerializeField] private string _lobbySceneName` 또는 GameConfig ScriptableObject 이관 필요 — tracked from `production/epics/epic-ui-presentation/story-005-game-over-ui.md`
- **2026-05-30** (UI-005 — QA): GameOverUI evidence 사인오프 미완 — 플레이테스트 세션 후 AC-1~5 스크린샷 수집 + 리드 사인오프 필요 — tracked from `production/qa/evidence/game-over-ui-evidence.md`

### UI-004 DayNightUI (ADVISORY — 2026-05-30)
- **2026-05-30** (UI-004 — DayNightUI): `_bannerDuration` 하드코딩 5f — `[SerializeField] private float _bannerDuration = 5f`로 추출 후 `HideBannerAfter(_bannerDuration)` 교체 권장 — tracked from `production/epics/epic-ui-presentation/story-004-day-night-ui.md`
- **2026-05-30** (UI-004 — DayNightUI): 대관식 배너 코루틴 중복 실행 가능 — `_activeFade` 패턴과 동일하게 `_activeBanner` 핸들 보관 + OnDisable 정리 추가 필요 — tracked from `production/epics/epic-ui-presentation/story-004-day-night-ui.md`
- **2026-05-30** (UI-004 — QA): DayNightUI evidence 사인오프 미완 — 플레이테스트 세션 후 TC-UI004-1~4 스크린샷 수집 + 리드 사인오프 필요 — tracked from `production/qa/evidence/day-night-ui-evidence.md`

### UI-001 HUDManager (ADVISORY — 2026-05-29)
- **2026-05-29** (UI-001 — HUDManager): TR-UI-001이 `docs/architecture/tr-registry.yaml`에 미등록 — ui-presentation 요구사항 backfill 필요 — tracked from `production/epics/epic-ui-presentation/story-001-hud-manager.md`
- **2026-05-29** (UI-001 — HUDManager): 스토리 Implementation Notes API명 stale — `OnStaminaChanged` → `OnCurrentChanged`, `OnSurvivorCountChanged` → `AliveCount.OnValueChanged` 로 업데이트 필요 — tracked from `production/epics/epic-ui-presentation/story-001-hud-manager.md`
- **2026-05-29** (UI-001 — QA): HUD evidence 사인오프 미완 — 플레이테스트 세션 후 TC-UI001-1~5 수동 실행 + 스크린샷 + 리드 사인오프 필요 — tracked from `production/qa/evidence/hud-manager-evidence.md`
- **2026-05-29** (UI-001 — HUDManager): JobId=0 MVP 스텁 — 실제 직업 시스템 구현 시 PlayerManager에 own-job target-limited ClientRpc 추가 후 JobIconRegistry 연동 필요 — tracked from `production/epics/epic-ui-presentation/story-001-hud-manager.md`
