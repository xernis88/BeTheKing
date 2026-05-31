# Retrospective: Sprint 5 — UI 레이어 완성
**Period**: 2026-05-29 ~ 2026-05-30 (Must Have 구현 완료 기준)
**Generated**: 2026-05-30

---

## Metrics

| Metric | Planned | Actual | Delta |
|--------|---------|--------|-------|
| Must Have 스토리 | 3 | 3 | 0 |
| Should Have 스토리 | 2 | 0 | -2 |
| Must Have 완료율 | 3/3 | 100% | — |
| 자동화 테스트 | 223 → 228 목표 | 228/228 PASS | +5 |
| 테스트 PASS율 | — | 100% | — |
| 버그 발견 (S1/S2) | — | 0 | — |
| Deferred AC (수동) | — | UI-004/UI-005 플레이테스트 ADVISORY | — |
| TODO | 18 (Sprint 4) | 18 | 0 |
| FIXME/HACK | 0 | 0 | 0 |
| 이월 해소 | UI-004/UI-005 Must Have 격상 | 완료 ✅ | — |

---

## Velocity Trend

| Sprint | Must Have 계획 | 완료 | 완료율 |
|--------|---------------|------|--------|
| Sprint 3 | 6 | 6 | 100% |
| Sprint 4 | 4 | 4 | 100% |
| Sprint 5 | 3 | 3 | 100% |

**Trend**: 안정 — Must Have 3 Sprint 연속 100% 완료.

---

## What Went Well

- **Must Have 3/3, 버그 0건**: TECH-003 선행 완료로 UI-004/UI-005 블로킹 없이 병렬 진행.
- **QA 에이전트 자동화 패턴 정착**: qa-lead/qa-tester/game-client-engineer 에이전트가 수동 검증 전담. AskUserQuestion 남용 해소.
- **game-client-engineer 사전 발견 B-1/B-2**: SessionTimeManager null 구독 누락(B-1), GameOverUI 일회성 이벤트 놓침(B-2) 구현 직후 발견 및 수정.
- **AssemblyInfo InternalsVisibleTo 패턴 확립**: CoreServices → BeTheKing.Tests.Unit internal 접근 설정 선례.
- **TODO 0 증가**: Sprint 4 18개에서 증가 없음. Sprint 3~4 증가세 차단.
- **Sprint 4 Action Item #2 완료**: UI-004/UI-005 Must Have 격상으로 Should Have 이월 패턴 차단 성공.

---

## What Went Poorly

- **Should Have 0/2 또 이월** (UI-002 3회, UI-003 2회): `JobInteractionSystem.OnSkillCheckBegin/End` API 미구현으로 UI-002 착수 불가. Sprint 계획 시 이미 알려진 리스크였으나 선행 작업 미수행.
- **GameOverUI B-2 코드 미해결**: 프리팹 설정(GameOverUI GameObject enabled 유지) 의존 이슈를 주석 경고로 대체. 실제 플레이테스트 전까지 잠재 버그 상태.
- **플레이테스트 3회 연속 DEFERRED**: Sprint 3, 4, 5 모두 수동 QA 사인오프 없이 APPROVED WITH CONDITIONS. 코드 완성 ≠ 게임 동작 확인 패턴 고착.
- **Git 커밋 누락**: Sprint 5 구현 작업 미커밋 상태로 세션 종료.

---

## Blockers Encountered

| 블로커 | 지속 시간 | 해소 방법 | 예방책 |
|--------|---------|---------|--------|
| `player_death_event_test.cs` CS0117 (InternalsVisibleTo 누락) | ~15분 | `AssemblyInfo.cs`에 `BeTheKing.Tests.Unit` 추가 | 새 어셈블리 unit test 작성 전 AssemblyInfo 확인 |
| UI-002 착수 불가 (OnSkillCheckBegin/End, OnHoldProgress 미구현) | Sprint 전체 | Sprint 6 이월 | Sprint 계획 시 의존 API story-readiness 사전 확인 |

---

## Estimation Accuracy

| 스토리 | 계획 (h) | 실제 | 분산 | 원인 |
|--------|----------|------|------|------|
| TECH-003 | 0.5h | ~0.5h | 0% | 정확 — 기존 패턴 재활용 |
| UI-004 DayNightUI | 3h | ~1.5h | -50% | 과대 추정 — 상세한 스토리 Notes로 구현 빠름 |
| UI-005 GameOverUI | 2h | ~1h | -50% | 과대 추정 — TECH-003 완료 후 단순 연결 구조 |

**전체 추정 정확도**: 1/3 (33%)이 ±20% 이내.
**조정 제안**: static event 패턴 확립된 UI 스토리 추정치 30% 하향.

---

## Carryover Analysis

| 스토리 | 원래 Sprint | 이월 횟수 | 이유 | 조치 |
|--------|------------|---------|------|------|
| UI-002 InteractionUI | Sprint 4 | 3회 | 의존 API 미구현 | Sprint 6 착수 전 API 선행 구현 조건 |
| UI-003 RoyalGaugeUI Polish | Sprint 4 | 2회 | 우선순위 밀림 | Sprint 6 Must Have 격상 검토 |

---

## Technical Debt Status
- TODO: 18 (Sprint 4: 18, **±0**)
- FIXME: 0 / HACK: 0
- **Trend**: 안정화 — Sprint 5에서 증가 없음
- tech-debt-register 신규 항목: Sprint 5에서 8건 추가 (UI-004 3건, UI-005 5건)

---

## Previous Action Items Follow-Up (Sprint 4)

| Action Item | 상태 | 비고 |
|-------------|------|------|
| 1. 플레이테스트 세션 실행 | ❌ 미완 | Sprint 5 종료 후 통합 세션 계획 — 3회 연속 이월 |
| 2. Should Have 격상 기준 수립 | ✅ 완료 | UI-004/UI-005 Must Have 격상 → Sprint 5 완료 |
| 3. 스토리 API 사전 검증 강화 | ⚠️ 부분 완료 | 코드 리뷰로 사후 발견. 착수 전 검증 미정착 |
| 4. TODO ≤20 유지 | ✅ 완료 | 18개 유지 (증가 없음) |

---

## Action Items for Next Iteration

| # | Action | 우선순위 | 마감 |
|---|--------|---------|------|
| 1 | **플레이테스트 세션 1회 실행** — Sprint 3+4+5 Deferred 통합 검증. Done 조건에 강제 포함 | High | 2026-06-08 |
| 2 | **UI-002 의존 API 선행 구현** — `JobInteractionSystem.OnSkillCheckBegin/End`, `GeneralInteractionSystem.OnHoldProgress` 이벤트 추가 | High | Sprint 6 Day 1 |
| 3 | **GameOverUI 프리팹 설정 확인** — InGame 씬에서 GameOverUI GameObject enabled 여부 Unity Editor 검증 | Medium | 플레이테스트 세션 전 |
| 4 | **새 어셈블리 테스트 체크리스트** — AssemblyInfo InternalsVisibleTo 누락 방지 항목 추가 | Low | Sprint 6 계획 시 |

---

## Process Improvements

- **플레이테스트를 DoD에 포함**: Sprint 6부터 "수동 QA evidence 사인오프 완료"를 Must Have Done 조건 명시. APPROVED WITH CONDITIONS 3회 반복 패턴 차단.
- **의존 API 선행 스토리 자동 분리**: Should Have 스토리가 외부 API에 의존할 때 API 추가를 별도 TECH 스토리로 Sprint 계획에 포함. UI-002 3회 이월 근본 원인 해소.

---

## Summary

Sprint 5는 Must Have 3/3 완료, 228/228 테스트, 버그 0건으로 핵심 지표가 완벽하다. QA 에이전트 자동화 패턴 정착과 game-client-engineer의 B-1/B-2 사전 발견이 품질을 높였다.

**가장 중요한 개선 사항**: 플레이테스트 세션 미실행이 3 Sprint 연속이다. Sprint 6에서는 플레이테스트를 Done 조건에 강제 포함해 "코드 완성"과 "게임 동작 확인"의 분리를 종식해야 한다.
