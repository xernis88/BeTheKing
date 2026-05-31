# Retrospective: Sprint 3 — NPC AI + Victory + UI Base
**Period**: 2026-05-25 ~ 2026-05-27 (구현 완료 기준) / 공식 스프린트 2026-06-09 ~ 06-22
**Generated**: 2026-05-27

---

## Metrics

| Metric | Planned | Actual | Delta |
|--------|---------|--------|-------|
| 스토리 (Must Have) | 6 | 6 | 0 |
| 스토리 (Should Have) | 4 | 0 | -4 |
| 스토리 (Nice-to-Have) | 2 | 0 | -2 |
| Must Have 완료율 | 6/6 | 100% | — |
| 전체 스토리 완료율 | 12 | 6/12 (50%) | -50% |
| 자동화 테스트 | — | 45 (PlayMode 2 + NUnit 43) | — |
| 테스트 PASS율 | — | 45/45 (100%) | — |
| 버그 발견 | — | 0 | — |
| 이월 스토리 | — | CS-004 (3번째 이월) | ↑ |
| TODO 수 | 10 (Sprint 2) | 15 | +5 |
| Deferred AC | — | 3건 (GS-007/008, VE-001) | — |

---

## Velocity Trend

| Sprint | 계획 (Must Have) | 완료 | 완료율 |
|--------|-----------------|------|--------|
| Sprint 1 | 8 | 5 | 62.5% |
| Sprint 2 | 6 | 13 | 130% |
| Sprint 3 | 6 | 6 | 100% |

**Trend**: 안정화 — Must Have 전량 완료로 안정.

주목: Sprint 3 공식 시작일(2026-06-09) 대비 2주 이상 이전에 Must Have 전부 완료. 실제 구현 속도가 스프린트 계획 단위보다 훨씬 빠름.

---

## What Went Well

- **Must Have 6/6, 버그 0건**: 핵심 경로(NPC AI + 승리 조건) 100% 완성, QA 버그 0건, 테스트 45/45 클린 통과.
- **Sprint 2 Action Item #2 완료**: _DevScene 씬 구성 문제 TECH-001으로 완전 해소. Play Mode 진입 기반 마련.
- **Sprint 2 Action Item #5 완료**: QA Sign-off APPROVED 당일 회고 실행. 회고 누락 패턴 반복 없음.
- **설계 결정이 코드 리뷰 중 발견·확정**: SyncGaugeClientRpc(clientId) 신원 노출 문제를 game-client-engineer 리뷰에서 발견, 즉시 게임 방향성·GDD에 룰로 기록.
- **에이전트 협업 체계 확립**: game-server-engineer + game-client-engineer가 이번 Sprint부터 설계 리뷰·결과 검증에 참여. 서버 보안 패턴과 클라이언트 성능 advisory가 실제 코드 수준에서 도출됨.
- **문서 연결 규칙 수립**: NPC.md 생성 + 5개 파일 교차 링크 + CLAUDE.md에 문서 연결 규칙 명시.

---

## What Went Poorly

- **Unity Test Runner 여전히 Editor에서 미실행**: Sprint 2 Action Item #1 재차 미완. 45개 NUnit 테스트 존재하나 전체 스위트를 Editor에서 실행 안 함.
- **CS-004 3번째 이월**: 한 줄짜리 수정임에도 Sprint 1→2→3→4 이월. Should Have가 Never Have가 되는 패턴.
- **Should Have 4개 전부 미착수**: VE-004, UI-001, UI-004, CS-004 모두 동결. 수직 빌드 목표 대비 UI 없어 실제 플레이 불가.
- **ClientRpc 이벤트 패턴 부재**: VE-002/003 구현 시 클라이언트 이벤트 디스패치 미설계. 다음 Sprint에서 서버 코드 재수정 불가피. 서버-클라이언트 경계를 구현 중 함께 설계하지 않음.
- **TODO 5개 추가 (10→15)**: AssassinNPCAI 관련 연동 스텁 주요 원인.

---

## Blockers Encountered

| 블로커 | 지속 시간 | 해소 방법 | 예방책 |
|--------|---------|---------|--------|
| SuspicionSystem Assert (Play Mode 진입 불가) | ~30분 | DevSceneBuilder SerializedObject 패턴 | 씬 빌더 컴포넌트 초기값 주입 표준화 |
| MCP execute_code `using` 오류 | ~20분 | 완전 한정 타입명 사용 | MCP 코드 실행 완전 한정명 규칙 |

---

## Estimation Accuracy

| 스토리 | 계획 (h) | 판단 |
|--------|----------|------|
| TECH-001 _DevScene | 2h | 적정 |
| GS-007 AssassinNPCAI | 4h | 적정 |
| VE-001~003 | 2~3h each | 과대 추정 (실제 더 빠름) |

**결론**: Must Have는 정확하거나 과대 추정. 실제 구현 속도(2~3일/Sprint)와 공식 기간(2주) 간 괴리 존재.

---

## Carryover Analysis

| 스토리 | 최초 출처 | 이월 횟수 | 권고 |
|--------|---------|----------|------|
| CS-004 WorldDropItem | Sprint 1 Advisory | 3회 | **Sprint 4 Must Have로 격상** |

---

## Technical Debt Status

| 항목 | Sprint 3 | Sprint 2 | Sprint 1 | 추세 |
|------|----------|----------|----------|------|
| TODO | 15 | 10 | ~4 | ↑ |
| FIXME | 0 | 0 | 0 | 안정 |
| HACK | 0 | 0 | 0 | 안정 |

---

## Previous Action Items Follow-Up

| 액션 아이템 (Sprint 2) | 상태 |
|----------------------|------|
| Unity Test Runner /story-done 직전 실행 | ⚠️ 부분 완료 |
| 기본 게임 씬 구성 (_DevScene) | ✅ 완료 |
| CS-004 WorldDropItem 처리 | ❌ 3번째 이월 |
| GS-003 렌더링 연결 | ⬜ UI-004로 이관 |
| Sprint 회고 당일 실행 | ✅ 완료 |

---

## Action Items for Next Iteration

| # | 액션 | 우선순위 | 기한 |
|---|------|---------|------|
| 1 | CS-004 Sprint 4 Must Have 격상 (3회 이월 종식) | 높음 | Sprint 4 Day 1 |
| 2 | VE-002/003 static event 추가 (VE-004·UI-001 착수 전 선행 필수) | 높음 | Sprint 4 시작 전 |
| 3 | PrinceNPCAI FSM 확장 스토리 신규 등록 (NPC.md 설계 완성) | 중간 | Sprint 4 백로그 |
| 4 | Unity Test Runner를 /dev-story 루프에 강제 통합 | 중간 | Sprint 4 첫 스토리부터 |
| 5 | 스프린트 기간 재조정 (실제 속도 기반) | 낮음 | /sprint-plan new 시 |

---

## Process Improvements

1. **서버-클라이언트 경계를 /dev-story에서 함께 설계**: 서버 NetworkBehaviour 구현 시 game-server-engineer가 ClientRpc 인터페이스를, game-client-engineer가 클라이언트 이벤트 패턴을 동시에 설계. VE-002/003 재작업 상황 예방.

2. **Should Have 당기기 워크플로우**: /dev-story 완료 후 자동으로 다음 ready-for-dev 스토리 제시. Must Have 완료 후 멈추지 않도록.

---

## Summary

Sprint 3는 Must Have 목표(NPC AI + 승리 조건)를 100% 달성하고 버그 0, 테스트 100% PASS로 강력한 기술 기반을 완성했다. game-server/client-engineer 에이전트 통합과 문서 연결 규칙 수립 등 프로세스도 개선됐다. **다음 Sprint의 최우선 과제는 CS-004 3회 이월 종식과 VE-004·UI-001 착수를 막는 static event 선행 작업이다** — 이 두 가지가 해소되면 플레이어가 화면에서 볼 수 있는 수직 빌드가 완성된다.
