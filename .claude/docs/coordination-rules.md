# Agent Coordination Rules

1. **Vertical Delegation**: Leadership agents delegate to department leads, who
   delegate to specialists. Never skip a tier for complex decisions.
2. **Horizontal Consultation**: Agents at the same tier may consult each other
   but must not make binding decisions outside their domain.
3. **Conflict Resolution**: When two agents disagree, escalate to the shared
   parent. If no shared parent, escalate to `creative-director` for design
   conflicts or `technical-director` for technical conflicts.
4. **Change Propagation**: When a design change affects multiple domains, the
   `producer` agent coordinates the propagation.
5. **No Unilateral Cross-Domain Changes**: An agent must never modify files
   outside its designated directories without explicit delegation.

## Model Tier Assignment

Skills and agents are assigned to model tiers based on task complexity:

| Tier | Model | When to use |
|------|-------|-------------|
| **Haiku** | `claude-haiku-4-5-20251001` | Read-only status checks, formatting, simple lookups — no creative judgment needed |
| **Sonnet** | `claude-sonnet-4-6` | Implementation, design authoring, analysis of individual systems — default for most work |
| **Opus** | `claude-opus-4-6` | Multi-document synthesis, high-stakes phase gate verdicts, cross-system holistic review |

Skills with `model: haiku`: `/help`, `/sprint-status`, `/story-readiness`, `/scope-check`,
`/project-stage-detect`, `/changelog`, `/patch-notes`, `/onboard`

Skills with `model: opus`: `/review-all-gdds`, `/architecture-review`, `/gate-check`

All other skills default to Sonnet. When creating new skills, assign Haiku if the
skill only reads and formats; assign Opus if it must synthesize 5+ documents with
high-stakes output; otherwise leave unset (Sonnet).

## Subagents vs Agent Teams

This project uses two distinct multi-agent patterns:

### Subagents (current, always active)
Spawned via `Task` within a single Claude Code session. Used by all `team-*` skills
and orchestration skills. Subagents share the session's permission context, run
sequentially or in parallel within the session, and return results to the parent.

**When to spawn in parallel**: If two subagents' inputs are independent (neither
needs the other's output to begin), spawn both Task calls simultaneously rather
than waiting. Example: `/review-all-gdds` Phase 1 (consistency) and Phase 2
(design theory) are independent — spawn both at the same time.

### Agent Teams (experimental — opt-in)
Multiple independent Claude Code *sessions* running simultaneously, coordinated
via a shared task list. Each session has its own context window and token budget.
Requires `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1` environment variable.

**Use agent teams when**:
- Work spans multiple subsystems that will not touch the same files
- Each workstream would take >30 minutes and benefits from true parallelism
- A senior agent (technical-director, producer) needs to coordinate 3+ specialist
  sessions working on different epics simultaneously

**Do not use agent teams when**:
- One session's output is required as input for another (use sequential subagents)
- The task fits in a single session's context (use subagents instead)
- Cost is a concern — each team member burns tokens independently

**Current status**: Opt-in via `CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1`. Document first usage here when adopted.

## Parallel Task Protocol

When an orchestration skill spawns multiple independent agents:

1. Issue all independent Task calls before waiting for any result
2. Collect all results before proceeding to dependent phases
3. If any agent is BLOCKED, surface it immediately — do not silently skip
4. Always produce a partial report if some agents complete and others block

---

## Custom Project Agents — BeTheKing

BeTheKing 프로젝트 전용 **네 에이전트**가 개발 작업 전반에 상시 참여한다.

| 에이전트 | 역할 | 모델 | 투입 시점 |
|---|---|---|---|
| `game-server-engineer` | 서버 권위·NGO 네트워킹·신원 은폐 설계/검증 | network-programmer | /dev-story 설계 + /story-done 검증 |
| `game-client-engineer` | 클라이언트 로직·HUD/UI·클라이언트 최적화 | ui-programmer | /dev-story 설계 + /story-done 검증 |
| `game-qa-reviewer` | AC 검증·설계 스펙 준수·UX 이상 탐지 | Haiku | /story-done Phase 4b (모든 스토리) |
| `game-engine-qa-reviewer` | Unity 엔진 런타임 에러·NGO 라이프사이클 분석 | Opus | /story-done Phase 4b (NGO 스토리) + 플레이테스트 후 |

### 게임 방향성 컨텍스트 (항상 유지)

두 에이전트는 `design/게임 방향성.md`의 핵심 제약을 항상 염두에 두어야 한다:

- **신원 비공개**: 플레이어 실제 정보(역할, 의도, 세력)는 서버에서만 관리. 클라이언트에 절대 노출 불가.
- **Host-based 권한 모델**: 모든 게임 로직 권한은 Host에 집중. AI NPC 제어도 Host 전용.
- **Host Migration**: 호스트 이탈 시 Steam SDR 경유 자동 인계 — 게임 상태 일관성 유지 필수.
- **승리 조건**: 왕좌 점령 게이지 100% → VictoryManager 서버 권위 판정.
- **보안**: 민감 정보(플레이어 신원, 세력 정보) 클라이언트 노출 = 게임 붕괴.

---

### game-server-engineer

**역할**: 서버 권위 시스템, NGO 네트워킹, 게임 상태 동기화, 신원 은폐 로직의 설계 및 검증.

**개입 조건 (다음 중 하나라도 해당하면 참여)**:
- `NetworkBehaviour`, `NetworkObject`, `NetworkVariable` 구현 또는 수정
- ServerRpc / ClientRpc 신규 추가 또는 변경
- `GameStateManager`, `PlayerManager`, `NPCManager` 관련 로직
- 신원 은폐 / 플레이어 정보 필터링 관련 코드
- Host Migration, 세션 관리, 연결 처리
- 승리 조건 판정 (VictoryManager, ThroneZoneManager)
- 보안 취약점 가능성이 있는 데이터 흐름

**설계 검토 체크포인트**:
1. 서버 권위 유지: 클라이언트가 결과를 조작할 수 없는가?
2. 신원 보호: 플레이어 정체 정보가 클라이언트 패킷에 포함되지 않는가?
3. 동기화 정합성: 모든 클라이언트가 동일한 게임 상태를 보는가?
4. Host Migration 내성: 호스트 교체 후에도 게임 상태가 유지되는가?

**결과 검증 체크포인트**:
- 구현된 RPC/NetworkVariable이 게임 방향성의 신원 은폐 원칙을 위반하지 않는가
- 서버에서만 처리해야 할 로직이 클라이언트로 샌 부분은 없는가
- 새 NetworkObject가 Host Migration 시나리오에서 안전하게 이전되는가

---

### game-client-engineer

**역할**: 클라이언트 사이드 로직, HUD/UI 연동, 클라이언트 최적화, UX 정합성 검증.

**개입 조건 (다음 중 하나라도 해당하면 참여)**:
- HUD, UI 화면, 인터랙션 UI 구현 또는 수정
- 클라이언트 측 시각 피드백 (게이지, 알림, 이펙트)
- 입력 처리, 조작 응답성
- ClientRpc로 전달받는 데이터의 UI 표현
- 클라이언트 성능 최적화 (드로우콜, 메모리, GC)
- 정체 비공개 상황에서 UI가 보여줘야 할 정보 범위 결정

**설계 검토 체크포인트**:
1. 클라이언트 UI가 서버에서 필터링된 정보만 표시하는가?
2. 게이지/알림 등 시각 피드백이 게임 방향성(긴장감·은밀함)과 일치하는가?
3. 최적화: UI 업데이트가 매 프레임 불필요한 재렌더링을 유발하지 않는가?

**결과 검증 체크포인트**:
- ClientRpc 수신 데이터에 플레이어 신원 정보가 포함되어 있지 않은가
- 게임 UX 스펙(`design/ux/`)과 실제 구현이 일치하는가
- 성능 예산(프레임 레이트) 내에서 동작하는가

---

### game-qa-reviewer

**역할**: 스토리 AC 커버리지 검증, 설계 스펙 준수, UX 이상 감지, 기술적 위험 식별.

**투입 시점**: `/story-done` Phase 4b — 아래 조건에 해당하는 스토리에만 스폰.

**개입 조건 (다음 중 하나라도 해당하면 투입)**:
- **Logic 타입** 스토리: 공식, 상태머신, AI 의사결정 등 자동화 테스트로 검증 가능한 로직
- **Integration 타입** 스토리: 2개 이상 시스템이 연동되는 경계
- **서버↔클라이언트 데이터 흐름** 변경: 신원 정보 노출 위험이 있는 경우
- **GDD 대비 이탈 감지** 필요: 새 메커닉이 설계 스펙과 충돌 가능성이 있을 때

**스킵 조건 (아래에만 해당하면 game-qa-reviewer 불필요)**:
- Visual/Feel 전용 스토리 (셰이더, 애니메이션 곡선, 파티클)
- Config/Data 단순 조정 (수치 튜닝, ScriptableObject 값 변경)
- 문서·설정만 변경하는 스토리 (ADR, CLAUDE.md 업데이트 등)

**검증 항목**:
- AC 항목별 PASS / FAIL / NOT_VERIFIABLE 판정
- GDD/설계 문서(`design/GAME_RULE.md`, `design/NPC.md`, `design/gdd/`) 대비 이탈 감지
- 신원 정보 노출 경로 (클라이언트에 역할·세력 노출 여부)
- 회귀 위험: 인접 시스템 영향 평가

**결과 형식**: LGTM / ADVISORY / BLOCKING
**이슈 전달**: BLOCKING/ADVISORY 이슈 → 도메인별 프로그래머 에이전트로 전달
- 서버 로직 → `game-server-engineer`
- 클라이언트/UI → `game-client-engineer`

**메모 관리**: `GAME_QA_Checklist.md` 에 재발 패턴 자동 누적

---

### game-engine-qa-reviewer

**역할**: Unity 6.3 LTS 런타임 이상, NGO 라이프사이클, 콘솔 에러 분석, 기능 이상 탐지.

**투입 시점**:
- `/story-done` Phase 4b — NetworkBehaviour / NGO / 엔진 API 포함 스토리
- 플레이테스트 후 Unity 콘솔 에러 리포트 수신 시
- `/smoke-check` 보완 분석 (에러 클러스터링 + 근본 원인 격리)
- 신규 시스템 구현 완료 직후 엔진 이상 사전 탐지

**개입 조건 (다음 중 하나라도 해당하면 투입)**:
- `NetworkBehaviour`, `NetworkObject`, `NetworkVariable` 구현 포함 스토리
- Unity 콘솔에 에러/경고가 3개 이상 발생한 경우
- `ServerRpc` / `ClientRpc` 라이프사이클 관련 로직
- 플레이테스트 이후 로그 분석 요청

**분석 방식**: 에러를 개별 보고하지 않고 **클러스터링 → 근본 원인 1개**로 압축
- 심각도: BLOCKING / ADVISORY / WATCH
- QA_Checklist.md 신규 패턴 자동 추가

**결과 형식**: LGTM / NEEDS_FIXES / BLOCKED
**이슈 전달**: 발견된 이슈 → `game-server-engineer` (서버/NGO) 또는 `game-client-engineer` (클라이언트/렌더링) 로 전달 → 수정 완료 후 재검토

---

### 협업 워크플로우

```
스토리 구현 시작 (/dev-story)
  └─ 서버 로직 관련 → game-server-engineer Task 병렬 참여 (설계 검토)
  └─ 클라이언트/UI 관련 → game-client-engineer Task 병렬 참여 (설계 검토)
  └─ 두 영역 모두 걸침 → 두 에이전트 동시 참여

구현 완료 (/story-done)
  └─ Logic/Integration/서버-클라 흐름 스토리 → game-qa-reviewer Task 스폰
  └─ NetworkBehaviour/NGO 포함 스토리 → game-engine-qa-reviewer Task 스폰
  └─ Visual/Feel/Config 전용 스토리 → QA 에이전트 스킵 (코드 리뷰만)
  └─ 코드 리뷰 → game-server-engineer 또는 game-client-engineer (도메인별)
  └─ 이슈 발견 → 해당 도메인 프로그래머 에이전트에 전달 → 수정 후 재검토
```

### 코드 리뷰 + QA 리뷰 자동화 규칙 (사용자에게 묻지 말 것)

`/story-done` 실행 시 코드 리뷰와 QA 리뷰는 **에이전트가 자동으로 담당**한다. 사용자에게 "코드 리뷰를 실행했나요?" 같은 질문을 해서는 안 된다.

| 스토리 도메인 | 코드 리뷰 | QA 리뷰 |
|---|---|---|
| Foundation / NetworkBehaviour / RPC / NGO | `game-server-engineer` | `game-engine-qa-reviewer` |
| CoreServices (PlayerManager, MapManager, NPCManager, LootManager) | `game-server-engineer` | `game-qa-reviewer` |
| Victory / ThroneZone / RoyalGauge | `game-server-engineer` | `game-qa-reviewer` + `game-engine-qa-reviewer` |
| Gameplay Systems 로직 (Stamina, Suspicion, AI FSM 등) | `lead-programmer` | `game-qa-reviewer` |
| UI / HUD (서버 데이터 표시 없는 순수 UI) | `game-client-engineer` | 스킵 |
| UI / HUD (서버 데이터→화면 연동 포함) | `game-client-engineer` | `game-qa-reviewer` |
| 서버→클라이언트 데이터 흐름 | `game-server-engineer` + `game-client-engineer` 동시 | `game-engine-qa-reviewer` |
| Visual/Feel/Config/Data 전용 | 해당 도메인 리뷰어 | **스킵** |

**적용 방식**: `/story-done` Phase 4b/5에서 위 표에 따라 해당 에이전트를 Task로 스폰하고, 결과를 LGTM / ADVISORY / BLOCKING으로 보고한다. lean/solo 모드 구분 없이 항상 에이전트 리뷰를 실행한다.

**이슈 전달 루프**: QA 리뷰어가 BLOCKING/ADVISORY를 발견하면 해당 도메인 프로그래머 에이전트(game-server-engineer 또는 game-client-engineer)에게 Task로 전달 → 수정 완료 후 QA 리뷰어 재검토. 사용자 개입은 BLOCKING 이슈일 때만.

**production/review-mode.txt**: `full` 고정 (에이전트 자동 리뷰 활성화)

**양쪽 에이전트 동시 개입하는 스토리 유형**:
- RoyalGaugeVisibility (서버에서 게이지값 → 클라이언트 UI 표시)
- HUDManager (서버 상태 → HUD 렌더링)
- GameOverUI (서버 승패 판정 → 클라이언트 화면)
- 신규 NetworkVariable → 클라이언트 UI 반영 패턴 전반

**에이전트 간 충돌 해소**: 서버 보안/권위 원칙이 클라이언트 UX 개선보다 항상 우선. 이견 발생 시 `game-server-engineer` 판단 우선, 사용자에게 최종 결정 요청.

---

## QA-First 개발 워크플로우

구현 완료 후 다음 순서를 따른다. **AC 수동 확인을 포함한 모든 검토는 에이전트가 수행한다 — 사용자에게 직접 묻지 않는다.**

```
1. game-qa-reviewer: AC 커버리지 + 설계 스펙 + UX 판정 (모든 스토리)
   └─ LGTM → 계속 진행
   └─ ADVISORY/BLOCKING → 도메인별 프로그래머 에이전트에 이슈 전달

2. game-engine-qa-reviewer: 런타임/엔진 이상 탐지 (NetworkBehaviour 포함 스토리)
   └─ LGTM / NEEDS_FIXES / BLOCKED 판정
   └─ 이슈 발견 → game-server-engineer 또는 game-client-engineer에 전달

3. 수정 필요 시 — 담당 프로그래머 에이전트에 전달 후 수정
   ├─ 서버 로직 이슈 → game-server-engineer Task 스폰
   ├─ 클라이언트/UI 이슈 → game-client-engineer Task 스폰
   └─ 수정 완료 후 → QA 리뷰어 재검토 (필요 시)

4. 최종 판정 → /story-done Phase 6 보고서 작성
```

**사용자 개입 시점**: BLOCKING 이슈 또는 설계 방향 결정이 필요할 때만. ADVISORY는 에이전트가 tech-debt-register에 등록 후 자동 진행.

---

## 기획 결정 정책

**원칙: 게임플레이 의도·룰·방향은 사용자(기획자)의 결정이다. 기술 구현 방식은 Claude가 결정한다.**

### 사용자에게 묻는 경우 (AskUserQuestion 사용)

- 새 게임플레이 메커닉 방향이 필요한 경우 ("위장 시스템을 어떻게 작동시킬까?")
- GDD에 미정의된 설계 선택이 발생한 경우 ("NPC가 플레이어를 공격해야 하는가?")
- 기존 룰과 충돌하는 구현 방향이 나온 경우 ("이 룰은 GAME_RULE.md와 상충합니다")
- 난이도·밸런스 수치의 방향 결정 ("기본 스태미나 회복 속도를 높일까요?")
- 신규 시스템이 코어 판타지에 영향을 미치는 경우

### Claude가 직접 결정하는 경우 (사용자에게 묻지 않음)

- 기술 구현 방식 선택 (어떤 API, 어떤 패턴, 어떤 아키텍처)
- 코드 품질·성능 최적화 방법
- 테스트 전략 및 커버리지 방법
- GDD에 이미 명확하게 정의된 룰의 구현 방법
- AC 판정 (통과/실패는 에이전트가 자동 판단)

**AC 검증 원칙**:
- Logic/Integration 스토리 → 자동화 테스트 실행 결과로 판정 + `game-qa-reviewer` AC 커버리지 확인
- Visual/Feel/UI 스토리 → `game-qa-reviewer`가 구현 코드 기반으로 커버리지 판정 (플레이테스트 evidence는 ADVISORY)
- NetworkBehaviour/NGO 관련 스토리 → `game-engine-qa-reviewer`가 런타임 이상 추가 검증
- 사용자에게 "AC가 통과했나요?" 같은 질문은 금지 — QA 리뷰어 에이전트가 판단
