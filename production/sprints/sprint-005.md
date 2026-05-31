# Sprint 5 — 2026-05-29 ~ 2026-06-08

## Sprint Goal
UI 레이어 완성 — DayNightUI + GameOverUI 구현으로 게임 루프 종결 (진입→플레이→종료 수직 빌드 완성)

## Capacity
- Total days: 10 (2026-05-29 ~ 2026-06-08, 주말 제외 7일)
- Buffer (20%): 1.5일 예비
- Available: ~5.5일
- 실측 속도 (Sprint 4 기준): Must Have 4스토리 ~2일 → Sprint 5 Must Have 3스토리 예상 ~1.5일

---

## Tasks

### Must Have (Critical Path)

| ID | Task | Agent | Est. | Dependencies | Acceptance Criteria |
|----|------|-------|------|--------------|---------------------|
| TECH-003 | PlayerManager 사망 ClientRpc + static event | game-server-engineer | 0.5h | PlayerManager.cs | `OnPlayerDeathAnnounced(ulong)` static event 추가. `HandlePlayerDeath` 내 전 클라이언트 ClientRpc 발행. 기존 테스트 PASS |
| UI-004 | DayNightUI | game-client-engineer | 3h | SessionTimeManager (완료) | 낮→밤 페이드(2~5s), 밤→낮 페이드, 일차+남은시간 표시("X일차 — 낮/밤 (M:SS 남음)"), 대관식 "대관식이 시작되었습니다!" 알림 |
| UI-005 | GameOverUI | game-client-engineer | 2h | **TECH-003 선행 필수**, VictoryManager.OnVictoryAnnounced | 사망 오버레이 "당신은 쓰러졌습니다", 통계(생존시간/처치수/왕권포인트), 로비 복귀 버튼, 승리 "왕이 되었습니다!" 화면 |

### Should Have

| ID | Task | Agent | Est. | Dependencies | Acceptance Criteria |
|----|------|-------|------|--------------|---------------------|
| UI-002 | InteractionUI | game-client-engineer | 3h | JobInteractionSystem.이벤트, GeneralInteractionSystem.이벤트 (클라이언트 도달 사전 검증 필요) | 스킬체크 원형 게이지 팝업, 홀드 진행 바(캐릭터 또는 오브젝트 위), 성공/실패 피드백 |
| UI-003 | RoyalGaugeUI Polish | game-client-engineer | 2h | VE-004 완료 | 색상 스펙 GDD §4 반영(임계값 60/96 확인), TC-VE004-7 겹침 방지 수직 오프셋 구현 |

### Nice to Have

없음 — UI 레이어 완성에 집중.

---

## Carryover from Sprint 4

| Task | 이월 횟수 | 조치 |
|------|---------|------|
| UI-004 DayNightUI | 2회 (Sprint 3→4 Should Have) | Must Have 격상 |
| UI-005 GameOverUI | 2회 (Sprint 3→4 Should Have) | Must Have 격상 |
| UI-002 InteractionUI | 1회 (Sprint 4 Nice-to-Have) | Should Have 유지 |
| UI-003 RoyalGaugeUI Polish | 신규 (Sprint 4 tech-debt) | Should Have |

---

## Risks

| 리스크 | 확률 | 영향 | 완화책 |
|--------|------|------|--------|
| UI-002 클라이언트 이벤트 미노출 | High | Med | /story-readiness 에서 실제 API 사전 검증 의무화 |
| 플레이테스트 Deferred 17건 계속 누적 | Med | Med | Sprint 5 완료 직후 GameOverUI 포함 집중 플레이테스트 1회 |
| SessionTimeManager 이벤트 클라이언트 도달 | Low | High | Producer 검증 완료: NetworkVariable.OnValueChanged 기반 → PASS ✅ |

---

## Dependencies on External Factors

- TECH-003 선행 없이 UI-005 착수 불가
- UI-002 착수 전 JobInteractionSystem / GeneralInteractionSystem 클라이언트 이벤트 surface 확인 필요

---

## Definition of Done

- [ ] Must Have 3개 완료 (TECH-003, UI-004, UI-005)
- [ ] 기존 223개 + 신규 테스트 PASS
- [ ] Smoke check PASS
- [ ] QA sign-off APPROVED (WITH CONDITIONS 허용)
- [ ] Sprint 5 완료 직후 플레이테스트 세션 실행 (Sprint 4 Deferred 17건 + Sprint 5 수동 QA 병행)
