# Story 004: SuspicionSystem

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Last Updated**: 2026-05-25
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 3h

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-005`, `TR-GAME-006`

**ADR Governing Implementation**: docs/architecture/ADR-009-suspicion-system-overlap-sphere.md
**ADR Decision Summary**: SuspicionSystem이 이벤트 버스 역할을 담당 — 수상행동 발생 위치·반경 내 관찰자(플레이어·자객 NPC)에게 이벤트를 전파

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 서버에서 Physics.OverlapSphere로 반경 내 수신자 탐색. 탐지 반경 R은 SerializeField (밸런스 시 확정).

---

## Acceptance Criteria

- [x] 비직업 상호작용 시 SuspicionSystem.Report() 호출로 이벤트가 발행된다
- [x] 직업 일치 상호작용 성공 시 SuspicionSystem.Report()가 호출되지 않는다
- [x] 수상행동 이벤트가 발생 위치 반경 R 이내의 관찰자에게만 전달된다
- [x] 자객 NPC가 SuspicionSystem 이벤트를 수신하여 추적을 시작할 수 있다

---

## Implementation Notes

`SuspicionSystem` 신규 구현 (서버 전용 로직):

```csharp
public class SuspicionSystem : NetworkBehaviour
{
    [SerializeField] private float detectionRadius = 10f; // TR-GAME-005 반경 R

    public static SuspicionSystem Instance { get; private set; }

    // 수상행동 보고 — JobInteractionSystem·GeneralInteractionSystem·CombatSystem에서 호출
    public void Report(ulong actorClientId, Vector3 position)
    {
        if (!IsServer) return;

        var hits = Physics.OverlapSphere(position, detectionRadius, observerLayerMask);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<AssassinNPCAI>(out var assassin))
                assassin.OnSuspicionDetected(actorClientId, position);

            if (hit.TryGetComponent<PlayerObserver>(out var observer))
                observer.OnSuspicionEventClientRpc(actorClientId, position);
        }
    }
}
```

- 직업 일치 판정: `JobInteractionSystem`이 성공 시 `Report()` 미호출 (호출 책임은 상호작용 시스템에 있음)
- 복장-직업 불일치 시: `JobInteractionSystem`이 불일치 판정 후 `Report()` 호출
- `detectionRadius`는 플레이스홀더 10f, 밸런스 단계에서 조정

---

## Out of Scope

- 탐지된 플레이어에게 HUD 알림 (epic-ui-presentation)
- 전투 행동 수상함 처리 (CombatSystem 연동 — 별도 스토리)

---

## QA Test Cases

- **AC-1**: 비직업 상호작용 → 이벤트 발행
  - Given: 플레이어가 상자를 열음 (GeneralInteractionSystem)
  - When: 상호작용 완료
  - Then: `SuspicionSystem.Report()` 호출됨, 반경 내 자객 NPC가 이벤트 수신

- **AC-2**: 직업 일치 → 이벤트 미발행
  - Given: 플레이어(직업: 상인)가 상인 전용 오브젝트 스킬체크 성공
  - When: JobInteractionSystem 성공 처리
  - Then: `SuspicionSystem.Report()` 미호출 (AssassinNPCAI 이벤트 미수신)

- **AC-3**: 반경 외 관찰자 미전달
  - Given: 수상행동 발생 위치, 반경 R+1 유닛 밖에 자객 NPC 위치
  - When: `SuspicionSystem.Report()` 호출
  - Then: 해당 자객 NPC에게 이벤트 미전달

- **AC-4**: 반경 내 자객 NPC 수신
  - Given: 반경 R-1 유닛 내에 자객 NPC 존재
  - When: `SuspicionSystem.Report()` 호출
  - Then: 자객 NPC `OnSuspicionDetected()` 호출됨

- **Edge-1**: NPC 없는 위치에서 Report
  - Given: 수상행동 발생 위치 반경 내 NPC 없음
  - When: `SuspicionSystem.Report()` 호출
  - Then: 오류 없이 처리 (빈 hits 배열)

- **Edge-2**: 클라이언트에서 Report 호출 시 무시
  - Given: IsServer = false
  - When: `Report()` 호출
  - Then: IsServer 가드로 즉시 반환, Physics.OverlapSphere 미실행

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/gameplay/suspicion_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Integration/Gameplay/suspicion_system_test.cs` (12 tests)

---

## Dependencies

- Depends on: epic-core-services Story 001 (PlayerManager — clientId 기준)
- Unlocks: Story 005 (JobInteractionSystem — 실패 시 Report 호출), Story 006 (GeneralInteractionSystem — 완료 시 Report 호출), Story 007 (AssassinNPCAI — 이벤트 수신)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing
**Deviations**: ADVISORY — `_detectionRadius = 10f` SerializeField 플레이스홀더 (스토리 명시, Inspector 변경 가능)
**Test Evidence**: Integration test — `BeTheKing/Assets/Tests/Integration/Gameplay/suspicion_system_test.cs` (12 tests)
**Code Review**: Complete — APPROVED WITH SUGGESTIONS (NetworkManager.Singleton null-safe 수정 완료)
