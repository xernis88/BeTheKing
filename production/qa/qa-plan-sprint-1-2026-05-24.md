# QA Plan — Sprint 1
**Date**: 2026-05-24
**Sprint**: Sprint 1 — Foundation + Core Services
**Scope**: Must Have 5개 스토리

---

## Scope

| Story | Type | 자동화 테스트 | 수동 QA |
|-------|------|--------------|---------|
| F-004 Host Migration | Integration | `tests/integration/foundation/host_migration_test.cs` (7 NUnit) | PT-1: Host 이탈 시나리오 |
| CS-001 PlayerSpawnIdentity | Integration | `tests/integration/core/player_spawn_identity_test.cs` (8 NUnit) | PT-2: 스폰 분산 |
| CS-002 MapZoneGate | Integration | `tests/integration/core/map_zone_gate_test.cs` (6 NUnit) | OnNetworkSpawn 체인 확인 |
| CS-003 NpcPoolPlacement | Integration | `tests/integration/core/npc_pool_placement_test.cs` (7 NUnit) | PT-2, PT-3: 배치+성능 |
| CS-004 LootDrop | Integration | `tests/integration/core/loot_drop_test.cs` (9 NUnit) | PT-4: 드롭 e2e |

**Out of Scope**: GS-001, PE-001, PE-004 (backlog), NPC AI, DisguiseSystem, Steam 통합

---

## Entry Criteria

- [x] 모든 Must Have 스토리 Status: done
- [ ] Smoke check 리포트 존재 (`production/qa/smoke-*.md`) — **UNKNOWN (미실행)**
- [x] 자동화 테스트 파일 5개 존재 확인
- [ ] 빌드 안정성 확인 (실런타임 크래시 없음)

> ⚠️ Smoke check 미실행 상태. UNKNOWN 처리로 QA 계속 진행. 다음 sprint 전 `/smoke-check` 실행 권장.

---

## Exit Criteria

- 자동화 NUnit 테스트 전체 PASS (37개)
- 수동 플레이테스트 PT-1~PT-4 결과 기록
- 모든 S1/S2 버그 해결 또는 다음 sprint 이월 문서화
- Sign-off 리포트 작성

---

## Automated Test Requirements

| 파일 | 테스트 수 | 커버 AC |
|------|----------|---------|
| `host_migration_test.cs` | 7 NUnit | F-004 AC-3~5 |
| `player_spawn_identity_test.cs` | 8 NUnit | CS-001 AC-1~3 |
| `map_zone_gate_test.cs` | 6 NUnit | CS-002 AC-1~5 |
| `npc_pool_placement_test.cs` | 7 NUnit | CS-003 AC-1~3, AC-5 |
| `loot_drop_test.cs` | 9 NUnit | CS-004 AC-2~3 |

---

## Manual QA Scope — 플레이테스트 시나리오

### PT-1: Host Migration (F-004)
**환경**: Editor, 5 클라이언트 (Host + 4 clients)
- AC-1: Host 이탈 → 60초 이내 새 Host 선정 확인
- AC-2: 세션 시간(낮/밤 사이클) 연속성 확인
- 4 플레이테스트 시나리오 (`host_migration_test.cs` 코멘트 참조)

### PT-2: 스폰 + NPC 분산 (CS-001 + CS-003)
**환경**: Editor, 최대 클라이언트 (봇 허용)
- CS-001 AC-4: 4구역에 균등 분산 스폰 (구역당 4~6명)
- CS-003 AC-1~3: 일반 NPC ~70명 / 자객 8~10마리 / 왕자 비활성 확인

### PT-3: 성능 Baseline (CS-003 AC-6)
**환경**: Editor + Unity Profiler
- NPC 80마리 + 플레이어 20명 씬에서 60fps 유지 확인
- Profiler 스크린샷 → `production/qa/evidence/sprint-1/PT-3-profiler.png`

### PT-4: 루트 드롭 e2e (CS-004)
**환경**: Editor, 2~3 클라이언트
- AC-1: 사망 → WorldDropItem 생성 확인
- AC-4: 게임 시작 → 상자 위치에 아이템 배치 확인
- AC-5: 클라이언트 A/B 화면에서 동일 위치 아이템 확인
