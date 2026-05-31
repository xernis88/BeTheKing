# Sprint 1 — 2026-05-24 to 2026-06-06

## Sprint Goal
Foundation 완성 + Core Services 전체 구현 — 플레이어 스폰, 맵 구조, NPC 풀, 루트 드롭까지 게임 기반 인프라 완성

## Capacity
- 총 기간: 2주 (10 working days)
- 유효 개발 시간: ~40h (4h/day 기준)
- 버퍼 20%: 8h 예약
- **사용 가능: 32h**

## Tasks

### Must Have (Critical Path) — 18h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| F-004 | Host Migration | Integration | 4h | Foundation 001-003 ✓ | HostMigration.cs — 호스트 이탈 시 자동 마이그레이션, 재접속 30초 대기 |
| CS-001 | PlayerSpawnIdentity | Integration | 4h | F-004 | 스폰 위치 배정, 직업 할당, `_identityMap` 격리 |
| CS-002 | MapZoneGate | Integration | 3h | CS-001 | 5구역 경계 trigger, 구역별 입장 제한 |
| CS-003 | NpcPoolPlacement | Integration | 4h | CS-001 | ObjectPool<T> — 일반NPC 70, 자객 10, 왕자 1 배치 |
| CS-004 | LootDrop | Integration | 3h | CS-003 | 사망 시 금화 드롭 확률 처리 |

### Should Have — 6h
| ID | Task | Type | Est. | Dependencies | Acceptance Criteria |
|----|------|------|------|--------------|---------------------|
| GS-001 | StaminaSystem | Logic | 2h | 없음 (순수 로직) | 스태미나 100, 소모/5초 비소모 후 자동회복 unit test pass |
| PE-001 | CurrencySystem | Logic | 2h | 없음 (순수 로직) | 금화 획득/소비 unit test pass |
| PE-004 | WeaponSystem | Logic | 2h | 없음 (순수 로직) | 4종 무기 데이터, 장착/해제 unit test pass |

### Nice to Have
없음 — Sprint 1은 기반 인프라 집중

## Carryover from Previous Sprint
없음 (첫 스프린트)

## Risks
| Risk | Prob | Impact | Mitigation |
|------|------|--------|------------|
| NGO 2.3.2 NetworkVariable 최적화 API 변경 | 중 | 고 | context7로 NGO 공식 docs 선 확인 후 구현 |
| `_identityMap` 서버 전용 격리 누락 | 중 | 고 | `if (!IsServer) return` 가드 코드 리뷰 필수 |
| HostMigration 테스트 환경 구성 복잡도 | 저 | 중 | 2클라이언트 로컬 테스트 — integration test 문서화 |

## Dependencies on External Factors
- Steam SDR / FacePunch.Steamworks — 로컬 테스트 시 `#if !STEAM_BUILD` 조건부 컴파일 필요

## Definition of Done for this Sprint
- [ ] All Must Have tasks completed
- [ ] All tasks pass acceptance criteria
- [ ] QA plan exists (`production/qa/qa-plan-sprint-001.md`)
- [ ] Logic 스토리 (GS-001, PE-001, PE-004) unit test pass
- [ ] Integration 스토리 integration test 또는 playtest 기록 (`production/qa/evidence/`)
- [ ] 서버 권위 패턴 (`if (!IsServer) return`) 전 스크립트 준수
- [ ] Smoke check passed (`/smoke-check sprint`)
- [ ] No S1 or S2 bugs in delivered features
- [ ] Design documents updated for any deviations
- [ ] Code reviewed and merged
