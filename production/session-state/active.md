# Session State — BeTheKing

<!-- STATUS -->
Epic: Polish
Feature: NPC 프리팹 + 위장 시스템
Task: POLISH-001 (NPC 프리팹 3종) — 다음 세션 시작 지점
<!-- /STATUS -->

## 현재 포커스 (2026-06-01 업데이트)

**Sprint 7 진행 중 (2026-06-01 ~ 2026-06-14). Polish 페이즈.**  
오늘 세션: Unity URP 패키지 캐시 버그 수정 완료. 게임 개발 작업 재개 가능 상태.

---

## 다음 세션 시작 순서

### Step 1 — 즉시 시작 가능: POLISH-001
```
/dev-story production/sprints/sprint-007.md#POLISH-001
```
**작업 내용:**
- Capsule 프리팹 3종 생성: CivilianNPC, AssassinNPC, PrinceNPC
- 직업별 색상 머티리얼 3~4종
- NPCManager Inspector에 `_civilianPrefab` / `_assassinPrefab` / `_princePrefab` 연결
- Play Mode에서 NPC 스폰 확인 (NpcPlacementConfig CivilianPerZone=1, ≤5 NPC)

**관련 파일:**
- `BeTheKing/Assets/Scripts/CoreServices/NPCManager.cs`
- `BeTheKing/Assets/Scripts/GameplaySystems/CivilianNPCAI.cs`
- `design/NPC.md` — NPC FSM 설계 기준
- `production/epics/epic-gameplay-systems/story-007-assassin-npc-ai.md`

### Step 2 — POLISH-001 완료 후: POLISH-002
```
/dev-story production/sprints/sprint-007.md#POLISH-002
```
DisguiseSystem MVP: 플레이어 직업 ID → CivilianNpc 색상 매칭

### Step 3 — 병렬 가능 (사용자 직접): PROF-001
Unity Profiler 베이스라인 캡처 (POLISH-001 완료 후)
- Host 모드 + MVP config (≤5 NPC)
- `production/qa/profiler-baseline-sprint7.md` 생성

### Step 4 — Should Have (시간 여유 시)
- `ART-001`: `/art-bible` → `design/art/art-bible.md`
- `UX-001`: `/ux-design hud` → `design/ux/hud.md`

---

## 오늘 세션 완료 내역 (2026-06-01)

### URP 캐시 버그 수정
- **증상**: Unity 캐시 삭제 후 4개 컴파일 오류 (`CS0234` `CS0246` — URP 타입 없음)
- **근본 원인**: `add_package`로 URP registry 버전이 잘못 설치됨. 이 프로젝트 URP는 `source: "builtin"` (Unity 설치 내장)인데, registry 버전의 asmdef 의존성 GUID 2개가 built-in 생태계에 없어서 컴파일 파이프라인 전체에서 URP Runtime이 제외됨.
- **해결**: registry 버전 PackageCache 삭제 → built-in URP 강제 재임포트 (`ImportAsset` + `ImportRecursive | ForceUpdate`)
- **상세**: `docs/주요-버그.md` BUG-001 참조

### 버그 아카이브 생성
- `docs/주요-버그.md` — 주요 버그 아카이브 신규 생성 (BUG-001 수록)
- `CLAUDE.md` — 버그 아카이브 링크 추가

---

## Sprint 7 현황 (2026-06-01 기준)

| Task | 상태 | 비고 |
|------|------|------|
| POLISH-001 | ⬜ 미시작 | 다음 세션 1순위 |
| POLISH-002 | ⬜ 미시작 | POLISH-001 후 |
| PROF-001 | ⬜ 미시작 | 사용자 직접, POLISH-001 후 병렬 |
| PLAY-002 | ⬜ 미시작 | 사용자 직접 |
| GATE-002 | ⬜ 미시작 | PROF-001, PLAY-002 후 |
| ART-001 | ⬜ 미시작 | Should |
| UX-001 | ⬜ 미시작 | Should |
| PLAY-003 | ⬜ 미시작 | Should |

---

## 중요 컨텍스트

- `production/review-mode.txt` = "full" (디렉터 패널 자동 실행)
- `production/stage.txt` = "Polish" (2026-05-31 게이트 통과)
- Unity 버전: 6000.4.9f1 / URP 17.4.0 (built-in)
- **URP 주의**: `add_package com.unity.render-pipelines.universal` 절대 금지. built-in이므로 수동 설치 불가.
- Windows 빌드 경로: `BeTheKing/Builds/Windows/BeTheKing.exe` (NetworkAutoConnect 탑재)
- 한국어 TMP 폰트: TODO 주석 3건 (DayNightUI/GameOverUI/HUDManager) — 폰트 임포트 후 교체 예정
- tech-debt-register.md에 기록된 주요 부채:
  - VE-002/003 ClientRpc 이벤트 패턴
  - _alivePlayers 휘발 이슈
  - RoyalGaugeSystem RPC throttle (DEBT-001)
  - GameOverUI 가드 (DEBT-002)
