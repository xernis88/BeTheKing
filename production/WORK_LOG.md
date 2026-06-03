# BeTheKing 작업 히스토리 & 진행 목록

> 최초 작성: 2026-06-03
> 목적: 수행한 작업 기록 + 남은 작업 우선순위 추적
> 업데이트: 작업 완료 시 즉시 상태 변경

---

## 진행 규칙
- `✅ Done` — 완료 (날짜 기록)
- `🔄 In Progress` — 진행 중
- `⬜ Todo` — 대기
- `⛔ Blocked` — 선행 작업 필요
- `❓ Needs Decision` — 기획 결정 필요

---

## Phase A — 씬/프리팹 연결 (코드 불필요, 에디터 작업)

> 목표: InGame 진입 시 즉시 터지는 씬 레벨 결함 해소

| # | 작업 | 상태 | 비고 |
|---|------|------|------|
| A-01 | PlayerManager._playerPrefab → PlayerObject.prefab 연결 | ⬜ Todo | `_DevScene.unity:843` fileID:0 |
| A-02 | ThroneZoneManager — 씬에 GameObject 추가 + Inspector 연결 | ⬜ Todo | 씬에 없음 |
| A-03 | RoyalGaugeSystem — 씬에 GameObject 추가 + 참조 연결 | ⬜ Todo | 씬에 없음 |
| A-04 | VictoryManager — 씬에 GameObject 추가 + 참조 연결 | ⬜ Todo | 씬에 없음 |
| A-05 | DisguiseSystem — 씬에 GameObject 추가 + 참조 연결 | ⬜ Todo | 씬에 없음. 이전 커밋에서 회귀 의심 |
| A-06 | LootManager — 씬에 GameObject 추가 | ⬜ Todo | 씬에 없음 |
| A-07 | NPCManager._zoneBounds 4구역 설정 | ⬜ Todo | 현재 [] → 원점 폴백 |
| A-08 | PrinceNpc.prefab._throneZone 연결 | ⬜ Todo | fileID:0 → Day3 대관식 NRE |
| A-09 | NavMesh 재베이크 — Surface 범위 확대 (10 → 300 유닛) | ⬜ Todo | 현재 10유닛 vs 스폰 237유닛 |
| A-10 | NavMeshBakeHelper 미추적 파일 확인 및 처리 | ⬜ Todo | git status에 미추적 상태 |

---

## Phase B — 플레이어 기본 제어 (코드 작성)

> 목표: WASD로 캐릭터 이동 + 멀티에서 이동 보임 → Phase B 달성

| # | 작업 | 상태 | 비고 |
|---|------|------|------|
| B-01 | PlayerObject.prefab 재구성 | ⬜ Todo | CharacterController + StaminaSystem + WeaponSystem 추가. RoyalGaugeUI는 자식으로 |
| B-02 | NetworkTransform(Server Authority) → PlayerObject.prefab 추가 | ⬜ Todo | 멀티 이동 동기화 필수 |
| B-03 | NetworkTransform(Server Authority) → NPC 3종 프리팹 추가 | ⬜ Todo | CivilianNpc / AssassinNpc / PrinceNpc |
| B-04 | PlayerController NetworkBehaviour 신설 | ⬜ Todo | WASD 입력 → ServerRpc 이동. game-server-engineer 설계 필수 |
| B-05 | 카메라 컨트롤러 — 로컬 플레이어 추적 | ⬜ Todo | 탑다운/3인칭 — 기획 확인 필요 |
| B-06 | Phase B 에이전트 자가 검증 | ⬜ Todo | 빌드→InGame→WASD 이동→멀티 화면 확인 |

---

## Phase C — 전투 및 게임 루프 완성 (기획 결정 필요)

> 목표: 전투 가능 → 사망 → 승리/패배 전체 루프 완성

| # | 작업 | 상태 | 비고 |
|---|------|------|------|
| C-00 | **[기획 결정]** 데미지 모델: HP 사망 vs 스태미나 다운+처형 | ❓ Needs Decision | 이 결정 전 C-01 진행 불가 |
| C-01 | CombatSystem / HealthSystem 신설 | ⛔ Blocked (C-00) | 서버 권위 단일 데미지 경로 |
| C-02 | AssassinNPCAI.UpdateAttack 구현 연결 | ⛔ Blocked (C-01) | 현재 빈 메서드 |
| C-03 | HandlePlayerDeath 호출 체인 연결 | ⛔ Blocked (C-01) | 현재 호출자 0건 |
| C-04 | ThroneZone stub → 실제 구현 (VE-002) | ⬜ Todo | OpenFully() = Debug.Log만 |
| C-05 | 정식 매치 시작 흐름 (LobbyManager) | ⬜ Todo | 현재 DevNetworkHUD 버튼에만 의존 |

---

## 완료된 작업 히스토리

| 날짜 | 작업 | 커밋 |
|------|------|------|
| 2026-05-31 | POLISH-001: NPC 프리팹 3종 + CivilianNPCAI 배회 | 이전 |
| 2026-05-31 | POLISH-002: DisguiseSystem MVP (직업별 색상 스왑) | 이전 |
| 2026-05-31 | PROF-001: Profiler 베이스라인 캡처 | 이전 |
| 2026-05-31 | PLAY-002: 다인+NPC 군중 플레이테스트 (스폰 검증) | 이전 |
| 2026-06-03 | NGO 2.11.2 + Unity 6000.4.9f1 RPC 마이그레이션 | 5770238 |
| 2026-06-03 | GATE-002: Production→Polish 게이트 PASS | — |
| 2026-06-03 | DEBT-001: RoyalGaugeSystem RPC throttle (0.1s) + B1 victory sync fix | 0706af4 |
| 2026-06-03 | DEBT-002: GameOverUI _screenShown 가드 + _lobbySceneName SerializeField | 0706af4 |
| 2026-06-03 | UX-002: interaction-patterns.md (홀드/스킬체크/왕좌점령) | 0706af4 |
| 2026-06-03 | Fix ROOT-001: DevNetworkHUD Start Game 버튼 추가 | 499d43b 이전 |
| 2026-06-03 | Fix ROOT-002: EditorBuildSettings _DevScene index 0 승격 | 499d43b 이전 |
| 2026-06-03 | QA_PROTOCOL.md 수립 (Phase A/B/C 플레이어빌리티 게이트) | 499d43b |

---

## 현재 상태 요약 (2026-06-03)

- **플레이어빌리티 단계**: Phase A (플레이 불가)
- **테스트**: 244/244 PASS
- **다음 목표**: Phase A 씬 연결 작업 → Phase B 플레이어 이동

**Phase B 진입 체크리스트** (에이전트 자가 검증):
- [ ] 빌드 기동 → DevNetworkHUD Host Start → Start Game → InGame
- [ ] PlayerObject 스폰 확인 (콘솔 에러 없음)
- [ ] WASD 입력 → 캐릭터 이동
- [ ] Editor + 빌드 멀티 인스턴스에서 상대방 이동이 화면에 보임

---

## 알려진 기술 부채 (Tech Debt)

| ID | 내용 | 우선순위 |
|----|------|---------|
| DEBT-W3 | RoyalGaugeSystem 게이지 상태 NetworkVariable 미지원 → Host Migration 시 리셋 | Medium |
| DEBT-003 | 구 RPC API 22건 잔존 (NGO 3.x 전 마이그레이션 필요) | Low |
| DEBT-004 | InventoryScreen 입력: 레거시 Input.GetKeyDown → New Input System 이관 필요 | Low |
| DEBT-005 | AssassinNPCAI.UpdateIdle 배회 미구현 (제자리 대기) | Medium |
| DEBT-006 | NPCManager._zoneBounds 4구역 좌표 미설정 | Medium (A-07) |
| DEBT-007 | NavMesh 베이크 영역 10유닛 (스폰 범위 237유닛) | High (A-09) |
