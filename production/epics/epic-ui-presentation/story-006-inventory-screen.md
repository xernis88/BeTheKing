# Story 006: Inventory Screen

> **Epic**: UI & Presentation
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 3일 (Unity-ui-specialist + ui-programmer 에이전트 투입)
> **Sprint**: Sprint 8 후보 (Sprint 7 Must Have 과부하로 이연)
> **Last Updated**: 2026-05-31

## Context

**UX Spec**: `design/ux/inventory.md` (APPROVED — /ux-review 2026-05-31)
**Visual Design**: `design/ux/inventory.md` §비주얼 디자인 방향성 (art-director 2026-05-31)
**GDD**: `design/gdd/02-gameplay-systems.md` §CombatSystem (InCombat 장착 차단)
**GDD**: `design/gdd/03-progression-economy.md` §WeaponSystem §TraitTreeSystem
**GDD**: `design/gdd/05-ui-presentation.md` (InventoryScreen 섹션 추가 필요 — Advisory)
**GAME_RULE**: `design/GAME_RULE.md` §6-B (전투중 장착 차단)

**ADR Governing Implementation**: ADR-001 (3D SD URP 렌더링 — 3D 뷰어 컴포넌트), ADR-007 (무기 시스템 — 장착 로직), ADR-011 (레벨 시스템 — 스탯 표시), ADR-015 (특성 트리 시스템 — 포인트 투자)
**ADR Note**: 인벤토리 UI 오버레이 전용 ADR 없음. UX Spec(APPROVED) + game-server-engineer 보안 검토가 설계 근거로 대체.
**ADR Decision Summary**: 인벤토리는 라이브 오버레이. 게임 상태를 변경하지 않고 오버레이 레이어로 동작. 장착 변경은 ServerRpc로만 처리하고 클라이언트는 낙관적 업데이트 + 롤백 패턴.

**Engine**: Unity 6.3 LTS, URP | **Risk**: MEDIUM-HIGH
**Engine Notes**: 3D 캐릭터 뷰어는 RenderTexture + 전용 UI 카메라로 처리. UGUI Canvas 또는 UI Toolkit 선택은 unity-ui-specialist 지침 따름. 라이브 오버레이 특성상 게임 실행 중 캐릭터 뷰어 카메라 개폐 토글 필수.

---

## 서버 보안 제약 (game-server-engineer 검토 결과 — 2026-05-31)

> **이 스토리는 game-server-engineer 필수 참여 (개입 조건: NetworkBehaviour 미포함이지만 ServerRpc 신규 추가)**

### 핵심 규칙 (구현 전 준수 필수)

1. **모든 장착 ServerRpc는 `[ServerRpc(RequireOwnership = true)]`**
   - 페이로드에 `playerId` 포함 금지 — 송신자 식별은 `ServerRpcParams.Receive.SenderClientId`
   - 임퍼소네이션 방지

2. **무기 등급(grade)은 클라이언트가 결정하지 않는다**
   - `EquipWeaponServerRpc(weaponInstanceId)` — grade 없이 전송
   - 서버가 아이템 DB에서 grade 조회 후 적용
   - 클라이언트가 grade를 보내면 밸런스 핵 표면이 된다

3. **InCombat은 서버도 독립 재검증**
   - 클라이언트 🔒 차단은 UX용. 서버 RPC에서 InCombat 상태 재확인 필수
   - `OnEquipBlockedByCombat`은 로컬 피드백용, 서버 신뢰 금지

4. **인벤토리 소유 검증은 서버 권위 레코드 기준**
   - 클라이언트 로컬 캐시는 렌더링용 미러. 장착 요청 시 서버가 서버 측 인벤토리 레코드에서 소유 확인

5. **특성 포인트 투자 서버 검증 (단일 트랜잭션)**
   - 잔여 포인트 ≥ 1 (서버 측 잔여량 기준)
   - 선행 노드 해금 여부 (prerequisite 그래프 — OQ-04 확정 필요)
   - 중복 투자 거부 (idempotency)
   - `traitDirection`은 `nodeId`에서 서버 도출 — 클라이언트 결정 금지

6. **복장 외형 동기화는 OK (신원 노출 아님)**
   - 플레이어 복장 외형은 NPC와 동일한 외형 — 동기화해도 무방
   - 단, ClientRpc에 "이 오브젝트가 플레이어다"라는 플래그 포함 금지

7. **장착 ServerRpc 레이트 리밋**: 플레이어당 ≥100ms 간격. 초과분 드롭

---

## 낙관적 업데이트 패턴 (game-client-engineer 검토 결과)

```
클라이언트 흐름:
1. 아이템 클릭 → 슬롯 클릭
2. 로컬 즉시 반영 (낙관적 업데이트): 슬롯 교체 + 3D 모델 업데이트
3. EquipWeaponServerRpc(weaponInstanceId) 전송
4a. 서버 ACK(성공) 수신 → 확정
4b. 서버 ACK(거부) 수신 → 0.2초 fade-back 롤백
4c. 2초 타임아웃 → 회전 인디케이터 → 1회 자동 재시도 → 최종 롤백
```

---

## Acceptance Criteria

> UX Spec `design/ux/inventory.md` §Acceptance Criteria 기준 (14개)

- [ ] Tab/I 키 입력 후 150ms 이내에 인벤토리 오버레이가 표시된다
- [ ] 인벤토리를 열어도 인게임 시간과 다른 플레이어 움직임이 계속 진행된다 (라이브 오버레이 확인)
- [ ] 3D 캐릭터 모델이 현재 장착 복장과 무기를 정확히 반영한다
- [ ] 평화중 상태에서 복장·무기 슬롯에 아이템을 장착하면 모델이 즉시(낙관적) 업데이트된다
- [ ] 전투중(InCombat) 상태에서 복장·무기 슬롯 클릭 시 🔒 진동 피드백이 발생하고 장착이 차단된다
- [ ] 인벤토리 그리드에 현재 장착된 아이템이 구별 가능한 테두리로 표시된다
- [ ] [특성] 탭 클릭 시 특성 트리 뷰로 전환되고 잔여 포인트가 표시된다
- [ ] 특성 포인트 투자 후 서버 확인 완료 시 스탯 바 수치가 반영된다
- [ ] ESC / Tab / I 키로 인벤토리가 즉시 닫히고 인게임으로 복귀된다
- [ ] 사망 이벤트 수신 시 인벤토리가 즉시 닫힌다
- [ ] 키보드 방향키로 그리드 탐색, 방향키 경계에서 패널 이동, Enter로 선택이 가능하다
- [ ] 1080p/1440p 해상도에서 레이아웃이 의도한 비율(좌 45%/우 55%)로 표시된다
- [ ] 서버 장착 거부 시 0.2초 이내에 슬롯이 이전 상태로 복원된다
- [ ] 그리드 로딩 중에도 인벤토리 닫기(ESC/Tab)가 즉시 동작한다

---

## Implementation Notes

### 신규 스크립트 (예상)

```
BeTheKing/Assets/Scripts/UI/
├── InventoryScreen.cs          — 오버레이 열기/닫기, 상태 초기화
├── InventoryCharacterPanel.cs  — 3D 뷰어 + 슬롯 + 스탯 관리
├── InventoryGridPanel.cs       — 아이템 그리드, 선택/장착 인터랙션
├── InventoryTraitPanel.cs      — 특성 트리 탭 뷰
├── ItemSlot.cs                 — 개별 슬롯 컴포넌트 (공용)
└── ItemGridSlot.cs             — 그리드 슬롯 컴포넌트
```

### ServerRpc 설계 (보안 원칙 적용)

```csharp
[ServerRpc(RequireOwnership = true)]
private void EquipCostumeServerRpc(string costumeInstanceId, ServerRpcParams p = default)
{
    var senderId = p.Receive.SenderClientId;
    // 1. 소유 검증: 서버 인벤토리 레코드에 costumeInstanceId 존재 여부
    // 2. InCombat 재검증: CombatSystem.IsInCombat(senderId)
    // 3. 통과 시 적용 → EquipResultClientRpc(senderId, ResultCode.Success)
    // 4. 거부 시 → EquipResultClientRpc(senderId, ResultCode.Rejected)
}

[ServerRpc(RequireOwnership = true)]
private void EquipWeaponServerRpc(string weaponInstanceId, ServerRpcParams p = default)
{
    var senderId = p.Receive.SenderClientId;
    // grade는 서버 ItemData DB에서 조회 — 페이로드에 grade 없음
}
```

### 3D 캐릭터 뷰어

- `InventoryPreviewCamera` 전용 카메라 컬링 마스크: `InventoryPreview` 레이어
- RenderTexture → UI RawImage 표시
- 오버레이 열릴 때: `camera.enabled = true` + RT 렌더
- 오버레이 닫힐 때: `camera.enabled = false`
- On-demand 렌더링: 장착 변경 또는 회전 입력이 있을 때만 갱신

### 비주얼 디자인 참조

- 팔레트: P-05 크림 배경 `#F5EDD6`, P-01 황토 테두리 `#D4A853`, P-06 골드 강조 `#F4C842`
- 패널 질감: 양피지 노이즈 8~12% 오버레이
- 아이템 등급: Common=황토, Rare=라벤더 `#B8A9D4`, Heroic=금 `#F4C842`
- 로딩 스피너: 왕관 흔들기 애니메이션 (기계적 회전 금지)
- 서버 거부 롤백: desaturation + Y-axis bounce 0.2초, 색 플래시 금지
- 전체 에셋 목록: 31개 (art-director 명세 참조)

---

## Dependencies

- `design/ux/inventory.md` — APPROVED ✅
- `design/art/art-bible.md` — 완료 (ART-001 Sprint 7) ✅
- `design/ux/hud.md` — 완료 (UX-001 Sprint 7) ✅
- `WeaponSystem`, `JobSystem`, `LootManager`, `LevelSystem`, `TraitTreeSystem` — L2/L3 레이어 구현 완료 필요
- `CombatSystem.IsInCombat()` — 서버 측 InCombat 조회 API 필요

## Open Questions (구현 전 확정 필요)

| # | 질문 | 우선순위 | 담당 |
|---|------|---------|------|
| OQ-01 | 인벤토리 최대 슬롯 수 및 스크롤 처리 | High | **RESOLVED** — 20슬롯 고정(5열×4행) + 초과 시 스크롤 |
| OQ-03 | 현재 착용 아이템 그리드 표시 방식 (테두리 vs 배지) | Medium | 기획 |
| OQ-04 | 특성 포인트 리셋 가능 여부 — TraitTreeSystem 선행 설계 필요 | Medium | 기획 |
| OQ-05 | 3D 뷰어 회전 (마우스 드래그) 지원 여부 | Low | 기획 |

---

## Agent Routing

| Phase | 에이전트 | 역할 |
|-------|---------|------|
| 설계 검토 | `game-server-engineer` | ServerRpc 설계 검증, 보안 원칙 준수 확인 |
| 설계 검토 | `game-client-engineer` | 낙관적 업데이트 패턴, 3D 뷰어 구현 방식 |
| 엔진 가이드 | `unity-ui-specialist` | UI 프레임워크 선택, RenderTexture 설정 |
| 구현 | `ui-programmer` (+ `unity-specialist`) | 코드 구현 |
| QA 검토 | `game-qa-reviewer` | AC 커버리지 + GDD 정합성 |
| QA 검토 | `game-client-engineer` | 클라이언트 성능 + 낙관적 업데이트 패턴 |

---

## Completion Notes

**Completed**: 2026-05-31
**Criteria**: 9/14 PASS (3 DEFERRED — 의존 시스템 미구현, 1 NOT_VERIFIABLE — 에디터 해상도 확인)
**Verdict**: COMPLETE WITH NOTES

### 구현 완료 파일

| 파일 | 설명 |
|------|------|
| `BeTheKing/Assets/Scripts/UI/InventoryScreen.cs` | 오버레이 메인 컨트롤러 |
| `BeTheKing/Assets/Scripts/UI/InventoryCharacterPanel.cs` | 캐릭터 패널 + 슬롯 + 롤백 |
| `BeTheKing/Assets/Scripts/UI/InventoryGridPanel.cs` | 20슬롯 그리드 + 스크롤 |
| `BeTheKing/Assets/Scripts/UI/InventoryTraitPanel.cs` | 특성 트리 탭 |
| `BeTheKing/Assets/Scripts/UI/CharacterViewerController.cs` | On-Demand RenderTexture 뷰어 |
| `BeTheKing/Assets/Scripts/UI/ItemGridSlot.cs` | 슬롯 컴포넌트 + 드래그앤드롭 |
| `BeTheKing/Assets/Scripts/Networking/InventoryEquipComponent.cs` | NetworkBehaviour 서버 권위 게이트 |

### DEFERRED AC (의존 시스템 완료 후 커버)

| AC | 선행 조건 |
|----|---------|
| AC-3 (3D 뷰어 반영) | 클라이언트 DisguiseSystem 미러 |
| AC-4 (장착 낙관적 업데이트) | 서버 인벤토리 레코드 시스템 |
| AC-5 (전투중 서버 재검증) | `CombatSystem.IsInCombat(clientId)` API |
| AC-8 (특성 투자 스탯) | `TraitTreeSystem.InvestPoint(clientId, direction)` API |

### Tech Debt 등록 (docs/tech-debt-register.md)

- WeaponSystem.EquipWeaponServerRpc 소유권 충돌 (B-4) — 서버 전용 API 추가 필요
- 서버 인벤토리 레코드 미구현 → OwnsCostume/TryResolveWeapon 스텁
- CombatSystem.IsInCombat() 미구현 → ResolveInCombat 스텁
- TraitTreeSystem.InvestPoint(clientId) API 부재
- Legacy Input.GetKeyDown → New Input System 전환 필요

**Code Review**: CHANGES REQUIRED → 수정 완료 (BLOCKING 2건: StopCoroutine 패턴, CloseRoutine 경쟁 조건)
