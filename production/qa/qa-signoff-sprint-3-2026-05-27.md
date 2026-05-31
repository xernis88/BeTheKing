## QA Sign-Off Report: Sprint 3 — NPC AI + Victory + UI Base
**Date**: 2026-05-27
**Sprint**: Sprint 3
**QA Scope**: Must Have 6개 (TECH-001, GS-007, GS-008, VE-001, VE-002, VE-003)
**Out of Scope**: Should Have 4개 (CS-004, VE-004, UI-001, UI-004) — ready-for-dev 상태, Sprint 3 미착수

---

### Test Coverage Summary

| Story | 설명 | Type | 테스트 파일 | 결과 |
|-------|------|------|------------|------|
| TECH-001 | _DevScene 기본 씬 구성 | Technical | PlayMode 2/2 PASS (XML) | PASS |
| GS-007 | AssassinNPCAI | Integration | `assassin_npc_ai_test.cs` 10/10 NUnit | PASS (AC-4 DEFERRED) |
| GS-008 | PrinceNPCAI | Logic | `prince_npc_ai_test.cs` 7/7 NUnit | PASS (AC-3 DEFERRED) |
| VE-001 | CoronationTrigger | Integration | `coronation_trigger_test.cs` 6/6 NUnit | PASS (AC-4 DEFERRED) |
| VE-002 | ThroneZoneManager & RoyalGaugeSystem | Logic | `throne_gauge_test.cs` 9/9 NUnit | PASS |
| VE-003 | VictoryManager | Logic | `victory_manager_test.cs` 11/11 NUnit | PASS |

**총계**: 6/6 Must Have DONE. 전체 테스트 45/45 PASS (PlayMode 2 + NUnit 43).

**Smoke Check**: PASS WITH WARNINGS (`production/qa/smoke-2026-05-27.md`)

---

### 디자인 결정 기록

**왕좌 점령자 신원 노출 — 의도된 설계 확정 (2026-05-27)**

`SyncGaugeClientRpc(clientId)` 브로드캐스트가 모든 클라이언트에 점령자 `clientId`를 노출한다.
왕좌 영역(왕좌 의자 근처 원형 구역) 진입 = 신원 공개 — 의도된 게임 룰.
AI NPC는 왕좌 영역에 진입하지 않으므로 게이지가 뜬 캐릭터 = 100% 플레이어로 식별됨.
다른 플레이어들이 이를 보고 견제(공격, 방해, 동맹)할 수 있는 것이 핵심 전략 메카닉.

기록 위치:
- `design/게임 방향성.md` — 핵심 게임 룰 결정 사항 테이블
- `design/gdd/04-victory-endgame.md` — 게이지 가시성 섹션

---

### Bugs Found

없음 (S1/S2/S3/S4 — 0건).

---

### Advisory Items (다음 Sprint 착수 전 해소 권장)

**game-client-engineer 대상:**

1. **[UI-001, VE-004 착수 전 필수]** VE-002 `ThroneZoneManager` / VE-003 `VictoryManager`의 ClientRpc에 클라이언트 측 이벤트 디스패치 없음. 두 클래스에 `static event` 추가 필요.
   - `RoyalGaugeSystem`: `public static event Action<ulong, float, float> OnGaugeSyncedToClient`
   - `VictoryManager`: `public static event Action<ulong, VictoryReason> OnVictoryAnnounced`

2. **[UI-004 구현 시 필수]** DayNightUI `Update()` 매 프레임 string allocation 예상. 구현 시 1초 인터벌 코루틴으로 변경.

3. **[VE-004 구현 시 필수]** `Camera.main` 매 프레임 룩업 금지. `Awake`/`Start`에서 캐싱.

**game-server-engineer 대상:**

4. **[Advisory]** `SuspicionSystem.cs:152` 신원 노출 RPC — 의도된 동작으로 확정. 코드 주석에 설계 의도 명시 권장.

5. **[Advisory]** `VictoryManager.cs:55` `_alivePlayers` Host Migration 시 휘발 가능. 멀티플레이 안정화 Sprint 전 NetworkVariable 패턴으로 교체 검토.

---

### Deferred Acceptance Criteria

| # | Story | AC | 이월 사유 | 해소 조건 |
|---|-------|----|-----------|-----------|
| 1 | GS-007 AC-4 | AssassinNPC IDLE 위장 행동 | `UpdateIdle()` TODO 상태 | CivilianNpc 스토리 완료 후 Play Mode 검증 |
| 2 | GS-008 AC-3 | PrinceNPC 추적+공격 검증 | Unit test 통과, Play Mode 미실시 | 다음 Integration 테스트 세션 |
| 3 | VE-001 AC-4 | ClientRpc 멀티플레이 검증 | 단일 Host 검증만 됨 | 멀티플레이 통합 테스트 Sprint |

---

### Verdict: APPROVED WITH CONDITIONS

**Conditions**:
1. Advisory Item #1 (static event 추가) 완료 후 UI-001 / VE-004 착수.
2. Sprint 4 시작 전 Unity Editor 전체 NUnit 스위트 43/43 PASS 확인.
3. Deferred AC 3건 Sprint 백로그 태스크 등록.

---

### Next Step

Build is ready for Sprint 4 planning.

- Should Have 4개 착수 순서: Advisory Item #1 해소 후 VE-004/UI-001 착수 권장.
- Deferred AC 추적: GS-007 AC-4는 CivilianNpc 스토리 스케줄과 연동 등록.
- 멀티플레이 검증: VE-001 AC-4, `_alivePlayers` 이슈는 멀티플레이 통합 테스트 Sprint에서 일괄 처리.

Run `/retrospective` → `/sprint-plan new` to begin Sprint 4.
