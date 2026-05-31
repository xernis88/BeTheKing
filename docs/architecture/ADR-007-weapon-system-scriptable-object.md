# ADR-007: WeaponSystem — ScriptableObject 데이터 + NetworkVariable<int> 장착 동기화

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS |
| **Domain** | Networking / Core |
| **Knowledge Risk** | MEDIUM — NGO 2.3.2 + ScriptableObject, verified |
| **References Consulted** | `docs/engine-reference/unity/modules/networking.md`, ADR-004 |
| **Post-Cutoff APIs Used** | `NetworkVariable<int>` (NGO 2.3.2) — confirmed stable |
| **Verification Required** | ScriptableObject 배열 인덱스가 모든 클라이언트에서 동일 순서로 로드되는지 확인 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-004 (NGO Host-Client 토폴로지, Accepted) |
| **Enables** | PE-004 WeaponSystem 구현, 향후 CombatSystem (무기 스탯 참조) |
| **Blocks** | None |
| **Ordering Note** | ADR-004 Accepted 후 구현 시작 |

## Context

### Problem Statement
4종 × 3등급 = 12개 무기의 스탯(공격력, 사거리, 공격속도)을 정의하고, 플레이어가 장착한 무기를 서버 권위로 동기화해야 한다.

### Constraints
- 무기 스탯은 밸런스 단계에서 자주 변경 예정 → 코드 수정 없이 Inspector에서 조정 가능해야 함
- 장착 상태는 모든 클라이언트에 동기화 필요 (타인이 내 무기를 볼 수 있어야 함)
- 강화 시스템 없음 (GDD 명시)

## Decision

무기 스탯을 `WeaponData : ScriptableObject`로 정의하고 배열로 등록. 장착 상태는 배열 인덱스를 `NetworkVariable<int>`로 동기화. CombatSystem은 `CurrentWeapon` 프로퍼티를 통해 스탯에 접근.

### Key Interfaces

```csharp
[CreateAssetMenu(menuName = "BeTheKing/WeaponData")]
public class WeaponData : ScriptableObject
{
    public WeaponType type;       // Dagger, Sword, Mace, Spear
    public WeaponGrade grade;     // Common, Rare, Hero
    public float attackPower;     // 밸런스 시 확정
    public float attackRange;
    public float attackCooldown;  // 1/공격속도
    public float Dps => attackPower / attackCooldown; // 계산 프로퍼티
}

public enum WeaponGrade { Common = 0, Rare = 1, Hero = 2 }
public enum WeaponType  { Dagger, Sword, Mace, Spear }

public class WeaponSystem : NetworkBehaviour
{
    [SerializeField] private WeaponData[] _weaponDatabase; // Inspector에서 등록
    private NetworkVariable<int> _equippedWeaponId = new(-1);

    public WeaponData CurrentWeapon => GetWeaponData(_equippedWeaponId.Value);

    [ServerRpc]
    public void EquipWeaponServerRpc(int weaponDataId) { ... }
}
```

### Implementation Guidelines
1. `WeaponData`는 `BeTheKing/Assets/Data/Weapons/` 아래 asset으로 생성
2. `_equippedWeaponId = -1`: 미장착 상태, `CurrentWeapon`은 null 반환 (null 안전 처리 필수)
3. `EquipWeaponServerRpc`: 서버에서 인덱스 유효성 검증 후 `_equippedWeaponId.Value` 변경
4. `_weaponDatabase`는 모든 클라이언트에서 동일한 순서로 설정 (ScriptableObject는 네트워크 전송 불가)

## Alternatives Considered

### 무기 데이터를 NetworkVariable<WeaponData>로 동기화
- **Rejection Reason**: ScriptableObject는 NGO 직렬화 불가. 인덱스 참조 방식이 표준 패턴.

### 무기별 개별 NetworkObject 스폰
- **Rejection Reason**: 불필요한 복잡도. 스탯은 공유 데이터, 장착 상태만 동기화하면 충분.

## Consequences

### Positive
- ScriptableObject → Inspector에서 밸런스 조정 즉시 반영 (코드 수정 없음)
- 인덱스 동기화 → 네트워크 부하 최소 (int 1개)

### Negative
- `_weaponDatabase` 배열 순서가 모든 클라이언트에서 동일해야 함 (빌드 시 보장)

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `03-progression-economy.md` | 무기 등급 3단계(일반/희귀/영웅), 종류 4가지 | WeaponGrade, WeaponType enum + ScriptableObject |
| `03-progression-economy.md` | DPS는 등급 내 종류 무관 균형 | `Dps = attackPower / attackCooldown` 계산 프로퍼티로 검증 가능 |
| `03-progression-economy.md` | 한 번에 한 무기만 장착 | `_equippedWeaponId` 단일 NetworkVariable |

## Performance Implications
- **CPU**: ScriptableObject 배열 인덱스 접근 — O(1), 무시 가능
- **Network**: int 1개 NetworkVariable — 무시 가능

## Migration Plan
신규 구현 — 마이그레이션 없음.

## Related Decisions
- ADR-004: NGO Host-Client 토폴로지
- ADR-005: StaminaSystem (NetworkVariable 패턴 참조)
