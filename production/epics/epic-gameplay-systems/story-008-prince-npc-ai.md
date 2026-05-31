# Story 008: PrinceNPCAI

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 2h
> **Last Updated**: 2026-05-25

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-011`

**ADR Governing Implementation**: N/A — ADR 미작성
**ADR Decision Summary**: PrinceNPCAI가 무적 플래그(대관식 전)와 활성화 트리거(OnCoronationStarted)를 구현하여 왕좌 영역 내 진입 플레이어를 공격

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 무적 플래그는 서버 전용 bool. OnCoronationStarted 이벤트는 SessionTimeManager에서 발행.

---

## Acceptance Criteria

- [ ] 3일차 대관식 전 왕자 NPC가 모든 피해를 무시한다
- [ ] OnCoronationStarted 이벤트 수신 시 왕자 NPC가 활성화된다
- [ ] 활성화 후 왕좌 영역 진입 플레이어를 공격한다
- [ ] 왕자 NPC 처치 시 왕좌 영역이 완전 개방된다 (ThroneZone 이벤트 발행)

---

## Implementation Notes

`PrinceNPCAI` 신규 구현:

```csharp
public class PrinceNPCAI : NetworkBehaviour
{
    private bool _isInvincible = true;
    private bool _isActive = false;

    [SerializeField] private ThroneZone _throneZone;

    public override void OnNetworkSpawn()
    {
        SessionTimeManager.Instance.OnCoronationStarted += Activate;
    }

    private void Activate()
    {
        if (!IsServer) return;
        _isInvincible = false;
        _isActive = true;
        gameObject.SetActive(true); // NPCManager가 비활성으로 배치한 상태에서 활성화
    }

    // CombatSystem에서 TakeDamage 호출 시
    public bool TakeDamage(float amount)
    {
        if (_isInvincible) return false; // 피해 무효
        // ... 피해 처리
        return true;
    }

    private void OnDeath()
    {
        _throneZone.OpenFully(); // 왕좌 영역 완전 개방 이벤트
    }
}
```

- 초기 배치: `NPCManager`가 `gameObject.SetActive(false)`로 왕좌 영역에 배치 (Story 003 범위)
- 왕좌 영역 진입 감지: Physics.OverlapSphere or Trigger Collider
- 스펙(체력·데미지): SerializeField — 밸런스 단계에서 확정

---

## Out of Scope

- 왕좌 영역 정의 (epic-victory-endgame ThroneZone)
- 왕자 전투 AI 복잡성 확장 (MVP: 단순 추적 + 공격)

---

## QA Test Cases

**Test file**: `tests/unit/gameplay/prince_npc_ai_test.cs`

- **TC-GS008-1**: 대관식 전 무적 (피해 차단)
  - Given: `_isInvincible = true`
  - When: `TakeDamage(50)` 호출
  - Then: `false` 반환, HP 변화 없음

- **TC-GS008-2**: `TakeDamage(0)` 경계값 — 무적 상태
  - Given: `_isInvincible = true`
  - When: `TakeDamage(0)` 호출
  - Then: `false` 반환

- **TC-GS008-3**: 대관식 후 활성화
  - Given: `_isInvincible = true`, `_isActive = false`, `gameObject.activeSelf = false`
  - When: `OnCoronationStarted` 이벤트 발행 → `Activate()` 실행
  - Then: `_isInvincible = false`, `_isActive = true`, `gameObject.activeSelf = true`

- **TC-GS008-4**: `Activate()` 중복 호출 방지
  - Given: `_isActive = true` (이미 활성화)
  - When: `Activate()` 재호출
  - Then: 상태 변화 없음 (중복 처리 없음)

- **TC-GS008-5**: 처치 시 왕좌 영역 개방
  - Given: 왕자 NPC HP = 0
  - When: `OnDeath()` 실행
  - Then: `_throneZone.OpenFully()` 호출됨

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/gameplay/prince_npc_ai_test.cs`
**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: epic-foundation Story 002 (SessionTimeManager OnCoronationStarted)
- Depends on: epic-core-services Story 003 (NPCManager — 초기 비활성 배치)
- Unlocks: epic-victory-endgame (ThroneZone 개방 이벤트)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 3/4 passing (AC-3 플레이어 추적+공격 DEFERRED — playtest 필요)
**Deviations**: TR-GAME-011 tr-registry.yaml 미등록 (advisory); ADR 미작성 (story에 N/A 명시); gameObject.SetActive(true) NGO sync 우려 (NPCManager Story 003에서 재검토)
**Test Evidence**: Logic — `BeTheKing/Assets/Tests/Unit/Gameplay/prince_npc_ai_test.cs` 7/7 PASS
**Code Review**: Complete — CHANGES REQUIRED 항목 전부 수정 완료 (TakeDamage 재진입 버그, _moveSpeed SerializeField, using 누락)
