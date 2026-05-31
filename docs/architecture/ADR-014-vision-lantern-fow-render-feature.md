# ADR-014: VisionSystem & LanternSystem — URP Render Feature FOW + NetworkVariable 패턴

## Status
Accepted

## Date
2026-05-25

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6.3 LTS |
| **Domain** | Rendering + Networking |
| **Knowledge Risk** | HIGH — URP Custom Render Feature는 Unity 6에서 변경됨 |
| **References Consulted** | `docs/engine-reference/unity/modules/networking.md` |
| **Post-Cutoff APIs Used** | URP Custom Render Feature (ScriptableRendererFeature), NetworkVariable<bool> |
| **Verification Required** | ScriptableRendererFeature.SetupRenderPasses() 시그니처 Unity 6.3 확인 필요 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-004 (Network Topology — LanternSystem NetworkVariable) |
| **Enables** | Story GS-003 VisionSystem & LanternSystem 구현 |
| **Blocks** | GS-007 AssassinNPCAI (낮/밤 시야값 참조) |
| **Ordering Note** | SessionTimeManager 이벤트 구독 의존 — Foundation Layer 완료 후 구현 |

## Context

### Problem Statement
GDD의 VisionSystem은 낮/밤에 따라 FOW(Fog of War) 반경을 전환하고, 등불 ON 시 반경을 확장한다. 등불 상태는 서버 권위로 동기화하여 다른 플레이어가 등불 범위를 시각화할 수 있어야 한다.

### Constraints
- Unity 6.3 LTS URP 파이프라인 사용
- LanternSystem 상태는 NetworkVariable로 서버 권위 동기화
- FOW 쉐이더 구현은 Out of Scope (epic-ui-presentation)
- 낮/밤 전환은 SessionTimeManager 이벤트 구독으로 처리

### Requirements
- 낮: FOW 비활성 또는 전체 맵 가시화
- 밤: 캐릭터 주변 nightVisionRadius 내만 가시화
- 등불 ON: lanternVisionRadius로 확장
- 등불 상태: NetworkVariable<bool>로 서버 권위, 타 클라이언트 읽기 가능

## Decision

**VisionSystem(MonoBehaviour) + LanternSystem(NetworkBehaviour) 분리 패턴을 채택한다.**

`VisionSystem`은 클라이언트 전용 MonoBehaviour로 FOW Render Feature 파라미터를 조작. `LanternSystem`은 NetworkBehaviour로 `NetworkVariable<bool> _isOn`을 관리. VisionSystem이 LanternSystem의 IsOn을 참조하여 반경을 결정.

FOW 렌더링은 `FogOfWarRenderFeature` (ScriptableRendererFeature 서브클래스)에 위임 — 쉐이더 구현은 Out of Scope이므로 `SetVisionRadius(float)` 인터페이스만 정의.

### Architecture Diagram

```
SessionTimeManager
  ├─ OnDayStarted  → VisionSystem.SetFullVision()    → FogOfWarRenderFeature.SetVisionRadius(∞)
  └─ OnNightStarted → VisionSystem.UpdateNightVision() → FogOfWarRenderFeature.SetVisionRadius(r)

LanternSystem
  └─ NetworkVariable<bool> _isOn
       ├─ Toggle() [IsOwner] → ToggleServerRpc → 서버에서 _isOn 반전
       └─ OnValueChanged → VisionSystem.UpdateNightVision() (로컬 클라이언트)

VisionSystem.UpdateNightVision():
  radius = LanternSystem.IsOn ? lanternVisionRadius : nightVisionRadius
  FogOfWarRenderFeature.SetVisionRadius(radius)
```

### Key Interfaces

```csharp
/// <summary>클라이언트 전용. FOW Render Feature 파라미터를 조작한다.</summary>
public class VisionSystem : MonoBehaviour
{
    [SerializeField] private float nightVisionRadius = 8f;
    [SerializeField] private float lanternVisionRadius = 15f;
    [SerializeField] private FogOfWarRenderFeature _fowFeature;  // Inspector 연결

    private LanternSystem _lantern;

    /// <summary>SessionTimeManager.OnDayStarted에서 호출.</summary>
    public void SetFullVision();

    /// <summary>SessionTimeManager.OnNightStarted 또는 등불 상태 변경 시 호출.</summary>
    public void UpdateNightVision();
}

/// <summary>등불 ON/OFF 상태를 서버 권위로 관리한다.</summary>
public class LanternSystem : NetworkBehaviour
{
    private readonly NetworkVariable<bool> _isOn = new(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public bool IsOn => _isOn.Value;

    /// <summary>로컬 플레이어가 등불 토글 요청. IsOwner 가드.</summary>
    public void Toggle();

    [ServerRpc]
    private void ToggleServerRpc();
}

/// <summary>FOW 쉐이더 파라미터 인터페이스 (쉐이더 구현은 Out of Scope).</summary>
public class FogOfWarRenderFeature : ScriptableRendererFeature
{
    /// <summary>FOW 마스크 반경 설정. float.MaxValue = 전체 가시화.</summary>
    public void SetVisionRadius(float radius);

    public override void Create() { }
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }
}
```

### Implementation Guidelines

1. **VisionSystem Start()**: `SessionTimeManager.Instance?.OnDayStarted += _ => SetFullVision()` 등 null-safe 구독. SessionTimeManager 미구현 시 기본값(낮 상태)으로 시작.
2. **LanternSystem.Toggle()**: `if (!IsOwner) return` 가드 → `ToggleServerRpc()`.
3. **OnValueChanged 연동**: `_isOn.OnValueChanged`에서 로컬 VisionSystem 갱신. `LanternSystem.OnNetworkSpawn()`에서 구독.
4. **FogOfWarRenderFeature stub**: 쉐이더 미구현 시 `SetVisionRadius`가 float 값을 저장만 하는 스텁으로 동작. 실제 FOW 적용은 epic-ui-presentation에서 연결.
5. **낮 전체 가시화**: `SetVisionRadius(float.MaxValue)` 또는 별도 플래그로 FOW 비활성화.

## Alternatives Considered

### Alternative 1: NetworkVariable<float> 반경 동기화
- **Description**: VisionRadius를 NetworkVariable로 서버에서 직접 동기화
- **Cons**: 클라이언트마다 시야가 다름(개인 FOW) — 서버 단일 값으로 표현 불가
- **Rejection Reason**: FOW는 로컬 클라이언트 렌더링 — 서버 동기화 불필요

### Alternative 2: Built-in URP 2D Light
- **Description**: URP 2D 라이트 시스템으로 시야 표현
- **Cons**: 3D 환경에서 2D 라이트 부적합
- **Rejection Reason**: GDD의 3D 탑다운 환경에 맞지 않음

## Consequences

### Positive
- LanternSystem 상태가 서버 권위 — 토글 치트 불가
- VisionSystem이 순수 클라이언트 렌더링 — 서버 부하 없음
- FOW 쉐이더 구현과 완전히 분리 (인터페이스만 의존)

### Negative
- FogOfWarRenderFeature stub이 있어 런타임 FOW 시각 효과 없음 (epic-ui-presentation 완료 전까지)
- SessionTimeManager null-safe 처리 필요

### Risks
- **ScriptableRendererFeature API**: Unity 6.3에서 AddRenderPasses 시그니처 변경 가능 — stub 구현으로 위험 격리
- **SessionTimeManager null**: null-safe 구독으로 처리

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `02-gameplay-systems.md` | "낮 전체 가시화, 밤 반경 제한" | VisionSystem.SetFullVision() / UpdateNightVision() |
| `02-gameplay-systems.md` | "등불 ON 시 반경 확장" | LanternSystem.IsOn → lanternVisionRadius 선택 |
| `02-gameplay-systems.md` | "등불 범위 타인에게 가시화" | NetworkVariable<bool> 전체 클라이언트 읽기 |

## Performance Implications
- **CPU**: SessionTimeManager 이벤트 처리 1회/전환 — 무시 가능
- **Network**: NetworkVariable<bool> 토글 시 NGO delta — 무시 가능
- **Rendering**: FOW 쉐이더 비용은 epic-ui-presentation 구현 시 측정 예정

## Migration Plan
신규 구현 — 마이그레이션 불필요.

## Validation Criteria
- VisionSystem.UpdateNightVision() 호출 시 FogOfWarRenderFeature.SetVisionRadius 파라미터 확인
- LanternSystem Toggle → NetworkVariable 반전 확인
- 낮 상태에서 SetFullVision → float.MaxValue 전달 확인

## Related Decisions
- ADR-005: StaminaSystem NetworkVariable 패턴 (LanternSystem 동일 패턴)
- ADR-004: Network Topology Host-Client (서버 권위 원칙)
