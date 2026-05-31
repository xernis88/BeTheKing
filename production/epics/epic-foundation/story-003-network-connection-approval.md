# Story 003: Network Connection Approval

> **Epic**: Foundation
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: 3h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/00-foundation.md`
**Requirements**: `TR-FND-006`, `TR-FND-007`

**ADR Governing Implementation**: N/A — ADR 미작성 (플레이스홀더 에픽)
**ADR Decision Summary**: GameNetworkManager.cs에 ConnectionApprovalCallback 기반 연결 승인 구현됨

**Engine**: Unity 6.3 LTS | **Risk**: MEDIUM
**Engine Notes**: NGO ConnectionApprovalCallback API는 Unity 6 기준 검증 필요. `response.Reason` 필드 지원 여부 확인.

---

## Acceptance Criteria

- [ ] 최대 20명까지 연결이 승인된다
- [ ] 21번째 연결 시도는 "서버가 가득 찼습니다" 메시지와 함께 거부된다
- [ ] `GameState.InGame` 이후 연결 시도는 "게임이 이미 시작되었습니다" 메시지와 함께 거부된다
- [ ] `CreatePlayerObject = false`로 설정되어 PlayerManager가 스폰을 담당한다
- [ ] 플레이어 정체 데이터(직업, 신분)가 네트워크 패킷에 포함되지 않는다

---

## Implementation Notes

`GameNetworkManager.cs`는 이미 작성됨. 이 스토리는 **통합 테스트 및 정체 격리 검증**이 목표.

정체 격리 검증 방법:
- NetworkVariable으로 직업·신분 정보를 전송하는 코드가 없는지 정적 분석
- 와이어샤크 또는 NGO 패킷 덤프로 클라이언트 수신 패킷 검사
- `PlayerManager` 스폰 로직에서 신분 데이터를 클라이언트에 브로드캐스트하지 않는지 확인 (Story CORE-001 의존)

연결 승인 테스트:
- 로컬 호스트 + 클라이언트 2개로 연결 승인 흐름 검증
- `_connectedClients.Count` 정확성 검증 (연결/해제 시 카운트 갱신)

---

## Out of Scope

- Story 004: Host Migration (별도 스토리)
- PlayerManager 스폰 로직 (epic-core-services 담당)

---

## QA Test Cases

- **AC-1**: 최대 인원 승인
  - Given: 서버에 19명 연결됨
  - When: 20번째 클라이언트 연결 시도
  - Then: `response.Approved == true`
  - Edge cases: 정확히 20명에서 승인, 21번째에서 거부

- **AC-2**: 초과 인원 거부
  - Given: 서버에 20명 연결됨
  - When: 21번째 클라이언트 연결 시도
  - Then: `response.Approved == false`, `response.Reason == "서버가 가득 찼습니다."`

- **AC-3**: 게임 시작 후 입장 차단
  - Given: `GameState == InGame`
  - When: 신규 클라이언트 연결 시도
  - Then: `response.Approved == false`, `response.Reason == "게임이 이미 시작되었습니다."`

- **AC-4**: PlayerObject 미생성
  - Given: 클라이언트가 연결 승인됨
  - When: NGO가 플레이어 오브젝트 생성 시도
  - Then: `CreatePlayerObject == false`로 자동 생성 없음

- **AC-5**: 정체 데이터 격리
  - Given: 플레이어 A가 호스트에 연결됨
  - When: 플레이어 B가 연결됨
  - Then: 플레이어 B의 패킷에 플레이어 A의 직업·신분 데이터 없음

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/foundation/network_connection_test.cs` 또는 플레이테스트 문서
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 001 (GameState 값 참조)
- Unlocks: epic-core-services (PlayerManager가 연결 이벤트 구독)
