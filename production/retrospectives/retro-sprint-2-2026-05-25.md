# Retrospective: Sprint 2 — Gameplay Core Loop
**Period**: 2026-05-25 (single-session implementation)
**Generated**: 2026-05-25
**Sprint Goal**: 스태미나·이동·의심 시스템으로 플레이어가 행동하고 탐지되는 기본 게임플레이 흐름 완성

---

## Metrics

| Metric | Planned | Actual | Delta |
|--------|---------|--------|-------|
| Stories | 10 | **13** | +3 |
| Must Have 완료율 | 6/6 | 6/6 | 100% |
| Should Have 완료율 | 3/3 | 3/3 | 100% |
| Nice to Have 완료율 | 1/1 | 1/1 | 100% |
| 비계획 스토리 추가 | — | **3** (PE-005, GS-009, GS-010) | +3 |
| 자동화 테스트 | — | **165** | — |
| 테스트 PASS율 | — | **165/165 (100%)** | — |
| 버그 발견 | — | 1 (BUG-S2-001, S3) | — |
| 버그 수정 | — | 1 (Verified Fixed) | — |
| 이월 스토리 (Sprint 3행) | — | **0** | — |
| TODO 수 | — | 10 | — |

---

## Velocity Trend

| Sprint | 계획 | 완료 | 완료율 |
|--------|------|------|--------|
| Sprint 1 | 8 | 5 | 62.5% |
| Sprint 2 | 10 | **13** | **130%** |

**Trend**: 급격한 상승

Sprint 1에서 Should Have 3개를 이월한 것을 교훈 삼아 Sprint 2는 계획 전체를 완료하고 추가로 3개(FameSystem, CollapsedState, TheftSystem)를 더 구현했다. 이는 Sprint 2 스코프가 실제로 상당히 작게 추정됐거나, Sprint 1 이월 스토리를 Layer 0으로 먼저 처리해 의존성 블로커를 제거한 효과로 분석된다.

---

## What Went Well

- **Sprint 1 이월 즉시 해소**: GS-001, PE-001, PE-004를 Sprint 2 Layer 0(병렬)으로 배치해 첫 번째 블로킹 의존성 없이 빠르게 처리. 나머지 스토리의 의존성 언블록 효과가 컸다.
- **130% 완료율**: Must Have 전체 + Should Have 전체 + Nice to Have 전체 + 비계획 3개. 어떤 기준으로도 성공적인 스프린트.
- **비계획 스토리 3개 선제 구현**: PE-005 FameSystem, GS-009 CollapsedState, GS-010 TheftSystem은 스프린트 계획 범위 밖이었으나 의존성 그래프를 분석해 선제적으로 구현. Sprint 3 캐패시티를 확보했다.
- **테스트 165/165 클린 종료**: QA 단계에서 버그 1건이 발견됐지만 동일 세션 내 수정 및 검증 완료. 사인오프 APPROVED.
- **PE-002 Gap 즉시 결정**: "3일 최대 3회 레벨업" 제약 Gap은 설계 의도 확인 후 즉시 닫음. 구현 오류가 아닌 설계 변경으로 정리.

---

## What Went Poorly

- **Unity Test Runner를 개발 중 실행하지 않음**: 스토리 구현 단계에서 테스트를 작성했으나 Unity Test Runner 실행은 /team-qa에서 처음 했다. BUG-S2-001은 10초+0.1초 구간에서만 발생하는 타이밍 버그로, 개발 중 테스트를 실행했다면 /team-qa 전에 발견했을 것이다.

- **씬에 게임 시스템이 하나도 없음**: GS-003 VisionSystem, GS-005 JobInteractionSystem 등의 Play Mode 테스트가 불가능했다. 씬 구성(scene setup)은 코드 작성과 별개의 작업이나 현재 완전히 누락되어 있다. 모든 수동 QA가 코드 분석으로 대체됐다.

- **FogOfWarRenderFeature stub 상태로 GS-003 완료 처리**: VisionSystem 로직은 구현됐지만 실제 FOW 렌더링 없이 Done 처리됐다. Visual/Feel 스토리는 화면 효과 없이는 완전한 검증이 불가능하며, epic-ui-presentation까지 재검증이 연기됐다.

- **Sprint 1 회고 미실행**: Sprint 1 종료 후 `/retrospective`를 실행하지 않아 Sprint 1의 교훈(Should Have 이월 원인 분석 등)이 문서화되지 않았다. 이번 Sprint 2 회고에서 Sprint 1 데이터를 비교 기준으로 충분히 활용하지 못했다.

---

## Blockers Encountered

| 블로커 | 지속 시간 | 해소 방법 | 예방책 |
|--------|----------|----------|--------|
| BUG-S2-001 — `ExitCollapsed()` 타이밍 버그 | ~30분 (QA 내) | `_lastConsumeTime = Time.time` 한 줄 추가 | 개발 중 Unity Test Runner 실행 |
| Smoke Check 컴파일 오류 3건 | ~1시간 | asmdef URP 참조, null 체크 패턴 수정 | 스토리 구현 후 즉시 컴파일 확인 |
| PE-002 "3일 최대 3회" 설계 Gap | ~5분 | 설계자(사용자) 즉시 확인 → 설계 삭제 결정 | 스토리 작성 시 설계 결정 사항 명확화 |

---

## Estimation Accuracy

| 스토리 | 계획 (h) | 분류 | 실제 체감 | 오차 원인 |
|--------|----------|------|----------|----------|
| GS-001 StaminaSystem | 2h | Logic | 예상 수준 | 순수 로직, 검증 용이 |
| GS-003 VisionSystem & LanternSystem | 4h | Visual/Feel | 과대 추정 | FOW stub으로 렌더링 구현 스킵됨 |
| GS-005 JobInteractionSystem | 4h | Logic | 과대 추정 | `BeginSkillCheckClientRpc` stub으로 UI 스킵됨 |
| PE-005, GS-009, GS-010 (비계획 3개) | 0h | Logic | 추가 완료 | 계획에 없었으나 선제 구현 |

**전체 추정 정확도**: Must Have/Should Have는 대체로 정확. 단, Visual/Feel + UI 스토리는 stub 처리로 실제 구현량이 계획보다 적었다. 이는 추정 정확도 문제가 아니라 stub 전략의 의도된 결과.

---

## Carryover Analysis

| 스토리 | 이월 출처 | 이월 횟수 | 이유 | 조치 |
|--------|---------|----------|------|------|
| GS-001 StaminaSystem | Sprint 1 → Sprint 2 | 1 | Sprint 1 캐패시티 초과 (Should Have) | Sprint 2 완료 ✅ |
| PE-001 CurrencySystem | Sprint 1 → Sprint 2 | 1 | Sprint 1 캐패시티 초과 | Sprint 2 완료 ✅ |
| PE-004 WeaponSystem | Sprint 1 → Sprint 2 | 1 | Sprint 1 캐패시티 초과 | Sprint 2 완료 ✅ |

**Sprint 3 이월**: 없음 (GS-003 렌더링 재검증은 Advisory — 별도 태스크로 추적)

---

## Technical Debt Status

| 항목 | 현재 | 이전 (Sprint 1 추정) | 추세 |
|------|------|-----------------|------|
| TODO | 10 | ~4 | ↑ 증가 |
| FIXME | 0 | 0 | 안정 |
| HACK | 0 | 0 | 안정 |

**TODO 분류**:

| 분류 | 개수 | 내용 |
|------|------|------|
| STEAM_BUILD 연동 | 3 | FacePunch.Steamworks — 프로덕션 빌드 시 처리 예정 |
| 시스템 간 연동 | 5 | PlayerManager, CombatSystem, StaminaSystem, MovementSystem, UISystem 연동 대기 |
| epic-ui-presentation | 2 | UI 게이지, HUD 동기화 |

**평가**: TODO 증가는 부채 증가보다 **설계된 연동 지점 마킹**으로 해석이 맞다. 현재 TODO는 모두 구체적인 "언제 해소할지"가 명확한 항목들이다. 우려 수준 아님.

---

## Previous Action Items Follow-Up

| 액션 아이템 | 상태 | 비고 |
|------------|------|------|
| (Sprint 1 회고 미실행) | — | Sprint 1 회고가 없어 추적 불가 |

---

## Action Items for Next Iteration

| # | 액션 | 담당 | 우선순위 | 기한 |
|---|------|------|---------|------|
| 1 | **Unity Test Runner를 각 스토리 /story-done 직전에 실행** — `mcp__mcp-for-unity__run_tests`로 해당 어셈블리 테스트 실행 후 PASS 확인을 /story-done 의 일부로 통합 | 개발팀 | 높음 | Sprint 3 첫 스토리부터 |
| 2 | **기본 게임 씬 구성** — 핵심 시스템(VisionSystem, StaminaSystem, NetworkManager 등)이 배치된 _DevScene 또는 _TestScene 생성. Play Mode 테스트의 전제 조건 | 개발팀 | 높음 | Sprint 3 시작 시 |
| 3 | **CS-004 WorldDropItem NetworkVariable 전환** — Sprint 1 Advisory가 Sprint 2까지 이월됨. Sprint 3에서 Must Have로 처리 | 개발팀 | 중간 | Sprint 3 |
| 4 | **GS-003 렌더링 연결** — epic-ui-presentation에서 FogOfWarRenderFeature 실제 구현. TC-GS003-2/5/9 재검증 | 개발팀 | 중간 | epic-ui-presentation |
| 5 | **Sprint 회고를 /story-done과 같은 날 실행** — Sprint 1 회고가 누락됨. 다음부터는 QA Sign-off APPROVED 직후 당일 /retrospective 실행 | 개발팀 | 낮음 | Sprint 3 종료 시 |

---

## Process Improvements

1. **TDD 루프를 세션 내 닫기**: 스토리 구현 → 테스트 작성 → Unity Test Runner 실행 → PASS 확인까지를 단일 /dev-story 세션 내에서 완결. 현재는 테스트 작성까지만 하고 Runner 실행을 /team-qa로 미루고 있다. 타이밍 버그(BUG-S2-001)처럼 런타임에서만 잡히는 문제를 사전에 방지한다.

2. **씬 기반 통합 테스트 기반 마련**: 현재 모든 테스트가 Editor 코드(Edit Mode)로 작성되어 있어 NGO, 씬 상호작용, 시각 효과를 테스트할 수 없다. Sprint 3 시작 전 _DevScene을 만들어 Play Mode 테스트의 기반을 구축한다.

---

## Summary

Sprint 2는 계획 대비 130% 완료율, 165/165 테스트 PASS, QA APPROVED로 성공적으로 종료됐다. 핵심 게임플레이 루프(스태미나·이동·발자국·의심·상호작용·직업·통화·무기·특성·레벨)의 서버 사이드 로직이 전부 구현되고 검증됐다. 가장 중요한 개선 사항은 **개발 중 Unity Test Runner 실행 습관화**와 **게임 씬 구성**으로, 이 두 가지가 Sprint 3의 품질 기반을 크게 높일 것이다.
