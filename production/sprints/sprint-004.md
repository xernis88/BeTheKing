# Sprint 4 — 2026-05-28 ~ 2026-06-07

## Sprint Goal
static event 기반 정비 + UI 피드백 루프 구현 — 플레이어가 화면에서 게임 상태를 볼 수 있는 수직 빌드 완성

## Capacity
- Total days: 10 (2026-05-28 ~ 2026-06-07, 주말 제외 7일 기준)
- Buffer (20%): 1.5일 예비
- Available: ~5.5일 실가용
- ※ 기간 재조정 반영: Sprint 3 Must Have를 2~3일 만에 완료한 실제 속도 기준, 1주 스프린트로 단축

---

## Tasks

### Must Have (Critical Path)

| ID | Task | Est. | Dependencies | Acceptance Criteria |
|----|------|------|--------------|---------------------|
| TECH-002 | VE-002/003 static events 추가 | 0.5h | VE-002, VE-003 완료 | RoyalGaugeSystem.OnGaugeSyncedToClient + VictoryManager.OnVictoryAnnounced static event 추가, 기존 테스트 45개 PASS |
| CS-004† | WorldDropItem.Item NetworkVariable 전환 | 1h | CS-004 기존 구현 | WorldDropItem.Item이 NetworkVariable로 동기화됨, 클라이언트에서 아이템 정보 읽기 가능 |
| VE-004 | RoyalGaugeVisibility | 2h | **TECH-002 선행 필수** | 왕좌 영역 내 플레이어 머리 위 게이지 표시, 영역 밖 관찰자에게도 가시, 이탈 시 숨김 |
| UI-001 | HUDManager | 2h | **TECH-002 선행 필수** | 스태미나 바, 금화, 생존 인원, 복장/무기 아이콘 실시간 표시 |

### Should Have

| ID | Task | Est. | Dependencies | Acceptance Criteria |
|----|------|------|--------------|---------------------|
| UI-004 | DayNightUI | 2h | SessionTimeManager | 낮/밤 전환 연출, 남은 시간 표시, 3일차 대관식 카운트다운 |
| UI-005 | GameOverUI | 2h | PlayerManager 사망 이벤트 | 사망 → Game Over 화면 → 로비 복귀 |

### Nice to Have

| ID | Task | Est. | Dependencies | Acceptance Criteria |
|----|------|------|--------------|---------------------|
| GS-009 | PrinceNPCAI FSM 확장 | 4h | NPC.md 설계 완성, GS-008 | SEATED→RISING(무적)→PATROL→CHASE→RETURN FSM 완전 구현 |
| UI-002 | InteractionUI | 2h | JobInteractionSystem, GeneralInteractionSystem | 스킬체크 게이지(직업), 홀드 게이지(일반) |

---

## Carryover from Sprint 3

| Task | 이월 횟수 | 조치 |
|------|---------|------|
| CS-004 WorldDropItem NetworkVariable 전환 | **3회** | Must Have 격상 — Sprint 4에서 반드시 종식 |
| VE-004 RoyalGaugeVisibility | 1회 | Must Have 격상 |
| UI-001 HUDManager | 1회 | Must Have 격상 |
| UI-004 DayNightUI | 1회 | Should Have 유지 |
| UI-005 GameOverUI | 1회 | Should Have 유지 |

---

## QA Test Cases — Inline Tasks

### TECH-002 — static events 추가 (Logic)
**Test file**: `tests/unit/victory/static_event_dispatch_test.cs`

- **TC-TECH002-1**: `SyncGaugeClientRpc(clientId, 30f, 87f)` 호출 → `OnGaugeSyncedToClient` 동일 인자로 발행
- **TC-TECH002-2**: `AnnounceWinnerClientRpc(winnerId, Coronation)` → `OnVictoryAnnounced` 발행
- **TC-TECH002-3**: `AnnounceWinnerClientRpc(winnerId, TimeLimit)` → `OnVictoryAnnounced` 발행
- **TC-TECH002-4**: 구독자 0명 시 null-conditional invoke — NullReferenceException 없음
- **TC-TECH002-5**: 구독자 복수 등록 → 모든 구독자 동시 수신
- **TC-TECH002-6**: 기존 `SyncGaugeClientRpc` NetworkVariable 업데이트 동작 유지 확인

### CS-004 — WorldDropItem NetworkVariable 전환 (Integration 확장)
**Test file**: `tests/integration/core/loot_drop_test.cs` (기존 파일에 추가)

- **TC-CS004-NV-1**: `WorldDropItem.Item`이 `NetworkVariable<ItemData>` 타입으로 선언됨
- **TC-CS004-NV-2**: `Initialize(item)` 호출 후 `Item.Value` == 전달된 ItemData
- **TC-CS004-NV-3**: `ItemData`가 NGO 직렬화 가능 구조 (컴파일 타임 확인)
- **TC-CS004-NV-4**: 클라이언트 측 `Item.Value` 접근 시 동기화된 값 반환 (PlayMode)

---

## Sprint 4 선행 작업 (Day 1 필수)

> **TECH-002가 VE-004, UI-001 착수의 전제 조건이다.**
> VE-002(`RoyalGaugeSystem`)와 VE-003(`VictoryManager`)에 static event를 추가하지 않으면
> UI 레이어가 서버 이벤트를 구독할 수 없어 VE-004와 UI-001이 정상 작동하지 않는다.
>
> **구체 작업**:
> - `BeTheKing/Assets/Scripts/GameplaySystems/RoyalGaugeSystem.cs`
>   → `public static event Action<ulong, float, float> OnGaugeSyncedToClient` 추가
>   → `SyncGaugeClientRpc` 내부에서 `OnGaugeSyncedToClient?.Invoke(clientId, current, cumulative)` 발행
> - `BeTheKing/Assets/Scripts/GameplaySystems/VictoryManager.cs`
>   → `public static event Action<ulong, VictoryReason> OnVictoryAnnounced` 추가
>   → `AnnounceWinnerClientRpc` 내부에서 `OnVictoryAnnounced?.Invoke(winnerId, reason)` 발행
> - 기존 45개 테스트 PASS 확인 (MCP run_tests)

---

## 새 스토리 파일 생성 필요

| 스토리 | 파일 경로 | 기준 문서 |
|--------|---------|---------|
| GS-009 PrinceNPCAI FSM 확장 | `production/epics/epic-gameplay-systems/story-009-prince-fsm-expansion.md` | `design/NPC.md` §2 |

※ `/create-stories` 또는 `/dev-story` 착수 전 스토리 파일 신규 작성 필요

---

## Risks

| 리스크 | 확률 | 영향 | 완화책 |
|--------|------|------|--------|
| TECH-002 static event 추가 후 기존 테스트 깨짐 | 낮음 | 중간 | additive 변경 — MCP run_tests로 즉시 확인 |
| HUDManager 의존 시스템(StaminaSystem/CurrencySystem 이벤트) 미구현 | 중간 | 중간 | 이벤트 stub으로 UI 레이아웃 선구현, 이후 실제 이벤트 연결 |
| GS-009 PrinceNPC RISING 애니메이션 무적 처리 복잡도 | 중간 | 낮음 | Nice-to-Have — 이월 허용 |
| Unity Test Runner Editor 실행 미수행 (3 Sprint 연속) | 높음 | 중간 | /dev-story 루프에 MCP run_tests 강제 통합 |

---

## Definition of Done for Sprint 4

- [ ] Must Have 4개 전부 완료 (TECH-002, CS-004, VE-004, UI-001)
- [ ] TECH-002: 기존 45개 테스트 PASS 확인 후 착수 허용
- [ ] VE-004: `production/qa/evidence/royal-gauge-visibility-evidence.md` 스크린샷 작성
- [ ] UI-001: `production/qa/evidence/hud-manager-evidence.md` 스크린샷 작성
- [ ] CS-004 이월 완전 종식 (sprint-status.yaml: done)
- [ ] 각 /dev-story마다 MCP run_tests 결과 기록
- [ ] /smoke-check sprint → /team-qa sprint → /retrospective 실행

---

## Sprint Close-Out Sequence
1. `/smoke-check sprint` — 빌드 안정성 확인
2. `/team-qa sprint` — QA 사이클 + 사인오프
3. `/retrospective` — 회고
4. `/sprint-plan new` — Sprint 5 계획
