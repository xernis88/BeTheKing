# Session State — BeTheKing

<!-- STATUS -->
Epic: Sprint-002/003 마무리
Feature: B-06 + PLAY-003 런타임 대기
Task: Unity 빌드 실행 후 → Sprint Retrospective → Sprint-003 오픈
<!-- /STATUS -->

## 다음 세션 진입 즉시 할 일

**순서:**
1. **B-06 (Unity 직접)** — `_DevScene` → Host Start → Start Game → WASD 이동 + AssassinNPC 피격 사망 확인
2. **PLAY-003 (Unity 직접)** — `production/qa/playtest-guide-PLAY-003.md` 체크리스트 실행 (에디터+빌드 2인 세션)
3. **Sprint-002 마무리** — Producer 서명 + Retrospective (`/retrospective`)
4. **Sprint-003 공식 오픈** — `/sprint-plan` (이미 스토리 전원 Complete, DoD 체크만)

---

## 이번 세션 완료 (2026-06-06)

| 작업 | 내용 |
|------|------|
| C-06 | HealthSystem `_currentHp`/`_isDead` → NetworkVariable (Host Migration 대응) |
| CS-004 확인 | WorldDropItem.Item 이미 NetworkVariable 구현됨 (기존 코드) |
| PLAY-003 가이드 | `production/qa/playtest-guide-PLAY-003.md` 작성 |
| B-06 코드 리뷰 | PlayerController/HealthSystem/AssassinNPCAI PASS |

---

## 스프린트 현황

| 스프린트 | 스토리 | 상태 |
|----------|--------|------|
| Sprint-002 (~ 2026-06-08) | Must Have 6/6 + Should/Nice 전원 | Complete, QA APPROVED, Producer 서명 대기 |
| Sprint-003 (2026-06-09 ~) | Must 6/6 + Should 4/4 + Nice 2/2 | **전원 Complete** (선행 완료) |

Sprint-003 DoD 체크 미실행 항목: QA 플랜 서명, Smoke check

---

## 중요 컨텍스트

- `production/review-mode.txt` = "full"
- `production/stage.txt` = "Polish"
- Unity: 6000.4.9f1 / NGO 2.11.2 / URP 17.4.0
- **URP 주의**: `add_package com.unity.render-pipelines.universal` 절대 금지
- Windows 빌드 경로: `BeTheKing/Builds/Windows/BeTheKing.exe`
- 한국어 TMP 폰트: TODO 3건 (DayNightUI/GameOverUI/HUDManager)

---

## 알려진 Tech Debt

| ID | 내용 | 우선순위 |
|----|------|---------|
| C-05 | LobbyManager 정식 매치 시작 흐름 (현재 DevNetworkHUD 버튼 의존) | Todo |
| 구 RPC 22건 | WeaponSystem/MovementSystem 등 구 API 잔존 | Low |
| GS-003 렌더링 재검증 | FogOfWarRenderFeature stub — UI-004 완료 후 TC-GS003-2/5/9 재실행 | Advisory |

---

## 콘솔 상태 (무시 가능)

- URP 패키지 meta 에러 2건 — immutable, 게임 무관
- MCP-FOR-UNITY Claude CLI not found — WSL2 PATH 이슈, MCP 동작 정상
