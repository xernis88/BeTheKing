# Story 005: JobInteractionSystem (Skill Check Mini-game)

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 4h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-012`

**ADR Governing Implementation**: docs/architecture/ADR-013-job-interaction-skill-check.md
**ADR Decision Summary**: JobInteractionSystem이 Dead by Daylight 스타일 스킬체크(회전 게이지 + 타이밍 입력)를 구현하며, 직업-오브젝트 매칭 결과에 따라 SuspicionSystem 호출 여부를 결정

**Engine**: Unity 6.3 LTS | **Risk**: MEDIUM
**Engine Notes**: 스킬체크 UI는 World Space Canvas 또는 Screen Space Overlay. 타이밍 판정은 서버에서 확정 (클라이언트 예측 시각 효과만).

---

## Acceptance Criteria

- [x] 직업 일치 오브젝트에 접근 시 스킬체크 미니게임이 활성화된다
- [x] 스킬체크 성공 시 돈을 획득하고 SuspicionSystem 이벤트가 발행되지 않는다
- [x] 스킬체크 실패 시 돈 미획득 + SuspicionSystem.Report() 호출된다
- [x] 스킬체크 중 이탈 시 즉시 취소되고 진행도가 초기화된다
- [x] 직업 불일치 오브젝트 접근 시 스킬체크 미활성화 (일반 상호작용으로 처리됨)

---

## Implementation Notes

`JobInteractionSystem` 신규 구현:

```csharp
public class JobInteractionSystem : NetworkBehaviour
{
    // 스킬체크 상태
    private bool _isActive;
    private float _gaugeAngle; // 0~360도 회전
    private float _targetZoneStart, _targetZoneEnd; // 성공 구간

    public void BeginSkillCheck(ulong clientId, JobInteractable target)
    {
        if (!IsServer) return;

        var playerJob = PlayerManager.Instance.GetJob(clientId);
        if (playerJob != target.RequiredJob)
        {
            // 직업 불일치 — GeneralInteractionSystem으로 위임
            return;
        }

        // 성공 구간 랜덤 설정
        _targetZoneStart = Random.Range(0f, 300f);
        _targetZoneEnd = _targetZoneStart + 40f; // 40도 성공 구간
        BeginSkillCheckClientRpc(clientId, _targetZoneStart, _targetZoneEnd);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitInputServerRpc(float currentAngle, ulong clientId)
    {
        bool success = currentAngle >= _targetZoneStart && currentAngle <= _targetZoneEnd;
        if (success)
            RewardMoney(clientId);
        else
            SuspicionSystem.Instance.Report(clientId, GetPosition(clientId));

        EndSkillCheck();
    }

    public void CancelSkillCheck()
    {
        // 이탈 — 진행도 초기화, 결과 없음
        _isActive = false;
        _gaugeAngle = 0f;
    }
}
```

- 게이지 회전 속도: SerializeField (밸런스 시 확정)
- 성공 구간 크기 40도: SerializeField (직업별 다를 수 있음)
- 돈 획득량: SerializeField (밸런스 단계에서 확정)

---

## Out of Scope

- 스킬체크 UI 렌더링 (epic-ui-presentation)
- 직업별 고유 스킬체크 변형 (향후 확장)

---

## QA Test Cases

- **AC-1**: 직업 일치 스킬체크 활성
  - Given: 플레이어 직업 = 상인, 상인 전용 오브젝트 접근
  - When: JobInteractionSystem.BeginSkillCheck() 호출
  - Then: 스킬체크 UI 활성화, 게이지 회전 시작

- **AC-2**: 스킬체크 성공
  - Given: 스킬체크 활성, currentAngle이 성공 구간 내
  - When: SubmitInputServerRpc() 호출
  - Then: 돈 획득, SuspicionSystem.Report() 미호출

- **AC-3**: 스킬체크 실패
  - Given: 스킬체크 활성, currentAngle이 성공 구간 밖
  - When: SubmitInputServerRpc() 호출
  - Then: 돈 미획득, SuspicionSystem.Report() 호출됨

- **AC-4**: 이탈 취소
  - Given: 스킬체크 진행 중 (gaugeAngle = 180)
  - When: CancelSkillCheck() 호출
  - Then: _isActive = false, _gaugeAngle = 0, 돈·수상함 이벤트 없음

- **Edge-1**: 성공 구간 하한 경계값
  - Given: currentAngle = _targetZoneStart (정확히)
  - When: SubmitInputServerRpc() 호출
  - Then: 성공 (≥ 판정)

- **Edge-2**: 성공 구간 상한 경계값
  - Given: currentAngle = _targetZoneEnd (정확히)
  - When: SubmitInputServerRpc() 호출
  - Then: 성공 (≤ 판정)

- **Edge-3**: 구간 밖 1도
  - Given: currentAngle = _targetZoneEnd + 1
  - When: SubmitInputServerRpc() 호출
  - Then: 실패 → SuspicionSystem.Report() 호출

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/gameplay/job_interaction_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/job_interaction_test.cs` (13개 NUnit)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 5/5 passing
**Deviations**: ADVISORY — CurrencySystem.AddGold() 없음, 실제 API인 Award() 사용. 스킬체크 UI 게이지 stub (epic-ui-presentation).
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Gameplay/job_interaction_test.cs (13개 테스트)
**Code Review**: Pending

---

## Dependencies

- Depends on: Story 004 (SuspicionSystem — 실패 시 Report)
- Depends on: epic-core-services Story 001 (PlayerManager — 직업 정보 조회)
- Unlocks: epic-progression-economy (돈 획득 이벤트)
