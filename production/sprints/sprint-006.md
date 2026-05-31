# Sprint 6 — 2026-05-30 ~ 2026-06-15

## Sprint Goal
MVP Layer 5(UI) 완성 + 통합 플레이테스트로 Production → Polish 전환 게이트 통과

## Capacity
- Total days: 12 (2026-05-30 ~ 2026-06-15, 주말 제외 8일)
- Buffer (20%): 1.5일 예비 (플레이테스트 발견 버그 수정 흡수)
- Available: ~6.5일
- 실측 속도 (Sprint 5): Must Have 3스토리 ~1일 → Sprint 6 Must Have 코드 작업 ~0.75일 예상

---

## Tasks

### Must Have (Critical Path)

| ID | Task | Agent | Est. | Dependencies | Acceptance Criteria |
|----|------|-------|------|--------------|---------------------|
| TECH-004 | JobInteractionSystem + GeneralInteractionSystem 클라이언트 이벤트 추가 | game-server-engineer | 0.5h | JobInteractionSystem.cs, GeneralInteractionSystem.cs | `OnSkillCheckBegin(float zoneStart, float zoneEnd)`, `OnSkillCheckEnd(bool success)` static event 추가. `OnHoldProgress(float 0~1)` 이벤트 추가. 기존 테스트 PASS |
| UI-002 | InteractionUI | game-client-engineer | 3h | **TECH-004 선행 필수** | 스킬체크 원형 게이지 팝업, 성공/실패 피드백(FlashGreen/FlashRed), 홀드 게이지 표시, 이탈 즉시 초기화 |
| UI-003 | RoyalGaugeUI Polish ⚠️강등후보 | game-client-engineer | 2h | VE-004 완료 | 게이지 색상 초록/노랑/빨강 그라데이션, 점진적 전환, 호형(arc) fillAmount 연동 |
| PLAY-001 | 통합 플레이테스트 세션 (실행 + 버그 트리아지) | 전원 | 1일 | UI-002/UI-003 완료 권장 | Sprint 3+4+5 Deferred 27건 검증 실행. 발견 버그 severity 분류(S1/S2/S3/S4). evidence 사인오프 완료. ※수정은 버퍼로 흡수 |
| GATE-001 | /gate-check Production→Polish | producer | 0.5h | **PLAY-001 결과 clean 필요** | Production 단계 종료 판정. APPROVED or APPROVED WITH CONDITIONS. ※S1/S2 버그 발견 시 실행 불가 |

> **종속 체인**: `TECH-004 → UI-002 → PLAY-001 → GATE-001` (UI-003은 병렬 가능)
> **⚠️ UI-003 강등 정책**: PLAY-001 버그 수정으로 시간 부족 시 UI-003을 Should Have로 즉시 강등

### Should Have

| ID | Task | Agent | Est. | Dependencies | Acceptance Criteria |
|----|------|-------|------|--------------|---------------------|
| VERIFY-001 | GameOverUI 프리팹 InGame 씬 활성화 확인 | game-client-engineer | 0.25h | — | InGame 씬에서 GameOverUI `activeInHierarchy = true` 확인 (Unity Editor). `_deathPanel`/`_victoryPanel`만 비활성 |
| SIGNON-001 | Sprint 4+5 evidence 사인오프 완료 | qa-lead | 0.5h | PLAY-001 완료 | HUDManager, RoyalGaugeUI, DayNightUI, GameOverUI evidence 파일 체크박스 [x] 완성 |

### Nice to Have

없음 — 이번 Sprint는 MVP 완성 + 플레이테스트 집중.

---

## Carryover from Sprint 5

| Task | 이월 횟수 | 이유 | 조치 |
|------|---------|------|------|
| UI-002 InteractionUI | 3회 | 의존 API(OnSkillCheckBegin/End, OnHoldProgress) 미구현 | Must Have 격상 + TECH-004 Day 1 완료 강제 |
| UI-003 RoyalGaugeUI Polish | 2회 | 우선순위 밀림 | Must Have 격상 (시간 부족 시 Should Have 강등 1순위) |
| 플레이테스트 세션 | 3회 | 세션 미예약 | Must Have PLAY-001 강제 포함 — 미완료 시 GATE-001 차단 |

---

## Risks

| 리스크 | 확률 | 영향 | 완화책 |
|--------|------|------|--------|
| TECH-004 이벤트 클라이언트 미도달 | Medium | High | story-readiness에서 실제 API grep 사전 확인 필수 |
| PLAY-001 버그 과다 발견으로 GATE-001 지연 | Medium | High | 버그 수정을 버퍼(1.5일)로 흡수. S3/S4만이면 APPROVED WITH CONDITIONS로 통과 |
| 플레이테스트 4회 연속 이월 | Low | Critical | Sprint DoD에 "플레이테스트 사인오프" 명시 — 미완 시 스프린트 미종료 처리 |
| GATE-001에서 S1/S2 버그 발견 | Low | High | Sprint 5까지 버그 0건 기록 유지 중 — 플레이테스트 사전 실행으로 사전 발견·수정 |

---

## Dependencies on External Factors

- TECH-004 착수 전 `/story-readiness` 실행 — JobInteractionSystem/GeneralInteractionSystem 실제 파일에서 기존 이벤트 패턴 확인 필수

---

## Definition of Done for Sprint 6

- [ ] Must Have 5개 완료 (TECH-004, UI-002, UI-003, PLAY-001, GATE-001)
- [ ] 기존 228개 + 신규 테스트 PASS
- [ ] Smoke check PASS (`/smoke-check sprint`)
- [ ] QA sign-off APPROVED or APPROVED WITH CONDITIONS (`/team-qa sprint`)
- [ ] **통합 플레이테스트 1회 완료 + evidence 사인오프** ← Sprint 3+4+5 누적 해소
- [ ] Production → Polish 게이트 APPROVED or APPROVED WITH CONDITIONS (`/gate-check`)
