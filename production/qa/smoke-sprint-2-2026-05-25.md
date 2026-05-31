# Smoke Check Report
**Date**: 2026-05-25
**Sprint**: Sprint 2 — Gameplay 핵심 루프 구현
**Engine**: Unity 6.3 LTS
**QA Plan**: `production/qa/qa-plan-sprint-2-2026-05-25.md`
**Argument**: sprint

---

## Automated Tests

**Status**: NOT RUN — Unity 테스트는 에디터 또는 CI 파이프라인에서 실행 필요

*수동 확인 권장: Unity Test Runner(Window > General > Test Runner)에서 Edit Mode + Play Mode 전체 실행.*

---

## Test Coverage

| Story | Type | Test File | Coverage Status |
|-------|------|-----------|----------------|
| GS-001 StaminaSystem | Logic | `BeTheKing/Assets/Tests/Unit/Gameplay/stamina_system_test.cs` | COVERED |
| PE-001 CurrencySystem | Logic | `BeTheKing/Assets/Tests/Unit/Gameplay/currency_system_test.cs` | COVERED |
| PE-004 WeaponSystem | Logic | `BeTheKing/Assets/Tests/Unit/Gameplay/weapon_system_test.cs` | COVERED |
| GS-002 MovementSystem & FootprintSystem | Integration | `BeTheKing/Assets/Tests/Integration/Gameplay/movement_footprint_test.cs` | COVERED |
| GS-004 SuspicionSystem | Integration | `BeTheKing/Assets/Tests/Integration/Gameplay/suspicion_system_test.cs` | COVERED |
| GS-006 GeneralInteractionSystem | Integration | `BeTheKing/Assets/Tests/Integration/Gameplay/general_interaction_test.cs` | COVERED |
| PE-002 LevelSystem | Logic | `BeTheKing/Assets/Tests/Unit/Progression/level_system_test.cs` | COVERED |
| PE-005 FameSystem | Logic | `BeTheKing/Assets/Tests/Unit/Progression/fame_system_test.cs` | COVERED |
| GS-009 CollapsedState | Logic | `BeTheKing/Assets/Tests/Unit/Gameplay/collapsed_state_test.cs` | COVERED |
| GS-010 TheftSystem | Logic | `BeTheKing/Assets/Tests/Unit/Gameplay/theft_system_test.cs` | COVERED |
| GS-005 JobInteractionSystem | Logic | `BeTheKing/Assets/Tests/Unit/Gameplay/job_interaction_test.cs` | COVERED |
| GS-003 VisionSystem & LanternSystem | Visual/Feel | `production/qa/evidence/vision-lantern-evidence.md` | MANUAL |
| PE-003 TraitTreeSystem | Integration | `BeTheKing/Assets/Tests/Integration/Progression/trait_tree_system_test.cs` | COVERED |

**Summary**: 12 covered, 1 manual, 0 missing, 0 expected.

---

## Manual Smoke Checks

- [x] 컴파일 오류 해결됨 — 3건 수정 완료 (상세 내용은 아래 참조)
- [-] 새 게임/세션 시작 — 에디터 Play 모드 실행 후 확인 필요
- [-] 스태미나/Collapsed 시스템 — 에디터 실행 후 확인 필요
- [-] 직업 상호작용 스킬 체크 — 에디터 실행 후 확인 필요
- [-] 이전 스프린트 기능 회귀 — 에디터 실행 후 확인 필요
- [-] Save/Load — N/A (미구현)
- [-] 성능 — 미확인

---

## 컴파일 오류 수정 내역 (Smoke Check 중 발견 및 즉시 해결)

| 파일 | 오류 | 수정 내용 |
|------|------|-----------|
| `BeTheKing/Assets/Scripts/GameplaySystems/BeTheKing.GameplaySystems.asmdef` | URP 어셈블리 참조 누락 → `ScriptableRendererFeature` 컴파일 오류 | `Unity.RenderPipelines.Universal.Runtime` 참조 추가 |
| `BeTheKing/Assets/Scripts/GameplaySystems/FootprintSystem.cs` | `FootprintSystem.Instance` 정의 없음 | `static Instance` + `OnNetworkSpawn`/`OnNetworkDespawn` IsOwner 등록 패턴 추가 |
| `BeTheKing/Assets/Scripts/GameplaySystems/VisionSystem.cs` | `SessionTimeManager.Instance?.OnDayStarted += ...` — C# 이벤트 `?.` 구독 불가 | 로컬 변수 null 체크 패턴으로 변경 |

---

## Missing Test Evidence

없음 — 모든 Logic/Integration 스토리에 테스트 파일 존재.

---

## Verdict: PASS WITH WARNINGS

- 컴파일 오류 3건 수정 완료 — 빌드 차단 요소 해소
- Automated Tests NOT RUN — Unity Test Runner에서 수동 실행 권장
- GS-003 Vision/Lantern — Visual/Feel 수동 사인오프 대기

**다음 단계**: Unity Test Runner 확인 후 `/team-qa sprint` 실행
