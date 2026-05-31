# Story 001: StaminaSystem Core Logic

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 2h
> **Last Updated**: 2026-05-25

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-001`, `TR-GAME-002`

**ADR Governing Implementation**: docs/architecture/ADR-005-stamina-system-network-variable.md
**ADR Decision Summary**: NetworkVariable<float> 서버 권위 동기화. TryConsume()/CanAct API. 서버 Update()에서 RecoveryDelay(5초) 후 자동 회복.

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 서버 권위 NetworkVariable<float>로 스태미나 동기화. 클라이언트 예측 없음(간단 구현).

---

## Acceptance Criteria

- [ ] 스태미나 소모 후 5초 경과 시 자동 회복이 시작된다
- [ ] 스태미나 0에서 공격/달리기 입력이 무시된다
- [ ] 스태미나 소모 중 5초 타이머가 리셋된다

---

## Implementation Notes

`StaminaSystem` 신규 구현:

```csharp
public class StaminaSystem : NetworkBehaviour
{
    public const float Max = 100f;
    private const float RecoveryDelay = 5f;

    private NetworkVariable<float> _current = new(Max);
    private float _lastConsumeTime = float.NegativeInfinity;

    public bool CanAct => _current.Value > 0f;

    public bool TryConsume(float amount)
    {
        if (!IsServer) return false;
        if (_current.Value < amount) return false;
        _current.Value -= amount;
        _lastConsumeTime = Time.time;
        return true;
    }

    void Update()
    {
        if (!IsServer) return;
        if (_current.Value >= Max) return;
        if (Time.time - _lastConsumeTime >= RecoveryDelay)
            _current.Value = Mathf.Min(Max, _current.Value + RecoveryRate * Time.deltaTime);
    }
}
```

- `RecoveryRate`는 SerializeField (밸런스 시 확정, 기본값 10f/s)
- 소모 요청 실패 시 false 반환 → CombatSystem/MovementSystem이 입력 무시

---

## Out of Scope

- 레벨업/특성에 의한 Max 스태미나 증가 (epic-progression-economy)
- 클라이언트 예측 UI 게이지 (epic-ui-presentation)

---

## QA Test Cases

- **AC-1**: 회복 대기
  - Given: 스태미나 50, 마지막 소모로부터 5초 경과
  - When: Update() 실행
  - Then: 스태미나가 증가하기 시작함

- **AC-2**: 소모 중 타이머 리셋
  - Given: 마지막 소모로부터 4.9초 경과
  - When: TryConsume() 재호출
  - Then: 회복 대기 타이머 리셋 (5초 재시작)

- **AC-3**: 0 상태 입력 차단
  - Given: 스태미나 = 0
  - When: TryConsume(any amount) 호출
  - Then: false 반환, 스태미나 변화 없음

- **AC-4**: 소모 성공
  - Given: 스태미나 = 80
  - When: TryConsume(30)
  - Then: 스태미나 = 50, true 반환

- **Edge-1**: 정확한 언더플로우 방지
  - Given: 스태미나 = 30
  - When: TryConsume(30)
  - Then: 스태미나 = 0 (정확히, 음수 아님), true 반환

- **Edge-2**: 초과 소모 거부
  - Given: 스태미나 = 20
  - When: TryConsume(30)
  - Then: false 반환, 스태미나 = 20 (불변)

- **Edge-3**: 최대값 초과 회복 금지
  - Given: 스태미나 = 99, RecoveryDelay 경과
  - When: Update() 다수 호출
  - Then: 스태미나 <= Max(100f) 유지

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/gameplay/stamina_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/stamina_system_test.cs` (9개 NUnit)

---

## Dependencies

- Depends on: epic-foundation Story 001 (NetworkBehaviour 기반)
- Unlocks: Story 002 (MovementSystem — 달리기 소모), Story 005 (JobInteractionSystem — 상호작용 소모)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 3/3 passing
**Deviations**: ADVISORY — Test Evidence 경로 컨벤션 차이 (story: tests/unit/gameplay/, actual: BeTheKing/Assets/Tests/Unit/Gameplay/)
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Gameplay/stamina_system_test.cs (9개 테스트, AC-1/2/3 + Edge-1/2/3 커버)
**Code Review**: Complete — APPROVED WITH SUGGESTIONS (amount<=0 가드 미추가는 선택사항)
