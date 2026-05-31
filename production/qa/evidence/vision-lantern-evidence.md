# QA Evidence: VisionSystem & LanternSystem
**Story**: GS-003
**Date**: 2026-05-25
**Type**: Visual/Feel — 코드 검증 완료, 렌더링 재검증 예정
**Verified by**: /team-qa sprint (code-level analysis — 씬 미구성으로 Play Mode 실행 불가)

## 검증 방식
씬에 VisionSystem/LanternSystem 게임오브젝트가 배치되어 있지 않아 Play Mode 런타임 검증 불가.
코드 분석(소스 파일 직접 리뷰)으로 로직 검증 수행.

---

## 로직 검증 결과 (코드 레벨)

| TC | 항목 | 결과 | 근거 |
|----|------|------|------|
| TC-GS003-1 | 낮 상태 CurrentRadius = float.MaxValue | **PASS** | `FogOfWarRenderFeature.CurrentRadius` 기본값 float.MaxValue; `HandleDayStarted` → `SetFullVision()` → `SetVisionRadius(float.MaxValue)` |
| TC-GS003-3 | 낮→밤 즉시 전환 (보간 없음) | **PASS** | `HandleNightStarted` → `UpdateNightVision()` 동기 호출. 인터폴레이션 없음 |
| TC-GS003-4 | 밤 + 등불 OFF → nightVisionRadius = 8f | **PASS** | `UpdateNightVision()`: `_lantern.IsOn == false` → `nightVisionRadius (8f)` |
| TC-GS003-6 | 밤 + 등불 ON → lanternVisionRadius = 15f | **PASS** | `Toggle()` → `ToggleServerRpc` → `_isOn.Value = true` → `HandleIsOnChanged` → `UpdateNightVision` → `lanternVisionRadius (15f)` |
| TC-GS003-7 | 등불 ON→OFF → nightVisionRadius 즉시 복귀 | **PASS** | 위와 동일 경로, `_isOn.Value = false` → 8f |
| TC-GS003-8 | NetworkVariable<bool> 모든 클라이언트 동기화 | **PASS** | `NetworkVariableReadPermission.Everyone`; `OnValueChanged` 모든 클라이언트 발화 확인 |
| TC-GS003-10 | 싱글턴 중복 방지 | **PASS** | `Awake()`: `Instance != null && Instance != this` → `Destroy(gameObject)` |
| TC-GS003-11 | SessionTimeManager null 안전 구독 | **PASS** | `Start()`: 로컬 변수 null 체크 후 이벤트 구독 (C# ?.event 제약 우회) |

**로직 검증: 8/8 PASS**

---

## 렌더링 검증 (재검증 예정)

| TC | 항목 | 상태 |
|----|------|------|
| TC-GS003-2 | 낮 시간 화면 FOW 오버레이 없음 | **재검증 예정** — FogOfWarRenderFeature stub |
| TC-GS003-5 | 밤 + 등불 OFF 시야 원형 화면 표시 | **재검증 예정** — FogOfWarRenderFeature stub |
| TC-GS003-9 | 타 플레이어 등불 범위 화면 표시 | **재검증 예정** — FogOfWarRenderFeature stub |

`FogOfWarRenderFeature`는 `CurrentRadius` 값만 저장하며, `AddRenderPasses()` 메서드는 stub.
실제 셰이더/RenderPass 연결은 epic-ui-presentation에서 수행 예정.

---

## 조건부 사인오프

**조건**: 로직 검증 8개 전부 PASS + 렌더링 3개 "재검증 예정" 명기

| Role | Name | Status |
|------|------|--------|
| Lead Programmer | — | [x] Conditional APPROVED |
| Designer | — | [x] Conditional APPROVED |

**조건부 승인 근거**: 로직(반경 계산, 이벤트 연결, 싱글턴 안전성) 전부 코드 분석으로 검증 완료. FOW 실제 렌더링은 `FogOfWarRenderFeature` 설계상 stub이며, epic-ui-presentation 연결 후 재검증 필요.

## Notes
- FogOfWarRenderFeature: ScriptableRendererFeature stub — `CurrentRadius` 프로퍼티만 동작, shader/RenderPass 미연결
- LanternSystem은 `IsOwner` 기준 싱글턴 등록 — 각 클라이언트는 자신의 등불 상태만 VisionSystem에 반영
- 타 플레이어 등불 범위 가시화(TC-GS003-9)는 별도 렌더링 레이어 필요 — epic-ui-presentation 범위
