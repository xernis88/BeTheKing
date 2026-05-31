# BeTheKing — NPC 행동 설계서

> 각 NPC의 FSM 상태, 트리거 조건, 행동 규칙을 기록.
> GDD(`design/gdd/02-gameplay-systems.md`)의 요약 설명과 달리 **구현 수준의 상세 규칙**을 다룬다.

---

## 1. 자객 NPC (AssassinNPC)

### 개요
왕비가 풀어놓은 암살단. 평소 일반 NPC로 위장. 플레이어의 수상 행동 감지 시 추적·암습.

### FSM 상태

```
IDLE → CHASE → ATTACK → RETURN → IDLE
```

| 상태 | 조건 | 행동 |
|------|------|------|
| **IDLE** | 기본 상태 | 일반 NPC와 동일한 웨이포인트 배회 (외형 구별 불가) |
| **CHASE** | SuspicionSystem에서 수상 행동 감지됨 | NavMeshAgent로 타겟 추적. chaseAbandonDistance(20f) 이상 이탈 시 → RETURN |
| **ATTACK** | 타겟이 attackRange(2f) 이내 | 타겟 후방으로 이동 후 암습 공격 |
| **RETURN** | 타겟 이탈 or 타겟 사망 | 스폰 위치로 복귀. 스폰 위치 1유닛 이내 도달 시 → IDLE |

### 규칙
- 서버 권위: `if (!IsServer) return` 가드로 모든 FSM 서버 전용 실행
- CHASE 중 두 번째 감지 이벤트 → 무시 (`if (_state != State.Idle) return`)
- 처치 시 돈+경험치 드롭 (`NetworkObject.Spawn`)
- **시야 적용**: VisionSystem 낮/밤 시야값 동일하게 적용

### 구현 참조
- `BeTheKing/Assets/Scripts/GameplaySystems/AssassinNPCAI.cs`
- 관련 스토리: `production/epics/epic-gameplay-systems/story-007-assassin-npc-ai.md`
- **미구현**: `UpdateIdle()` 위장 배회 행동 → CivilianNpc 구현 후 연동 (GS-007 AC-4 DEFERRED)

---

## 2. 왕자 NPC (PrinceNPC) — 보스

### 개요
3일차 대관식 이후 성 내부 왕좌에 등장하는 보스 NPC.
왕좌 영역을 지키며, 처치 시 왕좌 영역이 완전 개방됨.

### 핵심 설계 원칙
- **왕좌는 왕자의 영역**: 플레이어가 왕좌 근처까지 접근하면 공격, 멀어지면 왕좌 주변 배회
- **한 번 일어선 후에는 다시 앉지 않음**: SEATED는 일회성 초기 상태
- **두 가지 반응 반경**: 탐지 반경(ThroneZone 외부 경계) vs 공격 반경(왕좌 근처)

### 반경 정의

| 반경 | 기준 | 설명 |
|------|------|------|
| `ThroneZoneRadius` | ThroneZone 외부 경계 | 왕좌 게이지가 쌓이는 영역 (GDD §4 기준: TBD, 약 10~15유닛). **이 경계 진입 = 신원 공개 + 게이지 시작** |
| `PrinceAttackRange` | 왕좌 중심 기준 더 작은 반경 | 왕자가 실제로 추적·공격하는 거리. ThroneZoneRadius보다 작음 (TBD) |
| `PatrolRadius` | 왕좌 중심 기준 | 왕자가 배회하는 범위 (PrinceAttackRange 이하) |

> **중요**: `ThroneZoneRadius` 끝 테두리까지 온 플레이어는 게이지만 쌓음.
> `PrinceAttackRange` 이내로 들어온 플레이어만 왕자가 추적·공격.

### FSM 상태

```
(대관식 전: 비활성)
      ↓
OnCoronationStarted
      ↓
   SEATED ──── 첫 플레이어 ThroneZone 진입 ────→ RISING
      ↑                                              ↓
      │                                     애니메이션 완료
      │                                              ↓
      │          플레이어 PrinceAttackRange 진입 → CHASE
      │         /                                    ↑
   RETURN ←── 플레이어 ThroneZone 이탈           PATROL ←─┐
      │                                              │      │
      └──────── 왕좌 복귀 완료 ────────────────────→┘      │
                                                     └──────┘
                                                  (배회 루프)
```

| 상태 | 진입 조건 | 행동 | 다음 상태 전환 |
|------|----------|------|--------------|
| **SEATED** | OnCoronationStarted 이후 초기 상태 | 왕좌에 앉는 애니메이션 재생. 정지 대기. **피해 무시(무적)** | 첫 플레이어가 ThroneZone 진입 → RISING |
| **RISING** | ThroneZone에 플레이어 첫 진입 감지 | 일어나는 애니메이션 재생. **애니메이션 완료까지 무적**. NavMeshAgent 비활성. | 애니메이션 완료 → PATROL |
| **PATROL** | RISING 완료 or RETURN 완료 | 왕좌 중심 PatrolRadius 내 무작위 웨이포인트 배회. | 플레이어가 PrinceAttackRange 이내 진입 → CHASE |
| **CHASE** | 플레이어가 PrinceAttackRange 이내 | NavMeshAgent로 타겟 추적. 공격 사거리 내 → 공격. | 타겟이 ThroneZone 밖으로 이탈 → RETURN. 타겟 사망 → PATROL |
| **RETURN** | 타겟이 ThroneZone 이탈 | 왕좌 중심 위치로 복귀. | 왕좌 근처(PatrolRadius) 도달 → PATROL |

### 무적 규칙 요약
- **SEATED**: 항상 무적 (대관식 전 접근 대비)
- **RISING**: 항상 무적 (일어나는 애니메이션 완료까지)
- **PATROL / CHASE / RETURN**: 피해 적용됨

### 사망 처리
- `OnDeath()` → `ThroneZone.OpenFully()` → ThroneZone 완전 개방 이벤트 발행
- 왕자 처치 = 왕좌 게이지 쌓기가 훨씬 유리해짐 (경쟁자 없이 쌓기 가능)
- 왕자 사망 후 ThroneZone에 들어오는 플레이어는 왕자 방해 없이 게이지 누적

### 탐지 방식
- ThroneZone 진입 감지: `ThroneZoneManager.OnPlayerEnterThrone(playerId)` 이벤트 구독
- CHASE 타겟 선정: ThroneZone 내 첫 진입 플레이어 (또는 PrinceAttackRange 내 가장 가까운 플레이어)
- 서버 권위: 모든 FSM 서버 전용 실행

### 구현 현황 (2026-05-27 기준)
- **구현됨** (GS-008 Complete): 무적 플래그, OnCoronationStarted 활성화, 기본 CHASE+ATTACK, OnDeath 개방
- **미구현**: SEATED 앉기 애니메이션, RISING 상태(일어나기 + 무적), PATROL 배회, RETURN 상태
- **후속 스토리 필요**: PrinceNPCAI FSM 확장 (SEATED/RISING/PATROL/RETURN 구현)

### 구현 참조
- `BeTheKing/Assets/Scripts/GameplaySystems/PrinceNPCAI.cs`
- 관련 스토리: `production/epics/epic-gameplay-systems/story-008-prince-npc-ai.md`

---

## 3. 일반 NPC (CivilianNPC)

> 현재 미구현. AssassinNPC IDLE 위장 행동의 전제 시스템.

### 예정 행동
- 직업별 웨이포인트 배회
- 플레이어와 동일 외형 — 구별 불가
- AssassinNPC IDLE이 이 행동을 그대로 복사하여 위장

---

## 변경 이력

| 날짜 | 내용 |
|------|------|
| 2026-05-27 | PrinceNPC 상세 FSM 설계 확정 (SEATED/RISING/PATROL/CHASE/RETURN). 두 반경 구조(ThroneZoneRadius vs PrinceAttackRange) 확정. |
| 2026-05-27 | AssassinNPC 구현 현황 초기 기록 |
