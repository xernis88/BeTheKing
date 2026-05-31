# Retrospective: Sprint 4 — static event 기반 정비 + UI 피드백 루프
**Period**: 2026-05-28 ~ 2026-05-29 (Must Have 구현 완료 기준)
**Generated**: 2026-05-29

---

## Metrics

| Metric | Planned | Actual | Delta |
|--------|---------|--------|-------|
| 스토리 Must Have | 4 | 4 | 0 |
| 스토리 Should Have | 2 | 0 | -2 |
| 스토리 Nice-to-Have | 2 | 0 | -2 |
| Must Have 완료율 | 4/4 | 100% | — |
| 전체 스토리 완료율 | 8 | 4/8 (50%) | -50% |
| 자동화 테스트 | 45 → 223 목표 | 223/223 PASS | +178 |
| 테스트 PASS율 | — | 100% | — |
| 버그 발견 | — | 0 (S1/S2) | — |
| 컴파일 오류 | — | 1건 수정 | — |
| 이월 스토리 | CS-004 이월 종식 | 완료 ✅ | — |
| TODO 수 | 15 (Sprint 3) | 18 | +3 |
| Deferred AC (수동) | — | 17건 (CS-004 3건 + VE-004 6건 + UI-001 8건) | — |

---

## Velocity Trend

| Sprint | 계획 (Must Have) | 완료 | 완료율 |
|--------|-----------------|------|--------|
| Sprint 1 | 8 | 5 | 62.5% |
| Sprint 2 | 6 | 13 | 130% |
| Sprint 3 | 6 | 6 | 100% |
| Sprint 4 | 4 | 4 | 100% |

**Trend**: 안정 — Must Have 전량 완료 2회 연속.
Sprint 2의 130% 과달성은 Sprint 4 Must Have가 줄어든 이유(이월 처리) 포함. 순수 Must Have 완료율은 3~4 sprint 연속 100%.

---

## What Went Well

- **Must Have 4/4, 버그 0건**: CS-004 3회 이월 종식 포함. TECH-002가 VE-004/UI-001의 전제 조건(static event)을 즉시 해소해 병목 없이 병렬 진행.
- **Sprint 3 Action Item #3 완료**: ClientRpc 이벤트 패턴 부재 → TECH-002로 `OnGaugeSyncedToClient` / `OnVictoryAnnounced` 완전 해소.
- **Sprint 3 Action Item #1 부분 완료**: Unity Editor Test Runner → MCP `run_tests`로 대체. 223/223 PASS 당일 검증.
- **코드 리뷰에서 중요 결함 사전 발견**: game-server-engineer가 Host Migration `_ownerClientId` 캐싱 위험 / static event 누수 / `MaxGauge` 하드코딩을 구현 직후 발견 → 즉시 수정 완료. 런타임 버그 방지.
- **PlayerManager AliveCount NetworkVariable 설계**: UI-001 구현 중 `OnSurvivorCountChanged` 부재 발견 → 협업으로 `NetworkVariable<int>` 서버 권위 패턴 즉시 도입. 올바른 설계로 확립.
- **MCP Unity 통합**: 컴파일 오류(`FindFirstObjectOfType`) MCP `read_console`로 즉시 감지·수정. IDE 전환 없이 반복.
- **QA-First 워크플로우 문서화**: `coordination-rules.md`에 QA 에이전트 우선 검토 → 담당 에이전트 수정 워크플로우 공식 기록.

---

## What Went Poorly

- **Should Have 2개 전부 미착수** (UI-004 DayNightUI, UI-005 GameOverUI): Must Have 완료 시점이 Sprint 종료 1주 전임에도 착수 없음. 수직 빌드는 구현 완료됐으나 UI 레이어의 플레이테스트 실행 여전히 어려움.
- **UI-001 스토리 Implementation Notes에 stale API 포함**: `StaminaSystem.Instance.OnStaminaChanged` — 실제 없는 메서드. 스토리 작성 시점과 구현 시점 사이 API가 달랐거나 처음부터 잘못 기재. game-server-engineer BLOCKING 판정 후 재설계 필요 → 총 2회 에이전트 스폰 추가 소요.
- **TODO 증가세 지속** (15 → 18): AssassinNPCAI 연동 스텁, LevelSystem PlayerStats 연동, HostMigrationController Steam 스텁. Sprint마다 3~5개씩 증가 중.
- **플레이테스트 세션 미실행**: VE-004/UI-001 수동 QA 17건 DEFERRED. evidence 파일 존재하나 사인오프 없음. 이 패턴이 Sprint 3에서도 동일.

---

## Blockers Encountered

| 블로커 | 지속 시간 | 해소 방법 | 예방책 |
|--------|---------|---------|--------|
| UI-001 `StaminaSystem.Instance` 없음, `OnSurvivorCountChanged` 없음 | ~30분 재설계 | game-server-engineer 검토로 정확한 API 파악, AliveCount NetworkVariable 신규 설계 | 스토리 작성 시 실제 구현 파일 기준으로 API 검증 (`/story-readiness`) |
| `Object.FindFirstObjectOfType` 컴파일 오류 (CS0117) | ~5분 | `FindObjectOfType` 교체 | 게임 엔진 버전별 API 변경사항 사전 확인 — engine-reference 갱신 |
| AskUserQuestion 남용 (검토 질문) | 세션 내 다수 | 사용자 피드백으로 QA 에이전트 전환 | `coordination-rules.md` QA-First 워크플로우 문서화 완료 |

---

## Estimation Accuracy

| 스토리 | 계획 (h) | 실제 | 분산 | 원인 |
|--------|----------|------|------|------|
| TECH-002 static events | 0.5h | ~0.5h | 0% | 정확 |
| CS-004 NetworkVariable 전환 | 1h | ~1h | 0% | 정확 |
| VE-004 RoyalGaugeVisibility | 2h | ~2.5h | +25% | 코드 리뷰 HIGH 이슈 2건 수정 포함 |
| UI-001 HUDManager | 2h | ~3h | +50% | API 사전 검증 미비 → BLOCKING 재설계 포함 |

**전체 추정 정확도**: Must Have 기준 2/4 (50%)가 ±20% 이내. UI 스토리(VE-004, UI-001)는 코드 리뷰 수정 비용 미포함으로 과소 추정.

**조정 제안**: UI/클라이언트 스토리는 추정치에 코드 리뷰 수정 버퍼 +30% 적용.

---

## Carryover Analysis

| 스토리 | 원래 Sprint | 이월 횟수 | 이유 | 조치 결과 |
|--------|------------|---------|------|---------|
| CS-004 WorldDropItem NV 전환 | Sprint 1 | 3회 | Must Have 이월 반복 | **완료** ✅ — Sprint 4 Must Have 격상으로 강제 완료 |
| VE-004 RoyalGaugeVisibility | Sprint 3 | 1회 | TECH-002 전제 조건 미충족 | **완료** ✅ |
| UI-001 HUDManager | Sprint 3 | 1회 | TECH-002 전제 조건 미충족 | **완료** ✅ |
| UI-004 DayNightUI | Sprint 3 | 1회 | Should Have 유지 | Sprint 5 이월 예정 |
| UI-005 GameOverUI | Sprint 3 | 1회 | Should Have 유지 | Sprint 5 이월 예정 |

**패턴**: 전제 조건이 있는 스토리는 전제 완료 Sprint에 Must Have 격상하면 즉시 완료 가능 (VE-004, UI-001 증명). CS-004 패턴에서 학습: 3회 이월 후 Must Have 격상보다 1회 이월 시점에 격상 논의를 권장.

---

## Technical Debt Status

- TODO 수: 18 (Sprint 3: 15, +3)
- FIXME 수: 0
- HACK 수: 0
- **Trend**: 완만한 증가 (Sprint당 +3~5)
- 주요 누적 영역: AssassinNPCAI 연동 스텁 5건, Foundation STEAM_BUILD 스텁 2건, LevelSystem PlayerStats 연동 1건
- **주의**: AssassinNPCAI TODO는 CombatSystem + LootManager 구현 전까지 해소 불가 — 시스템 의존성으로 의도적 스텁.

---

## Previous Action Items Follow-Up

| Action Item (Sprint 3) | 상태 | 비고 |
|------------------------|------|------|
| 1. Unity Test Runner Sprint 4 전 실행 | ✅ 완료 | MCP run_tests로 223/223 당일 실행 |
| 2. CS-004 Must Have 격상 종식 | ✅ 완료 | Sprint 4 첫 번째 스토리로 처리 |
| 3. TECH-002 Static Event 추가 | ✅ 완료 | 스프린트 시작 0.5h 내 완료 |
| 4. Should Have 속도 조정 | ❌ 미완 | UI-004, UI-005 여전히 미착수 |
| 5. 회고 당일 실행 | ✅ 완료 | QA APPROVED WITH CONDITIONS 당일 회고 실행 |

---

## Action Items for Next Iteration

| # | Action | 우선순위 | 마감 |
|---|--------|---------|------|
| 1 | **플레이테스트 세션 실행** — VE-004 TC-VE004-1~6, UI-001 TC-UI001-1~5 수동 QA 실행 + evidence 사인오프 | High | Sprint 5 착수 전 |
| 2 | **Should Have 격상 기준 수립** — UI-004, UI-005가 2회 연속 미착수. Sprint 5에서 Must Have 격상 또는 명시적 탈락 결정 | High | Sprint 5 계획 시 |
| 3 | **스토리 API 사전 검증 강화** — `/story-readiness` 실행 시 Implementation Notes의 API명을 실제 코드와 대조 | Medium | Sprint 5 첫 스토리 전 |
| 4 | **TODO 증가 억제** — Sprint 5 종료 시 TODO 수 ≤ 20 유지 목표. 18개 중 해소 가능한 PlayerStats 연동 TODO 처리 | Low | Sprint 5 내 |

---

## Process Improvements

- **`/story-readiness` 실행 의무화**: `/dev-story` 전에 반드시 실행하여 Implementation Notes API명이 실제 구현과 일치하는지 사전 검증. VE-004와 UI-001에서 발생한 stale API 문제를 사전 차단.
- **플레이테스트 세션 일정 명시**: QA plan에 `플레이테스트 세션 날짜`를 필수 항목으로 추가. DEFERRED가 2 Sprint 연속 반복되는 패턴 차단.

---

## Summary

Sprint 4는 Must Have 4/4 완료, 223/223 테스트 통과, CS-004 3회 이월 종식 등 핵심 목표를 달성했다. 특히 TECH-002 선행 완료로 VE-004/UI-001이 블로킹 없이 진행된 점과, 코드 리뷰에서 Host Migration 취약점을 사전 발견·수정한 점이 두드러진다.

**가장 중요한 개선 사항**: 플레이테스트 세션을 스프린트 완료 조건에 포함시켜야 한다. VE-004/UI-001 수동 QA가 2회 연속 DEFERRED된 것은 "코드 완성"과 "게임 동작 확인"이 분리된 패턴으로, 수직 빌드 목표를 형식적으로만 달성한 상태다.
