# Retrospective: Sprint 6

**Period**: 2026-05-30 ~ 2026-05-31 (실질 작업일)  
**Generated**: 2026-05-31  
**Sprint Goal**: MVP Layer 5(UI) 완성 + Production → Polish 전환 게이트 통과

---

## Metrics

| Metric | Planned | Actual | Delta |
|--------|---------|--------|-------|
| Must Have 스토리 | 5 | 3 완료 / 1 부분 / 1 FAIL | -2 |
| Should Have 스토리 | 2 | 1 완료 / 1 미완 | -1 |
| 완료율 (Must Have) | 100% | 60% | -40% |
| 테스트 (PASS) | 228+ | 236/236 | +8 |
| S1/S2 버그 | 0 | 0 | 0 |
| 미계획 추가 태스크 | 0 | 1 (SCENE-001) | +1 |
| TODO/FIXME/HACK | ≤20 | 17 | -1 |

---

## Velocity Trend

| Sprint | Must Have 완료 | 완료율 | 비고 |
|--------|--------------|--------|------|
| Sprint 4 | 4/4 | 100% | |
| Sprint 5 | 3/3 | 100% | |
| Sprint 6 | 3/5 | 60% | PLAY-001 부분, GATE-001 FAIL |

**트렌드**: 감소 — 코드 스토리는 100% 완료, 플레이테스트+게이트 프로세스 스토리 미달.

---

## What Went Well

- **코드 스토리 당일 완료**: TECH-004, UI-002, UI-003 모두 2026-05-30 하루에 완료. 236/236 PASS.
- **SCENE-001 미계획 추가 성공**: DevScene UI Canvas 통합이 계획에 없었으나 신속하게 완료.
- **게이트 체크 디렉터 패널 가치**: CD의 NPC 군중 미성립 발견, TD의 ADR-003 drift 발견 — 실제 기술·창작 블로커를 정량적으로 포착.
- **QA 에이전트 분리 정책 즉시 개선**: 사용자 피드백으로 game-qa/engine-qa 역할 즉시 명확화.

---

## What Went Poorly

- **GATE-001 FAIL (두 번째)**: 블로커(NPC 프리팹, DisguiseSystem, ADR drift)가 해소되지 않은 상태에서 게이트 진입.
- **PLAY-001 정의 불명확**: "통합 플레이테스트" 기준(1인 Editor vs. 다인+NPC 실측) 미명세.
- **systems-index.md 오표기**: DisguiseSystem/CivilianNPCAI ✅ 표기 → 구현 없음. 문서-코드 drift.
- **플레이테스트 4회 연속 이월**: Sprint 3→4→5→6, 다인 세션 단 한 번도 미실행.

---

## Blockers Encountered

| 블로커 | 지속 | 해소 | 재발 방지 |
|--------|------|------|-----------|
| NPC 프리팹 없음 | Sprint 6 | Sprint 7 스토리 | systems-index 주기 동기화 |
| NpcPlacementConfig ADR-003 drift | Sprint 6 | CivilianPerZone=1 수정 ✅ | config 기본값 ADR과 정렬 |
| 성능 베이스라인 0건 | Sprint 6~현재 | Sprint 7 Profiler 캡처 | Polish 게이트 전 실측 필수 |

---

## Previous Action Items Follow-Up

| Sprint 5 액션 | 상태 | 비고 |
|---------------|------|------|
| 플레이테스트 세션 1회 실행 | ⚠️ 부분 | Editor 1인만 — 다인+NPC 미실행 |
| UI-002 의존 API 선행 구현 | ✅ | TECH-004 Day 1 완료 |
| GameOverUI 프리팹 확인 | ✅ | VERIFY-001 완료 |
| 어셈블리 테스트 체크리스트 | ✅ | AssemblyInfo 이미 설정 확인 |

---

## Action Items for Next Iteration

| # | Action | 우선순위 | 마감 |
|---|--------|---------|------|
| 1 | DisguiseSystem MVP + NPC 프리팹 3종 — 게이트 B1 블로커 | High | Sprint 7 Day 1~2 |
| 2 | Unity Profiler 1회 캡처 — MVP config로 Host 플레이 | High | Sprint 7 Day 1 |
| 3 | 다인+NPC 플레이테스트 1회 — 2인 이상 세션, DoD 필수 | High | Sprint 7 내 |
| 4 | "플레이테스트 기준" story AC에 명문화 | Medium | Sprint 7 계획 시 |
| 5 | systems-index.md 주기 동기화 — /story-done 체크에 포함 | Low | coordination-rules 추가 |

---

## Summary

Sprint 6는 코드 레이어를 하루 만에 완벽 완료했으나, 게이트 통과에 필요한 NPC 군중·위장 시스템 미구현이 드러나며 목표(Production→Polish 전환)를 달성하지 못했다. **"코드 작동"과 "게임 경험 성립"은 다르다.** DisguiseSystem/NPC 프리팹은 Sprint 7의 0순위 스토리다.
