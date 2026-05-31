# BeTheKing — 시스템 계층 구조 (GDD Index)

> 모든 게임 시스템의 의존 관계와 개발 순서를 정의한다.
> 각 시스템은 하위 레이어가 완성된 이후에 구현한다.

---

## 레이어 구조 Overview

```
Layer 5 ─ UI / Presentation
Layer 4 ─ Victory & Endgame
Layer 3 ─ Progression & Economy
Layer 2 ─ Gameplay Systems
Layer 1 ─ Core Services
Layer 0 ─ Foundation (엔진 / 네트워크)
```

의존 방향: 상위 레이어 → 하위 레이어 (단방향)
하위 레이어는 상위 레이어를 참조하지 않는다.

---

## Layer 0 — Foundation

> 다른 모든 시스템의 전제. 엔진 초기화 및 세션 수명 관리.

| 매니저 | 역할 | MVP |
|--------|------|-----|
| **GameStateManager** | 게임 상태 전환 (Lobby→Loading→InGame→GameOver) | ✅ |
| **SessionTimeManager** | 총 12분 세션, 낮3분/밤1분 사이클, 3일차 대관식 발동 | ✅ |
| **NetworkManager** | Unity NGO 래퍼, 호스트/클라이언트 추상화, Host Migration | ✅ |

📄 GDD: [00-foundation.md](00-foundation.md)

---

## Layer 1 — Core Services

> Foundation 위에서 동작하는 월드·플레이어·NPC 생명주기 관리.

| 매니저 | 역할 | MVP |
|--------|------|-----|
| **PlayerManager** | 플레이어 스폰/사망/등록, 정체 정보 서버사이드 격리 | ✅ |
| **NPCManager** | 일반NPC·자객NPC·왕자NPC 스폰, 풀링, 구역 배치 | ✅ |
| **MapManager** | 250×250 마름모 맵, 5구역 경계, 성문 개폐 트리거 | ✅ |
| **LootManager** | 아이템/장비/스킬북 드롭, 스폰 테이블, 파밍 처리 | ✅ |

📄 GDD: [01-core-services.md](01-core-services.md)

---

## Layer 2 — Gameplay Systems

> 실제 플레이어가 매 순간 상호작용하는 핵심 메카닉.

### 2-A. 전투 & 이동

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **StaminaSystem** | 기본값 100, 공격/달리기 소모, 5초 비활성 후 자동 회복 | ✅ |
| **CombatSystem** | 무기별 공격속도·사거리·DPS 처리, 피격 판정 | ✅ |
| **MovementSystem** | 걷기/달리기 전환, 스태미나 연동 | ✅ |

### 2-B. 시야 & 탐지

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **VisionSystem** | 낮/밤 시야 반경 전환, 안개 렌더링, 실루엣 처리 | ✅ |
| **LanternSystem** | 등불 ON/OFF, 시야 확장, 타인에게 노출 연동 | ✅ |
| **SuspicionSystem** | 수상한 행동 판정, 주변 플레이어/자객 NPC에 탐지 이벤트 발생 | ✅ |
| **FootprintSystem** | 달리기 시 흔적 생성, 30초 유지, 공격형 특성 보유자만 가시 | ✅ |

### 2-C. 상호작용

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **JobInteractionSystem** | 직업 전용 데바데식 스킬체크, 성공 시 돈 획득 | ✅ |
| **GeneralInteractionSystem** | 일반 상호작용 (상자/레버) 시간제 홀드 방식 | ✅ |
| **DisguiseSystem** | 복장 착용/교체 (제한 없음), 복장+행동 일치 판정 | 🔲 Polish |

### 2-D. NPC 행동

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **CivilianNPCAI** | 구역 내 배회, 직업 상호작용 수행, 플레이어 카피 외형 | 🔲 Polish |
| **AssassinNPCAI** | 일반 NPC 위장 → 수상행동 트리거 시 추적 → 뒤치기, 거리 이탈 시 복귀 | ✅ |
| **PrinceNPCAI** | 왕좌 영역 수호 보스, 3일차 성문 개방 후 활성화. SEATED→RISING→PATROL/CHASE/RETURN FSM | ✅ |

📄 GDD: [02-gameplay-systems.md](02-gameplay-systems.md)
📄 NPC 상세 FSM: [../NPC.md](../NPC.md)

---

## Layer 3 — Progression & Economy

> 플레이어 성장과 자원 순환.

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **LevelSystem** | 레벨업 → 스탯(HP/공격/스태미나) 자동 상승, 1일 1회 제한, 비용 高 | ✅ |
| **TraitTreeSystem** | 스킬북 획득 → 특성 포인트 → 공격/생존/암살 3방향 패시브 트리 | ✅ |
| **WeaponSystem** | 무기 종류(사거리/속도), 등급 3단계, 파밍 드롭 전용 | ✅ |
| **CurrencySystem** | 직업 수입 → 레벨업/강화 비용 지불, 서버 권위 관리 | ✅ |
| **JobSystem** | 직업 15종 정의, 복장 매핑, 상호작용 오브젝트 연결 | ✅ (1종 우선) |
| **SkinSystem** | BM 스킨 적용, 동일 직업 NPC 카피 외형 동기화 | 🔜 포스트 MVP |

📄 GDD: [03-progression-economy.md](03-progression-economy.md)

---

## Layer 4 — Victory & Endgame

> 승리 조건 판정 및 게임 종료 처리.

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **ThroneZoneManager** | 왕좌 영역 반경 정의, 입장/이탈 감지 | ✅ |
| **RoyalGaugeSystem** | 영역 내 게이지 상승, 이탈 시 즉시 0 초기화, 누적 포인트 기록 | ✅ |
| **VictoryManager** | 2분 연속 달성 시 즉시 승리, 시간 초과 시 포인트 1위 승리 판정 | ✅ |
| **CoronationTrigger** | 3일차 낮 시작 시 성문 개방, 왕자 NPC 활성화, 왕좌 영역 활성화 | ✅ |

📄 GDD: [04-victory-endgame.md](04-victory-endgame.md)

---

## Layer 5 — UI / Presentation

> 플레이어가 보는 모든 화면과 피드백.

| 시스템 | 역할 | MVP |
|--------|------|-----|
| **HUDManager** | 스태미나 바, 낮/밤 시간 표시, 현재 직업/복장, 보유 돈 | ✅ |
| **RoyalGaugeUI** | 왕권 게이지 (머리 위 표시, 모든 플레이어에게 가시) | ✅ |
| **InteractionUI** | 스킬체크 게이지 (직업), 홀드 게이지 (일반) | ✅ |
| **DayNightUI** | 낮/밤 전환 연출, 남은 시간 표시, 대관식 카운트다운 | ✅ |
| **GameOverUI** | 사망 → Game Over → 로비 복귀 | ✅ |
| **SpectatorSystem** | 관전 모드 (10초 딜레이, 자유 시점) | 🔜 포스트 MVP |

📄 GDD: [05-ui-presentation.md](05-ui-presentation.md)
📄 아트 방향: [../art/art-bible.md](../art/art-bible.md) — UI 비주얼 언어, 색상 시스템, 에셋 표준

---

## 개발 순서 권장 (MVP 기준)

```
Phase 1 — 뼈대
  L0: GameStateManager → SessionTimeManager → NetworkManager

Phase 2 — 월드
  L1: MapManager → PlayerManager → NPCManager → LootManager

Phase 3 — 전투 & 이동
  L2-A: MovementSystem → StaminaSystem → CombatSystem

Phase 4 — 시야 & 탐지
  L2-B: VisionSystem → SuspicionSystem → LanternSystem → FootprintSystem

Phase 5 — 상호작용 & NPC
  L2-C: GeneralInteractionSystem → JobInteractionSystem → DisguiseSystem
  L2-D: CivilianNPCAI → AssassinNPCAI → PrinceNPCAI

Phase 6 — 성장 & 경제
  L3: CurrencySystem → LevelSystem → WeaponSystem → TraitTreeSystem → JobSystem

Phase 7 — 승리 조건
  L4: ThroneZoneManager → RoyalGaugeSystem → CoronationTrigger → VictoryManager

Phase 8 — UI
  L5: HUDManager → InteractionUI → RoyalGaugeUI → DayNightUI → GameOverUI
```

---

## 시스템 간 주요 의존 관계

```
SessionTimeManager
  ├── DayNightUI
  ├── VisionSystem (낮/밤 시야값 변경)
  ├── AssassinNPCAI (시야값 공유)
  └── CoronationTrigger (3일차 감지)

SuspicionSystem
  ├── JobInteractionSystem (실패 이벤트 수신)
  ├── GeneralInteractionSystem (비직업 행동 이벤트 수신)
  ├── CombatSystem (전투 행동 이벤트 수신)
  ├── VisionSystem (탐지 반경 조회)
  └── AssassinNPCAI (탐지 이벤트 전달)

RoyalGaugeSystem
  ├── ThroneZoneManager (입장/이탈 이벤트 수신)
  ├── VictoryManager (2분 달성 이벤트 전달)
  └── RoyalGaugeUI (게이지 값 전달)

StaminaSystem
  ├── CombatSystem (소모 요청)
  ├── MovementSystem (달리기 소모)
  └── HUDManager (현재값 전달)
```
