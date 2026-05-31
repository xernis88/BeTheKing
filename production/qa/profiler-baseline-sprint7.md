# Profiler Baseline — Sprint 7 (재실행 #3 — 최종)

**날짜**: 2026-05-31
**빌드**: BeTheKing Sprint 7 (POLISH-001+002 완료)
**씬**: _DevScene
**Config**: CivilianPerZone=1, AssassinPerZone=1 (MVP ≤5 per zone, ADR-003 준수)
**측정 도구**: MCP for Unity — execute_code (Time.deltaTime 3회) + read_console
**Unity**: 6.3 LTS, URP
**실행**: Host Mode (Editor), Lobby→Loading→InGame 2단계 전환

## 런타임 검증
| 항목 | 결과 |
|------|------|
| Play Mode + Host 시작 | **PASS** — IsHost=True, IsListening=True |
| InGame 전환 | **PASS** (Loading→InGame 2단계 정상) |
| NPC 스폰 수 | **Civilian=4, NavMeshAgent=8 (PASS)** — 검증 타입 정정 후 (아래 WATCH) |
| NavMesh 탑승 | **8/8 agents onNavMesh (PASS)** — hasPath=3, moving=3 |
| SetDestination 에러 | **없음 (PASS)** — ROOT-003 해소 확인 |
| S1/S2 콘솔 에러 | **없음 (PASS)** — NavMesh 관련 에러 0건 |

## 성능 베이스라인 (MVP, NPC 8마리)
| 메트릭 | 측정 1 | 측정 2 | 측정 3 | 평균 | 예산 | 판정 |
|--------|--------|--------|--------|------|------|------|
| FPS | 378.6 | 333.5 | 292.3 | ~334.8 | 60+ | ✅ |
| Frame Time | 2.64ms | 3.00ms | 3.42ms | ~3.02ms | ≤16.67ms | ✅ |

**측정 노이즈 주의**: 단일 프레임 `Time.deltaTime` 기반이라 MCP 호출 간 GC/콘솔 오버헤드로
변동이 있으나, 3회 모두 dt ≤ 3.42ms로 16.67ms 예산 대비 ~5배 여유. NavMesh 에러 로깅이
제거되어 재실행 #2 대비 변동폭이 크게 줄고 값이 안정화됨(이전 3.2~5.8ms → 2.6~3.4ms).

## ADR-003 MVP 검증
- NPC 총 수: 8마리 (Civilian×4 + Assassin×4) — 확장 임계값 15 미만 ✅
- 개별 MonoBehaviour.Update() 허용 조건: **충족** (≤15 NPC, 총 프레임타임 예산 내 ~3ms ≤ 16.67ms)
- NavMesh 정상 베이크로 NPC 3마리 활성 pathfinding(hasPath=3, moving=3) — AI 부하 대표성 확보

---

# QA 근본 원인 분석 — 회귀 검증

## ROOT-001 (이전 BLOCKING) — **CLOSED ✅**
NpcPlacementConfig.asset 생성 + NPCManager 연결 확인. NPC 8마리 정상 스폰으로 회귀 없음 재확인.

## ROOT-003 (이전 BLOCKING — NavMesh 미베이크) — **CLOSED ✅**
**해소 확인**: 8/8 NavMeshAgent `isOnNavMesh=true`. SetDestination/GetRemainingDistance 에러
콘솔에서 완전히 사라짐(0건). NPC 3마리가 활성 경로 보유·이동 중(hasPath=3, moving=3) →
정상 pathfinding 수행. NavMeshSurface.BuildNavMesh() 베이크가 런타임에 반영됨.

## ROOT-004 (ADVISORY) — HUDManager._jobIconRegistry 미할당 (미수정, 이월 유지)
**Category**: NullReference (ValidateInspectorFields로 graceful degradation 중)
**Evidence**: 콘솔 `[HUDManager] _jobIconRegistry가 Inspector에 연결되지 않았습니다.` (1회, Awake)
**영향**: 크래시 없음. JobIcon 표시만 누락. NPC/NavMesh/성능과 무관.
**담당 전달**: game-client-engineer — _DevScene HUDManager에 JobIconRegistry 에셋 할당.
**QA_Checklist candidate**: No — 이미 ValidateInspectorFields 패턴으로 방어됨.

## [WATCH] 검증 스크립트 타입 경로 불일치 (이번에도 재현 — 오탐 방지)
**측정 코드 함정**: 명세 검증 코드의 `BeTheKing.CoreServices.CivilianNpc` 타입은 **존재하지 않음**.
실제 컴포넌트는 `BeTheKing.GameplaySystems.CivilianNPCAI` / `AssassinNPCAI`.
이 때문에 1차 쿼리에서 `CivilianNpc=0`으로 **잘못 보고**됐으나, 실제로는 4마리 정상 스폰.
NetworkObject GameObject 이름("CivilianNpc")과 컴포넌트 타입명이 다른 점이 반복 혼동 원인.
- 올바른 검증 타입: Civilian = `BeTheKing.GameplaySystems.CivilianNPCAI`,
  Assassin = `BeTheKing.GameplaySystems.AssassinNPCAI`
- 검증 시 NetworkObject 이름이 아닌 실제 컴포넌트 FullName으로 확인할 것.
**QA_Checklist candidate**: Yes — 이미 #2에서 등록 후보. NPC 타입은 GameplaySystems 네임스페이스.

## 신원 은폐 원칙 점검
- NPC 스폰/AI에서 클라이언트 RPC로 역할·신원 정보 누출 경로 이번 실행에서 미발견.

---

## 판정
**LGTM**

- ROOT-001 (이전 BLOCKING): **CLOSED** ✅
- ROOT-003 (이전 BLOCKING, NavMesh): **CLOSED** ✅ — SetDestination 에러 0건, 8/8 onNavMesh
- ROOT-004 (ADVISORY): HUDManager 참조 미할당 — 비블로킹, game-client-engineer 이월
- 성능: 평균 ~3.02ms (예산 16.67ms의 18%), FPS ~335. 예산 내 안정.
- ADR-003 MVP 조건 충족 (NPC 8 ≤ 15, 개별 Update() 허용 범위).

**BLOCKING 0건. PROF-001 런타임 검증 통과.**

## 잔여 액션 (비블로킹)
1. game-client-engineer: ROOT-004 — _DevScene HUDManager._jobIconRegistry 할당
2. 명세 검증 스크립트 타입명을 GameplaySystems.CivilianNPCAI/AssassinNPCAI로 정정 (재발 방지)
