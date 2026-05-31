# Sprint 3 — 2026-06-09 to 2026-06-22

## Sprint Goal
NPC AI 완성 + 승리 조건 구현 + UI 기반 구축 — 처음부터 끝까지 플레이 가능한 수직 빌드 달성

## Capacity
- 총 기간: 10 working days
- 버퍼 20%: 8h 예약
- **사용 가능: 32h**

## Tasks

### Must Have (Critical Path) — 16h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| TECH-001 | _DevScene 기본 씬 구성 | Technical | 2h | Sprint 2 시스템 ✓ | VisionSystem·StaminaSystem·NetworkManager 배치, Play Mode 테스트 진입 가능 |
| GS-007 | AssassinNPCAI | Integration | 4h | SuspicionSystem ✓ | IDLE→CHASE→ATTACK→RETURN FSM, NavMeshAgent 추적, chaseAbandonDistance 이탈 시 RETURN, 처치 보상 드롭 |
| GS-008 | PrinceNPCAI | Logic | 2h | Foundation ✓, NPCManager ✓ | 무적 플래그(대관식 전), OnCoronationStarted 활성화, 왕좌 진입 플레이어 공격, 처치 시 ThroneZone 개방 이벤트 |
| VE-001 | CoronationTrigger | Integration | 2h | GS-008, SessionTimeManager ✓ | 성문 개방·왕자 활성화·ThroneZone 활성화·전체 알림 ClientRpc |
| VE-002 | ThroneZoneManager & RoyalGaugeSystem | Logic | 3h | VE-001 | 게이지 1초당 1 상승, 이탈 즉시 0 초기화 + 누적 포인트 적립, 120 도달 시 VictoryManager 이벤트 |
| VE-003 | VictoryManager | Logic | 3h | VE-002, GameStateManager ✓ | 게이지 풀·12분 타임아웃·생존자 1명 3가지 승리 조건, GameStateManager.GameOver 전환 |

### Should Have — 7h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| CS-004 | WorldDropItem NetworkVariable 전환 | Technical | 1h | GS-006 ✓ | WorldDropItem.Item NetworkVariable로 전환, 클라이언트 아이템 타입 동기화 |
| VE-004 | RoyalGaugeVisibility | Visual/Feel | 2h | VE-002 | World Space Canvas 머리 위 게이지, 영역 밖 플레이어에게도 가시, 게이지 0 시 숨김 |
| UI-001 | HUDManager | UI | 2h | StaminaSystem ✓, CurrencySystem ✓ | 스태미나 바, 금화, 복장·무기 아이콘, 생존 X/20 표시 |
| UI-004 | DayNightUI | Visual/Feel | 2h | SessionTimeManager ✓ | 낮→밤 화면 점진적 어두워짐, 대관식 전체 알림 연출 |

### Nice to Have — 4h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| UI-002 | InteractionUI | UI | 2h | JobInteraction ✓, GeneralInteraction ✓ | 스킬체크 게이지·홀드 게이지 표시, 입력 이탈 시 초기화 |
| UI-005 | GameOverUI | UI | 2h | PlayerManager ✓, VE-003 | 사망 통계, 로비 복귀 버튼 즉시 활성화 |

## 실행 순서 (의존성 기준)
```
Layer 0 (병렬):  TECH-001 _DevScene,  GS-007 AssassinNPCAI,  GS-008 PrinceNPCAI,
                 UI-001 HUDManager,   UI-004 DayNightUI,     CS-004 WorldDropItem
Layer 1 (GS-008 완료 후): VE-001 CoronationTrigger
Layer 2 (VE-001 완료 후): VE-002 ThroneZoneManager & RoyalGaugeSystem
Layer 3 (VE-002 완료 후): VE-003 VictoryManager,  VE-004 RoyalGaugeVisibility
                           UI-002 InteractionUI,   UI-005 GameOverUI (언제든)
```

## Carryover from Sprint 2
| Task | 이월 이유 | 새 우선순위 |
|------|----------|------------|
| CS-004 WorldDropItem NetworkVariable | Sprint 2 Advisory 미해소 | Should Have |
| GS-003 렌더링 재검증 (TC-GS003-2/5/9) | FogOfWarRenderFeature stub | Advisory — UI-004 DayNightUI 범위에서 처리 |

## Risks
| Risk | 확률 | 영향 | Mitigation |
|------|------|------|------------|
| GS-007 NavMeshAgent — NavMesh bake 선행 필요 | 중 | 중 | TECH-001 _DevScene에 NavMeshSurface 포함 |
| VE-002 Update() 루프 — 20명 동시 zone 진입 시 ClientRpc 스파이크 | 저 | 중 | _inZone 루프 주기 0.5s 스로틀링 검토 |
| UI 씬 setup — 실제 렌더링 없이 UI 테스트 제한 | 중 | 중 | TECH-001 DevScene + Manual QA 증거로 보완 |

## Dependencies on External Factors
- NavMesh bake: _DevScene에 NavMeshSurface 배치 필요 (TECH-001 완료 후 GS-007 진행)
- Steam SDR 미연동 — `#if !STEAM_BUILD` 조건부 컴파일 유지

## Definition of Done for this Sprint
- [ ] Must Have 6개 완료 (TECH-001 포함)
- [ ] Unity Test Runner를 각 Logic·Integration 스토리 /story-done 직전에 실행 — PASS 확인 후 완료 처리
- [ ] CS-004 Advisory 해소 — WorldDropItem NetworkVariable 전환 완료
- [ ] _DevScene 생성 — Play Mode 테스트 진입 가능
- [ ] QA 플랜 존재 (`production/qa/qa-plan-sprint-3-*.md`)
- [ ] Smoke check PASS
- [ ] QA sign-off: APPROVED 또는 APPROVED WITH CONDITIONS
- [ ] S1/S2 버그 없음
