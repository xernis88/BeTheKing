# Gate Check: Production → Polish (최종 통과)

**날짜**: 2026-05-31  
**판정**: **CONCERNS → PASS** (사용자 승인, stage.txt 갱신)  
**이전 판정**: FAIL (2026-05-31 오전, 블로커 3건)

---

## 블로커 해소 경과

| 블로커 | 해소 방법 | 커밋 |
|--------|---------|------|
| B1. NPC 군중/위장 미성립 | POLISH-001+002 구현, PLAY-002 RUN4 LGTM | dbf41d2, f44b392 |
| B2. NpcPlacementConfig ADR-003 위반 | CivilianPerZone=17→1 | 82def00 |
| B3. 성능 베이스라인 없음 | Profiler 캡처 (avg 335 FPS / 3.02ms) | 426422e |

## 추가 수정 (engine-qa-reviewer 발견)

| 이슈 | 수정 | 커밋 |
|------|------|------|
| NpcPlacementConfig 미연결 | NpcPlacementConfig.asset 생성 + 연결 | 426422e |
| NavMesh 미베이크 | NavMeshSurface.BuildNavMesh() | 426422e |
| CivilianNpc missing script | 별도 파일 분리 + 프리팹 재연결 | b93ae84 |
| DontDestroyOnLoad 비루트 | transform.root 수정 (7개 파일) | d331b8b |
| PlayerManager ROOT-006 | ConnectedClientsIds NGO 직접 사용 | a61c324 |
| npc_pool_placement_test drift | MVP config(=1) 기준으로 수정 | (현재) |

## 디렉터 패널 판정

| 디렉터 | 이전 | 이번 |
|--------|------|------|
| Creative Director | NOT READY | **CONCERNS** ↑ |
| Technical Director | NOT READY | **CONCERNS** ↑ |
| Producer | CONCERNS | CONCERNS |
| Art Director | CONCERNS | CONCERNS |

## Polish 진입 후 Sprint 7 처리 조건

1. 🔴 Fun hypothesis 사람 플레이테스트 1회 (CD exit-블로커)
2. 🔴 design/art/art-bible.md 최소판 (에셋 조달 전)
3. 🟡 design/ux/hud.md (UX-001)
4. 🟡 PLAY-003 신원 은폐 실측 2인 세션
5. 🟢 플레이테스트 3/3 도달

## 단계 갱신

`production/stage.txt` → **Polish** (2026-05-31 사용자 승인)
