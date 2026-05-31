# Story 004: Host Migration

> **Epic**: Foundation
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: 4h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/00-foundation.md`
**Requirement**: `TR-FND-004`
> "Host 이탈 시 60초 이내에 Host Migration이 완료된다." — `design/gdd/00-foundation.md` §8 Acceptance Criteria

**ADR Governing Implementation**: ADR-004 (`docs/architecture/ADR-004-network-topology-host-client.md`)
**ADR Decision Summary**: Host-Client 토폴로지 유지 (비용 판단). `_identityMap` 지연 로딩 + 키 해싱으로 호스트 어뷰징 완화. Steam SDR 릴레이 경유. `STEAM_BUILD` 심볼 미선언 시 NGO 기본 Transport.

**Engine**: Unity 6.3 LTS | **Risk**: HIGH
**Engine Notes**: NGO 2.x Host Migration API 변경 가능성 높음. Unity 6.3 + NGO 2.3.2 조합에서 공식 Host Migration 지원 여부 먼저 확인 필요. Steam SDR은 FacePunch.Steamworks 패키지 별도 설치 필요.

---

## Acceptance Criteria

- [ ] Host 이탈 시 60초 이내에 다른 플레이어가 Host 역할을 인계받는다
- [ ] Host Migration 완료 후 세션 시간이 이어서 진행된다 (리셋 없음)
- [ ] Migration 중 기존 연결 플레이어들이 세션에 유지된다
- [ ] Migration 실패 시 게임이 안전하게 GameOver 상태로 전환된다

---

## Implementation Notes

⚠️ **높은 위험도 스토리** — 구현 전 다음을 먼저 확인:

1. **NGO 2.3.2 Host Migration 지원 여부 확인**
   - NGO 공식 문서에서 `NetworkManager.OnClientDisconnect` + Host 재선출 패턴 확인
   - Unity 6.3에서 Host Migration이 내장 지원인지, 직접 구현인지 확인

2. **Steam SDR 연동 여부 결정**
   - MVP에서 Steam 없이 진행할 경우: LAN/로컬 테스트 환경에서만 검증
   - `STEAM_BUILD` 심볼 선언 전까지 Host Migration은 Steam 없이 NGO 기본 구현

3. **Migration 트리거 구현** (GameNetworkManager.cs에 추가)
   ```csharp
   // Host 이탈 감지 → 다음 클라이언트를 새 Host로 선출
   // SessionTimeManager의 _elapsed 값을 새 Host에 동기화
   ```

4. **SessionTimeManager 복원**: 새 Host가 된 클라이언트에서 `_elapsed` 값이
   이전 Host의 마지막 값에서 이어서 진행되어야 함

---

## Out of Scope

- Steam SDR 전체 연동 (포스트 MVP)
- 클라이언트 재연결 로직 (네트워크 일시 끊김 대응)

---

## QA Test Cases

- **AC-1**: Host Migration 발동
  - Given: 5명 플레이어 세션, Host = Player 1
  - When: Player 1 (Host) 연결 종료
  - Then: 60초 이내에 다른 플레이어가 Host 역할 획득
  - Edge cases: 단 1명 남은 경우 → GameOver 전환

- **AC-2**: 세션 시간 연속성
  - Given: Migration 발생 시점 elapsed = 300초
  - When: Migration 완료
  - Then: 새 Host의 `SessionTimeManager.Elapsed` ≥ 300초 (리셋 없음)

- **AC-3**: 기존 플레이어 유지
  - Given: 5명 세션 중 Host 이탈
  - When: Migration 완료
  - Then: 나머지 4명이 모두 세션에 유지됨

- **AC-4**: Migration 실패 처리
  - Given: Host만 남은 상태에서 Host 이탈
  - When: Migration 불가
  - Then: 세션이 `GameOver` 상태로 전환됨

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/foundation/host_migration_test.cs` 또는 멀티 클라이언트 플레이테스트 문서
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 001 (GameState), Story 002 (SessionTimeManager elapsed 복원)
- Unlocks: 없음 (Foundation 최종 스토리)

---

## Completion Notes
**Completed**: 2026-05-24
**Criteria**: 2/4 passing (AC-3, AC-4 DEFERRED — see notes)
**Deviations**:
- ADVISORY: 비후보 클라이언트 재연결 미구현 — Out of Scope (STEAM_BUILD TODO)
- ADVISORY: AC-4 GameOver 전환은 OnMigrationCompleted 이벤트 발행까지만 구현. VictoryManager 연결은 Victory/Endgame 에픽에서 수행
**Test Evidence**: Integration test at `tests/integration/foundation/host_migration_test.cs` (7 NUnit + 4 playtest scenarios)
**Code Review**: Complete — APPROVED (3 blocking issues fixed: MonoBehaviour rewrite, _sessionEnded reset, OnTransportFailure removal)
