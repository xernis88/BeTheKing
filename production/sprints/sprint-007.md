# Sprint 7 — 2026-06-01 ~ 2026-06-14

## Sprint Goal
Production→Polish 게이트 블로커 해소 (NPC 군중·위장·성능 실측) + 게이트 통과

## Capacity
- Total days: 10 영업일
- Buffer (20%): 2일 (플레이테스트 발견 버그 수정용 — Should/Nice로 채우지 말 것)
- Available: ~8일

## Producer Feasibility Gate
**PR-SPRINT: CONCERNS** (2026-05-31)  
계획 방향과 순서 올바름. AC 3건 보강 후 진행 승인.

---

## Tasks

### Must Have (Critical Path)

| ID | Task | Agent | Est. | Dependencies | Acceptance Criteria |
|----|------|-------|------|--------------|---------------------|
| POLISH-001 | NPC 프리팹 3종 + CivilianNPCAI 배회 | unity-specialist | 0.5일 | — | Civilian/Assassin/Prince Capsule 프리팹 생성. 직업별 색상 머티리얼(3~4종). NPCManager `_civilianPrefab`/`_assassinPrefab`/`_princePrefab` Inspector 연결. MVP config(≤5 NPC)로 Play Mode에서 NPC 스폰 확인. **NpcPlacementConfig CivilianPerZone=1 정렬 유지 확인** |
| POLISH-002 | DisguiseSystem MVP (직업별 색상 스왑) | unity-specialist + game-client-engineer | 0.5일 | POLISH-001 | 플레이어 직업 ID 기반 CivilianNpc 색상 매칭. 같은 직업 플레이어와 동일 색상 머티리얼. **관찰자가 육안으로 플레이어/NPC 즉시 구별 불가 상태 성립** (CD 기준 충족). NPCManager JobCopyCount 연동 |
| PROF-001 | Unity Profiler 베이스라인 캡처 | — (사용자 직접) | 0.25일 | POLISH-001 (병렬) | **NpcPlacementConfig CivilianPerZone=1(총 ≤5) 확인 후 캡처**. Host 모드 + MVP config. AI/렌더링/게임로직 ms 실측값. `production/qa/profiler-baseline-sprint7.md` 생성 |
| PLAY-002 | 다인+NPC 군중 플레이테스트 | — (사용자 직접) | 0.5일 | POLISH-001, POLISH-002 | **Unity Editor(Host) + Windows 빌드(Client) 2-instance, UnityTransport 로컬(127.0.0.1:7778)**. NPC 군중 포함 세션. "NPC와 플레이어 구별 어려움" 또는 "들킬까 긴장됨" 여부 기록. evidence 파일 생성 |
| GATE-002 | /gate-check Production→Polish 재실행 | producer | 0.25일 | PROF-001, PLAY-002 완료 후 | PASS 시 `production/stage.txt` → "Polish" 업데이트 |

> **종속 체인**: `POLISH-001 → POLISH-002 → PLAY-002 → GATE-002`
> `PROF-001`은 POLISH-001 완료 후 병렬 시작 가능 (캡처는 NPC 스폰 후)

### Should Have

| ID | Task | Agent | Est. | Dependencies | Acceptance Criteria |
|----|------|-------|------|--------------|---------------------|
| ART-001 | art-bible 최소판 | art-director | 0.5일 | — | `design/art/art-bible.md` — SD 비율 기준 1줄, 팔레트 6~8색 스와치+용도 레이블, 에셋 수락 기준(폴리곤/텍스처 해상도). 에셋 조달 일관성 기준 존재 |
| UX-001 | design/ux/hud.md | ux-designer | 0.25일 | — | HUD 요소별 화면 앵커 위치, 폰트 크기, 업데이트 주기 명세. Polish UX 개선 기준선 |
| PLAY-003 | 2인 멀티플레이 실측 세션 | — (사용자 직접) | 0.5일 | POLISH-001 | 에디터+빌드 2-instance. Host Migration 1회, 왕좌 게이지 동기화, 신원 은폐(클라에 역할 미노출) 확인. `production/playtests/playtest-002-*.md` 생성 |

> **버퍼 운용 원칙**: PLAY-002→GATE-002 사이 수정 버퍼 2일은 Should 작업으로 채우지 않는다.
> 플레이테스트 발견 버그(S1/S2) 수정 흡수에 우선 사용.

### Nice to Have

| ID | Task | Est. | Acceptance Criteria |
|----|------|------|---------------------|
| DEBT-001 | RoyalGaugeSystem RPC throttle | 0.25일 | SyncGaugeClientRpc 0.1s 인터벌. 4명 동시 기준 초당 RPC 240→40 |
| DEBT-002 | GameOverUI 가드 + 씬 이름 상수화 | 0.25일 | `_screenShown` 플래그 추가, "Lobby" → SerializeField string |
| UX-002 | design/ux/interaction-patterns.md | 0.25일 | 패턴 라이브러리 시작 (홀드/스킬체크/왕좌점령 3가지) |

---

## Carryover from Sprint 6

| Task | 이월 횟수 | 조치 |
|------|---------|------|
| 다인+NPC 플레이테스트 | 4회 | PLAY-002 Must Have 강제. 성립 방식 명문화 (에디터+빌드 2-instance) |
| 성능 실측 | 신규 | PROF-001 Must Have |
| SIGNON-001 evidence 사인오프 | 1회 | PLAY-002 플레이테스트가 evidence를 겸함 |

**B2 NpcPlacementConfig 정렬: ✅ 2026-05-31 해소** (CivilianPerZone=17→1, 커밋 82def00)

---

## Risks

| 리스크 | 확률 | 영향 | 완화책 |
|--------|------|------|--------|
| PLAY-002 2-instance 기술 문제 (포트 충돌, 빌드 에러) | Medium | High | 플레이테스트 전 빌드 테스트 선행. UnityTransport 로컬 설정 검증 |
| POLISH-002 위장 CD 기준 미충족 | Low | High | GATE-002 전 CD에 위장 시각 기준 확인. 머티리얼 스왑으로 부족하면 셰이더/아웃라인 추가 |
| Profiler에서 ADR-003 위반 발견 (≤5 NPC에서도 예산 초과) | Low | Medium | 위반 시 ADR-003 원안(NpcUpdateScheduler) 구현 스토리 즉시 등록 |
| GATE-002에서 신규 블로커 발견 | Low | Medium | 디렉터 패널 컨텍스트 충분히 제공 (오늘 패널 결과 참고) |

---

## Dependencies on External Factors
- PLAY-002, PLAY-003: Windows 빌드 생성 (Unity Build Settings → PC Standalone)
- PROF-001: Unity Profiler 창 직접 조작 (사용자)

---

## Definition of Done for Sprint 7

- [ ] Must Have 5개 완료 (POLISH-001, POLISH-002, PROF-001, PLAY-002, GATE-002)
- [ ] 기존 236개 + 신규 테스트 PASS
- [ ] Profiler 베이스라인 존재 (`production/qa/profiler-baseline-sprint7.md`)
- [ ] 에디터+빌드 2-instance 다인 플레이테스트 1회 완료 + evidence 기록
- [ ] GATE-002 PASS → `production/stage.txt` = "Polish"
- [ ] Smoke check PASS
- [ ] QA sign-off APPROVED or APPROVED WITH CONDITIONS
- [ ] S1/S2 버그 없음
