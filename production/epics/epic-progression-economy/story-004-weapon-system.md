# Story 004: WeaponSystem

> **Epic**: Progression & Economy
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 2h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/03-progression-economy.md`
**Requirement**: `TR-PROG-007`

**ADR Governing Implementation**: docs/architecture/ADR-007-weapon-system-scriptable-object.md
**ADR Decision Summary**: WeaponSystem이 무기 종류(사거리/속도)와 등급(공격력 배율)을 ScriptableObject 데이터로 정의하고, CombatSystem이 이를 참조하여 데미지를 계산

**Engine**: Unity 6.3 LTS | **Risk**: LOW
**Engine Notes**: 무기 데이터는 ScriptableObject. 등급별 공격력 수치는 밸런스 단계에서 확정.

---

## Acceptance Criteria

- [ ] 무기 등급(일반/희귀/영웅)별로 공격력 차이가 명확히 존재한다
- [ ] 무기 종류(단검/검/메이스/창)별로 사거리와 공격속도가 다르다
- [ ] 동일 종류 내 등급이 높을수록 공격력이 높다
- [ ] 플레이어는 한 번에 한 무기만 장착할 수 있다

---

## Implementation Notes

`WeaponData` ScriptableObject + `WeaponSystem` 구현:

```csharp
[CreateAssetMenu(menuName = "BeTheKing/WeaponData")]
public class WeaponData : ScriptableObject
{
    public WeaponType type;       // Dagger, Sword, Mace, Spear
    public WeaponGrade grade;     // Common, Rare, Hero
    public float attackPower;     // 기본값 TBD
    public float attackRange;
    public float attackCooldown;  // 1/공격속도
}

public enum WeaponGrade { Common = 0, Rare = 1, Hero = 2 }
public enum WeaponType  { Dagger, Sword, Mace, Spear }

public class WeaponSystem : NetworkBehaviour
{
    private NetworkVariable<int> _equippedWeaponId = new(-1); // WeaponData 인덱스

    public WeaponData CurrentWeapon => GetWeaponData(_equippedWeaponId.Value);

    [ServerRpc]
    public void EquipWeaponServerRpc(int weaponDataId)
    {
        _equippedWeaponId.Value = weaponDataId;
    }
}
```

- DPS 균형: `attackPower × (1/attackCooldown)` — 등급 내 종류별 DPS 동일하게 설계
- 무기 공격력 수치: 일반 < 희귀 < 영웅 (비율 SerializeField, 밸런스 단계에서 확정)
- 장착 변경: 기존 무기를 월드에 드롭 후 새 무기 장착 (LootManager 연동)

---

## Out of Scope

- 무기 시각 모델 교체 (epic-ui-presentation)
- 강화 시스템 없음 (GDD 명시)
- 무기 특성 시너지 효과 (TraitTreeSystem 밸런스 단계)

---

## QA Test Cases

- **AC-1**: 등급별 공격력 차이
  - Given: 검-일반(attackPower=10), 검-희귀(attackPower=15), 검-영웅(attackPower=22)
  - When: CurrentWeapon.attackPower 비교
  - Then: Common < Rare < Hero 순서 확인

- **AC-2**: 종류별 사거리/속도 차이
  - Given: 단검(range=1.5, cooldown=0.4), 창(range=3.0, cooldown=1.2)
  - When: WeaponData 비교
  - Then: 단검 range < 창 range, 단검 cooldown < 창 cooldown

- **AC-3**: 단일 장착
  - Given: 플레이어 검 장착 상태
  - When: EquipWeaponServerRpc(spearId) 호출
  - Then: _equippedWeaponId = spearId (검 해제됨)

- **AC-4**: DPS 균형 검증
  - Given: 동일 등급 단검/검/메이스/창 WeaponData
  - When: DPS = attackPower / attackCooldown 계산
  - Then: DPS 값이 종류 무관 동일 등급 내 ±10% 이내

- **Edge-1**: 미장착 상태 CurrentWeapon null 안전 처리
  - Given: _equippedWeaponId = -1 (초기값)
  - When: CurrentWeapon 프로퍼티 접근
  - Then: null 반환 또는 예외 없음 (NullReferenceException 금지)

- **Edge-2**: 동일 무기 재장착 idempotent
  - Given: swordId 장착 상태
  - When: EquipWeaponServerRpc(swordId) 재호출
  - Then: _equippedWeaponId = swordId (변화 없음, 부작용 없음)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**: `tests/unit/progression/weapon_system_test.cs`
**Status**: [x] Created — `BeTheKing/Assets/Tests/Unit/Gameplay/weapon_system_test.cs` (7개 NUnit)

---

## Dependencies

- Depends on: epic-core-services Story 004 (LootManager — 무기 드롭 스폰)
- Unlocks: epic-gameplay-systems CombatSystem (무기 스탯 참조 — 별도 스토리)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing
**Deviations**: ADVISORY — Test Evidence 경로 컨벤션 차이 (story: tests/unit/progression/, actual: BeTheKing/Assets/Tests/Unit/Gameplay/)
**Test Evidence**: Logic — BeTheKing/Assets/Tests/Unit/Gameplay/weapon_system_test.cs (7개 테스트, AC-1/2/3/4 + Edge-1/2 커버)
**Code Review**: Complete — APPROVED
