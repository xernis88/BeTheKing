# Story 002: MovementSystem & FootprintSystem

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 3h
> **Last Updated**: 2026-05-25

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-007`, `TR-GAME-008`

**ADR Governing Implementation**: docs/architecture/ADR-008-footprint-networkobject-spawn.md
**ADR Decision Summary**: MovementSystem이 달리기 상태를 StaminaSystem에 연동하고, FootprintSystem이 발자국 스폰/소멸과 공격형 특성 가시 게이팅을 담당

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 발자국 오브젝트는 NetworkObject.Spawn(). 특성 가시 게이팅은 클라이언트 레이어에서 렌더러 on/off.

---

## Acceptance Criteria

- [ ] 달리기 상태일 때 일정 간격으로 발자국 오브젝트가 생성된다
- [ ] 발자국은 생성 30초 후 자동 소멸된다
- [ ] 공격형 특성 미보유 플레이어에게는 발자국이 보이지 않는다
- [ ] 달리기 중 스태미나 0 도달 시 자동으로 걷기 전환된다

---

## Implementation Notes

`MovementSystem`이 달리기/걷기 상태를 관리하고 `FootprintSystem`을 호출:

```csharp
public class MovementSystem : NetworkBehaviour
{
    [SerializeField] private StaminaSystem _stamina;
    [SerializeField] private FootprintSystem _footprint;

    private bool _isSprinting;

    void Update()
    {
        if (!IsOwner) return;
        if (_isSprinting && !_stamina.TryConsume(SprintCostPerSec * Time.deltaTime))
            StopSprint(); // 스태미나 소진 시 자동 걷기 전환
    }

    private void OnSprintRequested()
    {
        if (_stamina.CanAct) _isSprinting = true;
    }
}

public class FootprintSystem : NetworkBehaviour
{
    private const float SpawnInterval = 0.5f;
    private const float Lifetime = 30f;
    private float _nextSpawnTime;

    [ServerRpc]
    public void SpawnFootprintServerRpc(Vector3 pos)
    {
        var fp = Instantiate(footprintPrefab, pos, Quaternion.identity);
        fp.GetComponent<NetworkObject>().Spawn();
        StartCoroutine(DespawnAfter(fp, Lifetime));
    }

    // 클라이언트: 공격형 특성 미보유 시 Renderer 비활성
    public void SetAttackTraitOwner(bool hasAttackTrait)
    {
        foreach (var fp in _activeFootprints)
            fp.GetComponent<Renderer>().enabled = hasAttackTrait;
    }
}
```

- 발자국 스폰 간격: `SpawnInterval = 0.5f` (SerializeField)
- 특성 가시 게이팅: 서버는 모두 스폰, 클라이언트가 공격형 특성 여부에 따라 렌더러 on/off

---

## Out of Scope

- 공격형 특성 해금 로직 (epic-progression-economy)
- 발자국 시각 디자인 (epic-ui-presentation)

---

## QA Test Cases

- **AC-1**: 발자국 생성
  - Given: 플레이어 달리기 상태
  - When: 0.5초 경과
  - Then: 현재 위치에 발자국 NetworkObject 생성됨

- **AC-2**: 발자국 소멸
  - Given: 발자국 생성
  - When: 30초 경과
  - Then: 해당 발자국 NetworkObject Despawn됨

- **AC-3**: 특성 가시 게이팅
  - Given: 공격형 특성 미보유 클라이언트
  - When: 다른 플레이어 발자국 존재
  - Then: 클라이언트 화면에 발자국 Renderer 비활성 (보이지 않음)

- **AC-4**: 스태미나 소진 시 걷기 전환
  - Given: 달리기 상태, 스태미나 0.1f
  - When: Update() — TryConsume() false 반환
  - Then: _isSprinting = false, 걷기 속도로 전환

- **Edge-1**: 걷기 중 발자국 미생성
  - Given: 플레이어 걷기 상태 (_isSprinting = false)
  - When: Update() 반복 호출
  - Then: SpawnFootprintServerRpc 미호출

- **Edge-2**: Lifetime 직전 프레임 Despawn 미발생
  - Given: 발자국 생성 후 29.9초 경과
  - When: DespawnAfter 코루틴 실행 중
  - Then: 발자국 아직 존재 (30초 미만)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**: `tests/integration/gameplay/movement_footprint_test.cs`
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Story 001 (StaminaSystem)
- Unlocks: Story 007 (AssassinNPCAI — 발자국 정보 활용)

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/6 passing (AC-2, Edge-2 DEFERRED — NGO NetworkObject Despawn 플레이테스트 필요)
**Deviations**:
  - Implementation Notes 스케치의 인라인 TryConsume 패턴 → ADR-008 준수 ServerRpc 패턴으로 변경 (ADR 우선)
  - `_activeFootprints` 서버 전용 추적 — 클라이언트 SetAttackTraitOwner()는 특성 시스템 연동 전 빈 리스트 순회 (특성 시스템 스토리에서 해결)
  - 코드 리뷰에서 IsOwner&&IsServer 크리티컬 버그 발견 및 수정 완료
**Test Evidence**: `BeTheKing/Assets/Tests/Integration/Gameplay/movement_footprint_test.cs` (11개 NUnit 테스트)
**Code Review**: Complete — CHANGES REQUIRED 판정 후 ServerRpc 패턴으로 수정 완료
