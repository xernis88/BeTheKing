# Layer 4 — Victory & Endgame

> 승리 조건 판정과 게임 종료 처리.
> Gameplay Systems(L2), Progression(L3) 완성 후 구현한다.

---

## 1. Overview

Victory & Endgame은 네 개의 시스템으로 구성된다:
- **CoronationTrigger**: 3일차 대관식 발동, 성문 개방
- **ThroneZoneManager**: 왕좌 영역 반경 및 입장/이탈 감지
- **RoyalGaugeSystem**: 왕권 게이지 상승·초기화·누적 포인트 관리
- **VictoryManager**: 2분 연속 달성 또는 포인트 1위 승리 판정

---

## 2. Player Fantasy

성문이 열리는 순간, 긴장감이 절정에 달한다.
왕좌 앞에 서서 게이지가 차오르는 것을 보며 손에 땀을 쥔다.
누군가의 게이지가 높아지면 모두가 그를 향해 달려든다.
마지막 10초, 아무도 없는 왕좌에 홀로 서 있을 때의 쾌감.

---

## 3. Detailed Rules

### CoronationTrigger

- **발동 조건**: SessionTimeManager의 3일차 낮 시작 이벤트 수신
- **발동 시 처리**:
  1. 성문 개방 (MapManager에 명령)
  2. 왕자 NPC 활성화 (PrinceNPCAI에 명령)
  3. 왕좌 영역 활성화 (ThroneZoneManager에 명령)
  4. 전체 플레이어에게 대관식 시작 알림 (UI 이벤트)

### ThroneZoneManager

- **영역 형태**: 왕좌 중심 원형 반경 R유닛 [TBD]
- **감지 방식**: 트리거 콜라이더 (OnTriggerEnter / OnTriggerExit)
- **발행 이벤트**:
  - `OnPlayerEnterThrone(playerId)` → RoyalGaugeSystem
  - `OnPlayerExitThrone(playerId)` → RoyalGaugeSystem

### RoyalGaugeSystem

**게이지 규칙**

| 상태 | 처리 |
|------|------|
| 영역 진입 | 해당 플레이어 게이지 상승 시작 |
| 영역 이탈 | 게이지 즉시 0으로 초기화 |
| 2분 연속 유지 | VictoryManager에 승리 이벤트 전달 |

- 게이지는 0~120 (120 = 2분 = 120초)
- 상승 속도: 1초당 1 포인트
- **누적 포인트**: 이탈로 초기화되어도 그간 쌓은 게이지는 `cumulativePoints`에 가산
  - 예: 50초 채우고 이탈 → cumulative +50, 게이지 0으로 초기화
  - 이 누적값이 타이 브레이커

**게이지 가시성 — 신원 노출 규칙**
- 왕좌 영역 진입 시 해당 플레이어의 게이지가 머리 위에 표시됨
- 영역 밖 플레이어에게도 가시 (전략적 판단 및 견제 가능)
- **왕좌 영역 진입 = 신원 공개**: AI NPC는 왕좌 영역에 진입하지 않으므로, 게이지가 뜬 캐릭터는 100% 플레이어로 식별됨. 이는 의도된 게임 룰 — 왕좌를 차지하려면 정체를 드러내는 리스크를 감수해야 함
- 다른 플레이어들은 이를 보고 견제(공격, 방해, 동맹 협상)할 수 있음
- 구현: `SyncGaugeClientRpc(ulong clientId, ...)` — clientId를 전 클라이언트에 브로드캐스트 (의도적 설계)

### VictoryManager

**승리 조건 판정 순서**

```
1. 2분 연속 게이지 달성 플레이어 있음?
   YES → 해당 플레이어 즉시 승리
   NO  → 2번으로

2. 세션 시간 12분 경과?
   YES → 누적 포인트(cumulativePoints) 1위 플레이어 승리
   NO  → 계속 진행

3. 생존자 1명?
   YES → 해당 플레이어 즉시 승리
```

- 승리 이벤트 발행 → GameStateManager가 GameOver 상태로 전환
- 동점 시 처리: [TBD — 공동 우승 or 추가 연장]

---

## 4. Formulas

```
게이지 최대값 = 120 (2분 × 60초)
게이지 상승 속도 = 1 / 초

승리 조건 = currentGauge ≥ 120

누적 포인트 = Σ (이탈 전 게이지 값)
타이 브레이커 = max(cumulativePoints)
```

---

## 5. Edge Cases

| 상황 | 처리 |
|------|------|
| 게이지 119에서 이탈 | 게이지 0 초기화, cumulative +119 |
| 여러 플레이어가 동시에 2분 달성 | 프레임 단위 선착순, 동시면 cumulative 높은 쪽 [TBD] |
| 세션 종료 시 모든 플레이어 cumulative 동점 | 생존 시간이 긴 플레이어 [TBD] |
| 왕좌 영역 안에서 사망 | 게이지 0 초기화 후 사망 처리 |
| 왕자 NPC와 전투 중 게이지 진행 | 게이지는 영역 내 있으면 무조건 진행 (전투 중도 가능) |
| 대관식 발동 전 성 내부 진입 시도 | 성문 폐쇄 → 물리적으로 진입 불가 |

---

## 6. Dependencies

- Layer 0: SessionTimeManager (3일차 이벤트), GameStateManager (GameOver 전환)
- Layer 1: MapManager (성문 개폐), PlayerManager (생존자 수)
- Layer 2: PrinceNPCAI (활성화)
- CoronationTrigger → ThroneZoneManager, PrinceNPCAI, MapManager
- ThroneZoneManager → RoyalGaugeSystem
- RoyalGaugeSystem → VictoryManager, RoyalGaugeUI

---

## 7. Tuning Knobs

| 파라미터 | 현재값 | 조정 범위 |
|---------|-------|---------|
| 왕좌 영역 반경 | TBD | 5~15유닛 |
| 승리 필요 시간 | 2분 (120초) | 90~180초 |
| 게이지 상승 속도 | 1/초 | 0.5~2/초 |
| 게이지 이탈 시 처리 | 즉시 0 초기화 | — |

---

## 8. Acceptance Criteria

- [ ] 3일차 낮 시작과 동시에 성문이 열린다
- [ ] 3일차 낮 시작과 동시에 왕자 NPC가 활성화된다
- [ ] 왕좌 영역 진입 시 게이지가 상승한다
- [ ] 영역 이탈 즉시 게이지가 0이 된다
- [ ] 게이지가 120(2분)에 도달한 플레이어가 즉시 승리한다
- [ ] 이탈로 초기화된 게이지가 누적 포인트에 가산된다
- [ ] 12분 경과 시 누적 포인트 1위 플레이어가 승리한다
- [ ] 모든 플레이어에게 왕권 게이지가 가시화된다
- [ ] 생존자 1명 시 즉시 승리 판정된다
