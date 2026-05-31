# Technical Preferences

<!-- Populated by /setup-engine. Updated as the user makes decisions throughout development. -->
<!-- All agents reference this file for project-specific standards and conventions. -->

## Engine & Language

- **Engine**: Unity 6.3 LTS (URP)
- **Language**: C#
- **Rendering**: Universal Render Pipeline (URP)
- **Physics**: Unity PhysicsX (3D)

## Input & Platform

- **Target Platforms**: PC (Steam, Windows)
- **Input Methods**: Keyboard/Mouse + Gamepad
- **Primary Input**: Keyboard/Mouse
- **Gamepad Support**: Partial (planned post-MVP)
- **Touch Support**: None
- **Platform Notes**: Steam 단독 출시. FacePunch.Steamworks + Steam SDR 릴레이 기반 P2P 멀티플레이.

## Naming Conventions

- **Classes**: PascalCase (`PlayerManager`, `RoyalGaugeSystem`)
- **Variables**: `_camelCase` (private fields), `camelCase` (locals), `PascalCase` (public properties)
- **Signals/Events**: `On + PascalCase` (e.g. `OnPlayerDied`, `OnGaugeSyncedToClient`)
- **Files**: PascalCase, 클래스 이름과 일치 (`PlayerManager.cs`)
- **Scenes/Prefabs**: PascalCase (`_DevScene`, `PlayerObject`)
- **Constants**: `PascalCase` 상수 (`ThresholdYellow`, `MaxGauge`)

## Performance Budgets

- **Target Framerate**: 60 FPS (PC 스팀 기본 타겟)
- **Frame Budget**: 16.67ms/frame 총 예산
  - 렌더링: 8ms 이하
  - 게임로직: 4ms 이하
  - 네트워크(NGO): 2ms 이하
  - AI(NPC): 2ms 이하 (MVP 3~5 NPC 기준)
- **Draw Calls**: 200 이하/frame (URP SRP Batcher 활성 기준)
- **Memory Ceiling**: 2GB RAM (PC 최소 사양 기준)

### NPC 성능 임계값
- MVP (3~5 NPC): 개별 MonoBehaviour.Update() 허용 (ADR-003 MVP Revision)
- 확장 (NPC ≥ 15): NpcUpdateScheduler Time-Slicing 도입 필수 (ADR-003 원안 적용)

## Testing

- **Framework**: Unity Test Framework (NUnit, EditMode + PlayMode)
- **Minimum Coverage**: Logic/Integration 스토리 100% 자동화 테스트
- **Required Tests**: 게임플레이 시스템, 네트워킹 이벤트 발행, RPC 연동

## Forbidden Patterns

- `Camera.main` — Update()/LateUpdate() 내 직접 참조 금지. Awake()에서 1회 캐싱 후 사용
- Static event 구독을 OnDestroy()에서만 해제 — 반드시 OnDisable()에서 -=
- NetworkBehaviour 로직에 `IsServer` 가드 없는 서버 전용 코드
- 클라이언트 RPC에 플레이어 신원 정보(역할·IsTarget) 포함
- `FindObjectOfType<T>()` — Start() 1회 캐싱만 허용, Update() 내 호출 금지
- 하드코딩 씬 이름 문자열 — 상수 또는 SceneManager 인덱스 사용

## Allowed Libraries / Addons

- Unity Netcode for GameObjects (NGO) — 멀티플레이어 네트워킹
- FacePunch.Steamworks — Steam P2P 연결
- Unity NavMesh — NPC 경로 탐색
- Unity UI Toolkit / UGUI — UI 렌더링

## Architecture Decisions Log

- ADR-001: GameStateManager FSM — `docs/architecture/ADR-001-game-state-manager.md`
- ADR-002: NPC AI FSM 패턴 — `docs/architecture/ADR-002-npc-ai-fsm.md`
- ADR-003: NPC Update Time-Slicing (MVP Revision — 이연) — `docs/architecture/ADR-003-npc-update-scheduler.md`

## Engine Specialists

- **Primary**: `unity-specialist`
- **Language/Code Specialist**: `unity-specialist` (C#)
- **Shader Specialist**: `unity-shader-specialist`
- **UI Specialist**: `unity-ui-specialist`
- **Additional Specialists**: `ue-replication-specialist` → `network-programmer` (NGO 네트워킹)
- **Routing Notes**: NetworkBehaviour 관련 코드는 `game-server-engineer` 필수 참여

### File Extension Routing

| File Extension / Type | Specialist to Spawn |
|-----------------------|---------------------|
| `.cs` (게임 코드) | `unity-specialist` |
| `.shader` / `.hlsl` | `unity-shader-specialist` |
| `.cs` (UI 코드, `UI/` 하위) | `unity-ui-specialist` |
| `.unity` (씬) | `unity-specialist` |
| `.prefab` | `unity-specialist` |
| `.cs` (NetworkBehaviour) | `game-server-engineer` + `unity-specialist` |
| General architecture review | `technical-director` |
