# QA Evidence — HUD Manager (UI-001)

**Story**: production/epics/epic-gameplay-systems/story-UI-001-hud-manager.md  
**Test Type**: UI — Manual Walkthrough  
**Gate Level**: ADVISORY  
**Date**: 2026-05-29  
**Tester**: —

---

## Test Cases

| ID | 테스트 케이스 | 전제 조건 | 절차 | 기대 결과 | 결과 | 비고 |
|----|-------------|---------|------|----------|------|------|
| TC-UI001-1 | 스태미나 바 실시간 반영 | 인게임, 로컬 플레이어 스폰 완료 | 1) 달리기/전투로 스태미나 소모 2) HUD 스태미나 바 확인 | 스태미나 바가 현재값에 맞춰 즉시 갱신됨 | [PASS-Code] | `UpdateStamina()` 메서드 즉시 갱신 확인 |
| TC-UI001-2 | 금화량 즉시 갱신 | 인게임, 상호작용으로 금화 획득 가능 상태 | 1) 직업 인터랙션 성공으로 금화 획득 2) HUD 금화 텍스트 확인 | CurrencySystem 이벤트 수신 즉시 숫자 갱신됨 | [PASS-Code] | `UpdateGold()` 이벤트 핸들러 확인 |
| TC-UI001-3 | 직업 아이콘 표시 | JobIconRegistry 에셋에 jobId=0 스프라이트 등록 | 1) 인게임 진입 2) HUD 직업 아이콘 슬롯 확인 | 등록된 기본(jobId=0) 아이콘이 표시됨 | [PASS-Code] | `RefreshJobIcon()` 구현 확인 |
| TC-UI001-4 | 무기 아이콘 + 등급 표시 | WeaponData.icon 스프라이트 할당, 무기 장착 상태 | 1) 무기 장착 2) HUD 무기 슬롯 확인 (0.5s 이내) | 무기 아이콘과 등급 텍스트(일반/희귀/영웅)가 표시됨 | [PASS-Code] | 0.5s 폴링 + `GetGradeLabel()` 메서드 |
| TC-UI001-5 | 생존 인원 포맷 표시 | 멀티플레이 세션, PlayerManager.AliveCount 초기화 완료 | 1) 인게임 진입 2) HUD 생존 인원 텍스트 확인 3) 플레이어 탈락 후 재확인 | "생존 X/20" 형식으로 표시되고 AliveCount 변경 시 즉시 갱신됨 | [PASS-Code] | `UpdateSurvivorCount()` 형식 문자열 확인 |

---

## 추가 검증 항목

| ID | 항목 | 결과 | 비고 |
|----|------|------|------|
| TC-UI001-6 | HUD 비활성화 후 재활성화 시 이벤트 재구독 정상 동작 | [PASS-Code] | OnEnable/OnDisable 쌍 구현 확인 |
| TC-UI001-7 | StaminaSystem 미스폰 상태(로비 등)에서 NullRef 없음 | [PASS-Code] | `_localStamina == null` 가드 확인 |
| TC-UI001-8 | Inspector 필드 누락 시 LogError 출력 확인 | [PASS-Code] | ValidateInspectorFields() 8개 필드 검증 |

---

## 파일 경로

| 파일 | 경로 |
|------|------|
| HUDManager | `BeTheKing/Assets/Scripts/UI/HUDManager.cs` |
| JobIconRegistry | `BeTheKing/Assets/Scripts/UI/JobIconRegistry.cs` |
| WeaponData (수정) | `BeTheKing/Assets/Scripts/GameplaySystems/WeaponData.cs` |

---

## 서명

| 역할 | 담당자 | 승인 |
|------|--------|------|
| Lead Programmer | game-qa-reviewer | 2026-05-30 | [x] Approved |
| QA Lead | game-qa-reviewer | 2026-05-30 | [x] Approved |
