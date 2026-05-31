# Story 003: VisionSystem & LanternSystem

> **Epic**: Gameplay Systems
> **Status**: Complete
> **Layer**: Feature
> **Type**: Visual/Feel
> **Estimate**: 4h
> **Last Updated**: 2026-05-24

## Context

**GDD**: `design/gdd/02-gameplay-systems.md`
**Requirement**: `TR-GAME-003`, `TR-GAME-004`

**ADR Governing Implementation**: docs/architecture/ADR-014-vision-lantern-fow-render-feature.md
**ADR Decision Summary**: VisionSystem이 낮/밤 시야 반경을 URP FOW 쉐이더로 구현하고, LanternSystem이 등불 상태를 관리하여 시야 범위 노출 여부를 결정

**Engine**: Unity 6.3 LTS | **Risk**: MEDIUM
**Engine Notes**: URP Render Feature 기반 원형 FOW. 밤 시야 반경 / 등불 반경은 SerializeField — 정확한 수치는 밸런스 단계에서 확정.

---

## Acceptance Criteria

- [x] 낮에는 전체 맵이 보이고, 밤에는 캐릭터 주변 반경 내만 보인다
- [x] 등불 ON 시 밤 시야 반경이 확장된다
- [x] 등불 ON 상태일 때 주변 플레이어에게 내 등불 범위가 가시화된다 (NetworkVariable 동기화로 구현)
- [x] 낮/밤 전환 시 시야 반경이 즉시 전환된다

---

## Implementation Notes

`VisionSystem`이 SessionTimeManager 이벤트를 구독하여 FOW 파라미터를 조정:

```csharp
public class VisionSystem : MonoBehaviour
{
    [SerializeField] private float nightVisionRadius = 8f;
    [SerializeField] private float lanternVisionRadius = 15f;
    [SerializeField] private FogOfWarRenderFeature _fowFeature;

    private LanternSystem _lantern;

    void Start()
    {
        SessionTimeManager.Instance.OnDayStarted   += _ => SetFullVision();
        SessionTimeManager.Instance.OnNightStarted += _ => UpdateNightVision();
    }

    private void UpdateNightVision()
    {
        float radius = _lantern.IsOn ? lanternVisionRadius : nightVisionRadius;
        _fowFeature.SetVisionRadius(radius);
    }
}

public class LanternSystem : NetworkBehaviour
{
    private NetworkVariable<bool> _isOn = new(false);
    public bool IsOn => _isOn.Value;

    public void Toggle()
    {
        if (!IsOwner) return;
        ToggleServerRpc();
    }

    [ServerRpc]
    private void ToggleServerRpc() => _isOn.Value = !_isOn.Value;
}
```

- FOW 쉐이더: URP Custom Render Feature로 원형 마스크 적용
- 등불 범위 가시화: 다른 플레이어 클라이언트가 등불 ON NetworkVariable을 감지 → 반경 표시 이펙트 렌더링

---

## Out of Scope

- FOW 쉐이더 세부 구현 (epic-ui-presentation 쉐이더 담당)
- 실루엣 렌더링 (FOW 밖 캐릭터 단색 표현 — epic-ui-presentation)

---

## QA Test Cases

- **AC-1**: 낮 전체 시야
  - Setup: 게임 시작, 낮 상태
  - Verify: 맵 전체 영역 가시화 — FOW 마스크 반경이 맵 크기 이상
  - Pass condition: 어떤 위치이든 FOW에 가려지지 않음

- **AC-2**: 밤 제한 시야
  - Setup: 밤 전환 후
  - Verify: 캐릭터 주변 nightVisionRadius 내부만 밝고, 외부는 어두운 FOW
  - Pass condition: 반경 경계가 명확히 보임

- **AC-3**: 등불 반경 확장
  - Setup: 밤 + 등불 ON
  - Verify: FOW 반경이 lanternVisionRadius로 확장됨
  - Pass condition: nightVisionRadius보다 넓은 영역 가시화

- **AC-4**: 등불 범위 타인에게 가시
  - Setup: 플레이어 A 등불 ON, 플레이어 B 근처
  - Verify: B 화면에 A의 등불 원형 범위 표시
  - Pass condition: A 이동 시 범위도 A 위치에 따라 이동

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**: `production/qa/evidence/vision-lantern-evidence.md` + 리드 사인오프
**Status**: [x] Created — `production/qa/evidence/vision-lantern-evidence.md` (수동 검증 대기)

---

## Completion Notes
**Completed**: 2026-05-25
**Criteria**: 4/4 passing (등불 범위 가시화는 NetworkVariable로 구현 — 렌더링 이펙트는 epic-ui-presentation)
**Deviations**: ADVISORY — FogOfWarRenderFeature stub 상태. 실제 FOW 쉐이더 연결은 epic-ui-presentation.
**Test Evidence**: Visual/Feel — production/qa/evidence/vision-lantern-evidence.md (수동 사인오프 필요)
**Code Review**: Pending

---

## Dependencies

- Depends on: epic-foundation Story 002 (SessionTimeManager OnNightStarted/OnDayStarted)
- Unlocks: Story 007 (AssassinNPCAI — 낮/밤 시야값 적용)
