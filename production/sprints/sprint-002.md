# Sprint 2 — 2026-05-26 to 2026-06-08

## Sprint Goal
Gameplay 핵심 루프 구현 — 스태미나·이동·의심 시스템으로 플레이어가 행동하고 탐지되는 기본 게임플레이 흐름 완성

## Capacity
- 총 기간: 10 working days
- 버퍼 20%: 8h 예약
- **사용 가능: 32h**

## Tasks

### Must Have (Critical Path) — 14h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| GS-001 | StaminaSystem | Logic | 2h | 없음 | 스태미나 소모/회복(5초 딜레이), 0에서 행동 차단 |
| PE-001 | CurrencySystem | Logic | 2h | 없음 | 서버 전용 금화 관리, ServerRpc 경유만 허용 |
| PE-004 | WeaponSystem | Logic | 2h | 없음 | 4종 무기 ScriptableObject, 등급별 공격력 차이 |
| GS-002 | MovementSystem & FootprintSystem | Integration | 3h | GS-001 | 달리기↔걷기 자동 전환, 발자국 30초 소멸 |
| GS-004 | SuspicionSystem | Integration | 3h | 없음 | 수상행동 반경 내 관찰자 전파, 자객 NPC 연동 |
| GS-006 | GeneralInteractionSystem | Integration | 2h | GS-004 | 홀드 게이지 2초, SuspicionSystem.Report() 연동 + CS-004 WorldDropItem NetworkVariable 전환 |

### Should Have — 11h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| PE-002 | LevelSystem | Logic | 3h | PE-001, CS-001 | 일 1회 레벨업 제한, SessionTimeManager 연동 |
| GS-005 | JobInteractionSystem | Logic | 4h | GS-004, PE-001 | 스킬체크 미니게임, 직업 일치 시 보상 지급 |
| GS-003 | VisionSystem & LanternSystem | Visual/Feel | 4h | CS-002 | URP FOW 쉐이더, 낮/밤 시야 전환 (MEDIUM risk) |

### Nice to Have — 4h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| PE-003 | TraitTreeSystem | Integration | 4h | GS-002, PE-001 | 특성 포인트 3방향 투자, FootprintSystem 연동 |

## Carryover from Previous Sprint
| Task | 이월 이유 | 새 우선순위 |
|------|----------|------------|
| GS-001 StaminaSystem | Sprint 1 Should Have 미착수 | Must Have 승격 |
| PE-001 CurrencySystem | Sprint 1 Should Have 미착수 | Must Have 승격 |
| PE-004 WeaponSystem | Sprint 1 Should Have 미착수 | Must Have 승격 |

## 실행 순서 (의존성 기준)
```
Layer 0 (병렬 가능): GS-001, PE-001, PE-004
Layer 1 (Layer 0 완료 후): GS-002 (→GS-001), GS-004, PE-002 (→PE-001)
Layer 2 (Layer 1 완료 후): GS-006 (→GS-004), GS-005 (→GS-004+PE-001), GS-003, PE-003 (→GS-002)
```

## Risks
| Risk | 확률 | 영향 | Mitigation |
|------|------|------|------------|
| GS-003 URP FOW 쉐이더 복잡도 | 중 | 중 | Should Have 유지 — 블록 시 Sprint 3 이월 |
| GS-005 스킬체크 UI 타이밍 판정 | 중 | 중 | 서버 확정 타이밍, 클라이언트는 시각 효과만 |
| CS-004 WorldDropItem NetworkVariable 전환 | 저 | 중 | GS-006 스토리 내에서 Advisory 해소 |

## Dependencies on External Factors
- SessionTimeManager (Sprint 1 완료 ✅) — PE-002, GS-003 의존
- SuspicionSystem (이번 스프린트 GS-004) — GS-005, GS-006 의존
- Steam SDR 미연동 — #if !STEAM_BUILD 조건부 컴파일 유지

## Definition of Done for this Sprint
- [ ] Must Have 6개 완료
- [ ] 모든 Logic 스토리 unit test PASS (Unity Test Runner 직접 실행 확인)
- [ ] 모든 Integration 스토리 integration test 또는 playtest 기록
- [ ] QA 플랜 존재 (`production/qa/qa-plan-sprint-2-*.md`)
- [ ] Smoke check PASS (`/smoke-check sprint`)
- [ ] QA sign-off: APPROVED 또는 APPROVED WITH CONDITIONS
- [ ] CS-004 Advisory — WorldDropItem NetworkVariable 전환 해소
- [ ] S1/S2 버그 없음
- [ ] 코드 리뷰 완료
