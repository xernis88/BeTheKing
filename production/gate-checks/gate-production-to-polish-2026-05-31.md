# Gate Check: Production → Polish

**날짜**: 2026-05-31
**실행**: gate-check skill (review-mode: full)
**판정**: **FAIL**

---

## 필수 아티팩트: 9/11

| 항목 | 상태 |
|------|------|
| 코드 서브시스템 구조 (Foundation/CoreServices/GameplaySystems/UI) | ✅ |
| 코어 메커닉 GDD 구현 — DisguiseSystem 미구현 (systems-index ✅ 오표기) | ⚠️ 부분 |
| End-to-end 게임플레이 — NPC 프리팹 0개, 군중 미성립 | ⚠️ 부분 |
| Unit/Integration 테스트 파일 | ✅ |
| Logic 스토리 unit test 전부 (236/236 PASS) | ✅ |
| Smoke check PASS (smoke-2026-05-30-sprint6.md) | ✅ |
| QA 플랜 (qa-plan-sprint-6-2026-05-30.md) | ✅ |
| QA 사인오프 APPROVED WITH CONDITIONS | ✅ |
| 플레이테스트 3회 이상 — **1회만** | ❌ |
| 플레이테스트 커버리지 (신규/중반/난이도) | ❌ |
| Fun hypothesis 검증 | ⚠️ 미확인 |

---

## 품질 체크: 4/10

| 항목 | 상태 |
|------|------|
| 테스트 통과 (236/236) | ✅ |
| Critical/Blocker 버그 없음 | ✅ |
| 성능 예산 문서화 | ✅ |
| 서버 권위·신원 은폐 구현 정확 | ✅ |
| 코어 루프 GDD 대로 작동 — NPC 군중/위장 미성립 | ❌ |
| 성능 예산 실측 — 프로파일링 0건 | ❌ |
| 구현 화면에 UX 스펙 대응 — design/ux/ 없음 | ❌ |
| 패턴 라이브러리 최신화 — 없음 | ❌ |
| 혼란 루프 없음 확인 | ❌ 미검증 |
| 접근성 규정 준수 | ❌ |

---

## 디렉터 패널

| 디렉터 | 판정 | 핵심 |
|--------|------|------|
| Creative Director | **NOT READY** | NPC 프리팹 0개, DisguiseSystem 없음, 코어 판타지 미검증 |
| Technical Director | **NOT READY** | NpcPlacementConfig ~80 NPC vs ADR-003 ≤5, 성능 베이스라인 없음 |
| Producer | CONCERNS | 멀티플레이 실측 0회, milestone/risk-register/ux 없음 |
| Art Director | CONCERNS | art-bible 없음, UX 스펙 없음, 실 에셋 0종 |

---

## 블로커

### B1. NPC 군중 미성립 — 코어 판타지 런타임 달성 불가 [CD]
- Civilian/Assassin/Prince NPC 프리팹 없음 → NPCManager 스폰 불가
- `DisguiseSystem.cs` 없음 → 직업 복장 구별 없음
- `NPCManager.cs:289` 주석: "비주얼 메시 교체는 DisguiseSystem 담당 (Out of Scope)"
- `systems-index.md:80` DisguiseSystem ✅ 표기 → **오표기, 수정 필요**

### B2. NpcPlacementConfig 기본값 ADR-003 위반 [TD]
- `NpcPlacementConfig.cs:20` `CivilianPerZone=17` × 4구역 ≈ 80 NPC
- ADR-003 MVP 이연 조건: "NPC ≤ 5에서만 개별 Update() 허용"
- PrinceNPCAI.Update() 매프레임 Physics.OverlapSphere — AI 예산 2ms 초과 확실
- 경로 A: `CivilianPerZone=1`로 낮추기 (즉시 가능)

### B3. 성능 베이스라인 없음 [TD]
- 예산은 정의됨, 실측 0건
- Polish("측정된 것을 연마") 정의상 필수

---

## 최소 해소 경로

### 경로 A — MVP 범위 정렬 (권장, 1~2일)
1. `NpcPlacementConfig.CivilianPerZone = 1` (총 NPC ≤ 5)
2. DisguiseSystem → Polish 공식 이연, `systems-index.md` 상태 정정
3. NPC 프리팹 최소판 (Capsule + 색상 차별화)
4. Profiler 1회 캡처 (MVP config 기준)
5. NPC 포함 2인 이상 플레이테스트 1회

### 경로 B — 코어 판타지 완성 후 진입 (1~2주)
1. DisguiseSystem 최소 구현 (직업별 메시 스왑)
2. NPC 프리팹 3종 제작
3. Profiler 캡처
4. 다인 플레이테스트

---

## Concerns (Polish 진입 후)

1. 멀티플레이 실측 0회 — Sprint 7 첫 주
2. design/ux/ 없음 — `design/ux/hud.md` 최소 작성
3. art-bible 없음 — 에셋 조달 전 최소판(비율/팔레트/수락 기준)
4. 플레이테스트 1/3 — B1 해소 후 추가 세션
5. sprint-status.yaml/active.md stale

---

## Chain-of-Verification

- NpcPlacementConfig.cs:20 `CivilianPerZone=17` 직접 확인 [TOOL ACTION]
- DisguiseSystem 파일 검색 → 없음 + NPCManager.cs:289 "Out of Scope" 주석 [TOOL ACTION]
- PASS로 관대하게 본 항목 재검토: "end-to-end 가동" → ⚠️ 하향
- 추가 블로커: NPC 프리팹 부재 독립 확인
- Fail 조건 해소 가능 여부: YES (경로 A)

**Chain-of-Verification: FAIL 유지 (CD+TD 블로커 실증 확인)**
