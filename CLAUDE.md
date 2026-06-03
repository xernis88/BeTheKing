# Claude Code Game Studios -- Game Studio Agent Architecture

Indie game development managed through 49 coordinated Claude Code subagents.
Each agent owns a specific domain, enforcing separation of concerns and quality.

## 프로젝트

**BeTheKing** — [게임 방향성 전체 보기](design/게임 방향성.md)

### 설계 문서 인덱스

| 문서 | 내용 |
|------|------|
| [게임 방향성](design/게임 방향성.md) | 컨셉, 기술 스택, 핵심 룰 결정 사항 |
| [게임 룰 설계서](design/GAME_RULE.md) | 확정 규칙 상세 (전투·성장·승리조건 등) |
| [NPC 행동 설계서](design/NPC.md) | NPC별 FSM 상태·트리거·구현 현황 |
| [GDD 시스템 인덱스](design/gdd/systems-index.md) | 레이어별 시스템 의존 관계 |
| [아트 바이블](design/art/art-bible.md) | Visual Identity, 색상 시스템, 에셋 표준, MVP 매니페스트 |

### 버그 아카이브

| 문서 | 내용 |
|------|------|
| [주요 버그 아카이브](docs/주요-버그.md) | 애먹었던 버그 원인·해결책 기록 — 버그 수정 전 유사 사례 먼저 확인 |

## ⚠️ QA 운영 프로토콜 (필수 준수)

> **전체 규칙**: [production/qa/QA_PROTOCOL.md](production/qa/QA_PROTOCOL.md)

### 핵심 규칙 — 모든 QA 에이전트 적용

**`/qa-plan`, `/story-done`, `/team-qa`, 플레이테스트 계획 작성 전 반드시:**

1. **현재 플레이어빌리티 단계 확인** (`QA_PROTOCOL.md`의 Phase A/B/C)
2. **Phase A (플레이어 이동 불가)** → 사용자에게 인게임 체크리스트/플레이테스트 계획 전달 금지
   - 허용: 자동화 테스트, 코드 리뷰, 스폰 확인, 서버 로직 검증
   - 금지: 이동·전투·점령이 필요한 항목이 포함된 계획서
3. **Phase B 진입 조건** (에이전트가 직접 확인 후 보고):
   - 빌드 기동 → InGame 진입 성공
   - WASD로 캐릭터 움직임 확인
   - 멀티 인스턴스에서 상대방 이동이 화면에 보임
4. **사용자 플레이테스트 요청**은 Phase B 확인 후, 특정 마일스톤에서만

**"오브젝트가 스폰됐다 ≠ 게임이 플레이된다. 테스트 통과 ≠ 플레이어빌리티."**

### 현재 단계: Phase A (2026-06-03)
PlayerController 미구현. 플레이어 이동 불가. 사용자 플레이테스트 계획 전달 금지.

## Technology Stack

- **Engine**: Unity 6+
- **Language**: C#
- **Version Control**: Git with trunk-based development
- **Build System**: Unity Build System
- **Asset Pipeline**: Unity Addressables

> **Note**: Engine-specialist agents exist for Godot, Unity, and Unreal with
> dedicated sub-specialists. Use the set matching your engine.

## Project Structure

@.claude/docs/directory-structure.md

## Engine Version Reference

@docs/engine-reference/unity/VERSION.md

## Technical Preferences

@.claude/docs/technical-preferences.md

## Coordination Rules

@.claude/docs/coordination-rules.md

## ⚠️ BeTheKing 필수 에이전트 개입 규칙

> **이 규칙은 모든 /dev-story, /code-review, /story-done 실행 시 반드시 적용된다.**
> coordination-rules.md를 읽지 않았더라도 아래 조건만 보고 즉시 판단한다.

### 개입 트리거 — 해당하면 해당 에이전트를 Task로 스폰

**game-server-engineer** (→ `network-programmer` 에이전트 + BeTheKing 컨텍스트 브리핑):
- `NetworkBehaviour` / `NetworkObject` / `NetworkVariable` 구현·수정
- `ServerRpc` / `ClientRpc` 추가·변경
- `VictoryManager`, `ThroneZoneManager`, `PlayerManager`, `NPCManager` 관련
- 신원 은폐, 플레이어 정보 필터링, Host Migration 관련

**game-client-engineer** (→ `ui-programmer` 에이전트 + BeTheKing 컨텍스트 브리핑):
- HUD, UI 화면, 인터랙션 UI 구현·수정
- `ClientRpc`로 받은 데이터의 화면 표현
- 클라이언트 성능 (GC, Camera.main, Update() 최적화)

**game-qa-reviewer** (Logic/Integration/서버-클라 흐름 스토리에만 투입):
- `/story-done` Phase 4b에서 AC 커버리지 + 설계 스펙 준수 + 신원 정보 노출 검증
- **스킵**: Visual/Feel 전용, Config/Data 단순 조정, 문서·설정 변경 스토리
- 이슈 발견 시 → game-server-engineer(서버) 또는 game-client-engineer(클라이언트)로 전달

**game-engine-qa-reviewer** (NGO/엔진 런타임 관련 스토리에만 투입):
- `NetworkBehaviour` / `NGO` / `RPC` 포함 스토리에서 `/story-done` Phase 4b 투입
- 플레이테스트 후 Unity 콘솔 에러 수신 시
- **스킵**: 순수 로직 시스템, 순수 UI, Config/Data 스토리
- 에러 클러스터링 → 근본 원인 압축 보고 → game-server-engineer/game-client-engineer 전달

**양쪽 프로그래머 동시** (서버 데이터 → 클라이언트 화면 흐름):
- RoyalGaugeVisibility, HUDManager, GameOverUI
- 새 NetworkVariable → UI 반영 패턴 전반

### 개입 시점

| 시점 | 투입 에이전트 | 역할 |
|------|------------|------|
| `/dev-story` Phase 4 (구현 전) | game-server-engineer, game-client-engineer | 설계 검토 |
| `/story-done` Phase 4b (구현 후) | **game-qa-reviewer** (항상) + game-engine-qa-reviewer (NGO 스토리) | QA 검증 |
| `/story-done` Phase 5 (코드 리뷰) | game-server-engineer 또는 game-client-engineer | 코드 리뷰 |
| 플레이테스트 후 | game-engine-qa-reviewer | 콘솔 에러 분석 |

**이슈 전달 루프**: QA 리뷰어가 BLOCKING/ADVISORY 발견 → 담당 프로그래머 에이전트에 전달 → 수정 완료 → QA 재검토. 사용자 개입은 BLOCKING 이슈일 때만.

## Collaboration Protocol

**User-driven collaboration, not autonomous execution.**
Every task follows: **Question -> Options -> Decision -> Draft -> Approval**

- Agents MUST ask "May I write this to [filepath]?" before using Write/Edit tools
- Agents MUST show drafts or summaries before requesting approval
- Multi-file changes require explicit approval for the full changeset
- No commits without user instruction

See `docs/COLLABORATIVE-DESIGN-PRINCIPLE.md` for full protocol and examples.

> **First session?** If the project has no engine configured and no game concept,
> run `/start` to begin the guided onboarding flow.

## 문서 연결 규칙

새 `.md` 설계 문서를 생성할 때는 반드시 다음 파일들에 링크를 추가한다:

1. **`CLAUDE.md`** — 설계 문서 인덱스 테이블에 행 추가
2. **`design/게임 방향성.md`** — 관련 설계 문서 테이블에 행 추가
3. **`design/gdd/systems-index.md`** — 해당 시스템 레이어 섹션에 링크 추가
4. **관련 GDD** (`design/gdd/*.md`) — 해당 섹션 하단에 `📄 상세 → [파일명]` 링크 추가

문서가 기존 문서의 상세 설명이면 원본 문서에도 역방향 링크를 추가한다.

## Coding Standards

@.claude/docs/coding-standards.md

## Context Management

@.claude/docs/context-management.md
