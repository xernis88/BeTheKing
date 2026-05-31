# Layer 0 — Foundation

> 모든 시스템의 전제. 엔진 초기화, 세션 수명, 네트워크 연결을 관리한다.
> 이 레이어가 안정화되기 전에는 상위 레이어를 구현하지 않는다.

---

## 1. Overview

BeTheKing의 한 세션은 12분(3일×4분) 동안 진행되는 멀티플레이어 배틀로얄이다.
Foundation 레이어는 세 개의 매니저로 구성된다:
- **GameStateManager**: 세션 전체 상태 기계(FSM)
- **SessionTimeManager**: 낮/밤 사이클과 대관식 트리거
- **NetworkManager**: Unity NGO 래퍼, 서버 권위 추상화

---

## 2. Player Fantasy

플레이어는 게임에 접속하는 순간부터 끊기지 않는 경험을 받는다.
로비 → 로딩 → 스폰 → 게임 → 결과까지 매끄럽게 이어지며,
낮과 밤이 전환될 때 화면 분위기가 바뀌어 긴장감이 자연스럽게 고조된다.

---

## 3. Detailed Rules

### GameStateManager

| 상태 | 진입 조건 | 다음 상태 |
|------|----------|---------|
| `Lobby` | 앱 시작 | `Loading` |
| `Loading` | 매칭 완료 | `InGame` |
| `InGame` | 로딩 완료 | `GameOver` |
| `GameOver` | 승리 조건 달성 또는 세션 종료 | `Lobby` |

- 상태 전환은 서버(Host)가 권위를 가진다
- 클라이언트는 서버의 상태 전환 이벤트를 구독하여 반응한다

### SessionTimeManager

- **총 세션 시간**: 12분
- **1일 구성**: 낮 3분 + 밤 1분 = 4분
- **총 일수**: 3일
- **3일차 낮 시작** = 대관식(CoronationTrigger) 발동

```
Day 1: 0:00 ~ 3:00 (낮) / 3:00 ~ 4:00 (밤)
Day 2: 4:00 ~ 7:00 (낮) / 7:00 ~ 8:00 (밤)
Day 3: 8:00 ~ 11:00 (낮, 대관식) / 11:00 ~ 12:00 (밤)
```

- 시간은 서버에서만 흐른다. 클라이언트는 서버 시간을 동기화하여 표시만 한다
- 낮→밤, 밤→낮 전환 시 `OnDayStarted` / `OnNightStarted` 이벤트 발행

### NetworkManager

- **토폴로지**: Host-Client (P2P, Steam SDR 릴레이)
- **최대 인원**: 20명
- **Host 권한**: 시간 흐름, NPC AI, 아이템 드롭, 승리 판정
- **Client 권한**: 자신의 이동 입력, 상호작용 요청
- **Host Migration**: 호스트 이탈 시 다음 플레이어가 자동 인계 (Steam SDR)
- **플레이어 정체 격리**: 각 플레이어의 실제 신분 데이터는 Host에서만 보관, 클라이언트에 미전송

---

## 4. Formulas

```
총 세션 시간 = 낮 길이 × 3 + 밤 길이 × 3
             = 3분 × 3 + 1분 × 3
             = 12분

현재 일차 = floor(경과 시간 / 4분) + 1
현재 페이즈 = (경과 시간 % 4분) < 3분 ? 낮 : 밤
```

---

## 5. Edge Cases

| 상황 | 처리 |
|------|------|
| Host가 게임 중 이탈 | Steam SDR Host Migration 자동 실행 |
| 클라이언트 시간 desync | 서버 시간을 매 5초마다 클라이언트에 강제 동기화 |
| 12분 경과 후 승자 없음 | VictoryManager의 포인트 집계로 위임 |
| 1명만 생존 시 | 즉시 해당 플레이어 승리 처리 |

---

## 6. Dependencies

- Unity NGO (Netcode for GameObjects)
- FacePunch.Steamworks
- Steam SDR (릴레이)
- 상위 레이어 없음 (최하단)

---

## 7. Tuning Knobs

| 파라미터 | 현재값 | 조정 범위 |
|---------|-------|---------|
| 낮 길이 | 3분 | 2~5분 |
| 밤 길이 | 1분 | 1~2분 |
| 총 일수 | 3일 | 3~5일 |
| 최대 플레이어 | 20명 | 10~20명 |

---

## 8. Acceptance Criteria

- [ ] 로비에서 20명 매칭 후 InGame 상태로 전환된다
- [ ] 서버 기준 낮 3분/밤 1분 사이클이 정확히 동작한다
- [ ] 3일차 낮 시작 시 CoronationTrigger 이벤트가 발행된다
- [ ] Host 이탈 시 60초 이내에 Host Migration이 완료된다
- [ ] 클라이언트 시간이 서버 시간과 ±0.5초 이내로 동기화된다
- [ ] 플레이어 정체 데이터가 다른 클라이언트에 전송되지 않는다
