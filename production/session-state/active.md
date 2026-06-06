# Session State — BeTheKing

<!-- STATUS -->
Epic: Phase C
Feature: C-06 NetworkVariable 전환 완료
Task: B-06 런타임 검증 (사용자) → PLAY-003 플레이테스트 (사용자)
<!-- /STATUS -->

## 현재 포커스 (2026-06-06 세션)

**완료**
- C-06: HealthSystem NetworkVariable 전환 ✅
- CS-004: WorldDropItem.Item 이미 NetworkVariable ✅ (기구현)
- Sprint-002/003 스토리 전원 Complete ✅

**사용자 액션 대기 (Unity 런타임)**
1. **B-06** — `_DevScene` → Host Start → Start Game → WASD 이동 + 피격 사망 확인
2. **PLAY-003** — 가이드: `production/qa/playtest-guide-PLAY-003.md`

**다음 단계 (런타임 확인 완료 후)**
- Sprint-002 Producer 서명
- Sprint-002 Retrospective + Sprint-003 공식 오픈

---

## 오늘 완료 (2026-06-04)

| 작업 | 내용 |
|------|------|
| PlayerController 재작성 | 물리/중력/CharacterController 제거 → transform.position 직접 이동, 월드축 고정 |
| PlayerObject.prefab | CharacterController 제거 + HealthSystem 컴포넌트 추가 |
| C-00 | HP 사망 모델 확정 (사용자 결정) |
| C-01 | HealthSystem 신설 (서버 권위, TakeDamage/Heal) |
| C-02 | AssassinNPCAI 공격 쿨다운 1.5s + HealthSystem 연결 |
| C-03 | HandlePlayerDeath → deathPos 캡처 + LootManager.OnPlayerDied 연결 |
| C-04 | ThroneZone.OpenFully() → IsFullyOpen NetworkVariable 구현 |
| 테스트 | 151/151 PASS (health_system_test.cs 14개 신규) |
| 콘솔 에러 | 0개 (게임 코드) |

---

## 중요 컨텍스트

- `production/review-mode.txt` = "full"
- `production/stage.txt` = "Polish"
- Unity: 6000.4.9f1 / NGO 2.11.2 / URP 17.4.0
- **URP 주의**: `add_package com.unity.render-pipelines.universal` 절대 금지
- Windows 빌드 경로: `BeTheKing/Builds/Windows/BeTheKing.exe`
- 한국어 TMP 폰트: TODO 3건 (DayNightUI/GameOverUI/HUDManager)

## 알려진 Tech Debt

| ID | 내용 | 우선순위 |
|----|------|---------|
| C-06 | HealthSystem HP/isDead → NetworkVariable (Host Migration 대응) | ✅ Done (2026-06-06) |
| C-05 | LobbyManager 정식 매치 시작 흐름 | Todo |
| 구 RPC 22건 | WeaponSystem/MovementSystem 등 | Low |

## 콘솔 상태 (무시 가능)

- URP 패키지 meta 에러 2건 — immutable, 게임 무관
- MCP-FOR-UNITY Claude CLI not found — WSL2 PATH 이슈, MCP 동작 정상
