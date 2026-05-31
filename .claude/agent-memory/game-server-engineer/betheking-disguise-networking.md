---
name: betheking-disguise-networking
description: BeTheKing 복장(외형) 동기화 = 신원 노출 아님. 직업명/외형은 전체 브로드캐스트, 인벤토리·역할·IsTarget은 서버 전용
metadata:
  type: project
---

BeTheKing에서 **복장(costume) 외형 동기화는 신원 노출이 아니다** — 오히려 위장의 핵심이다.

**Why:** GAME_RULE.md §9 — 플레이어 20명 각각에 대해 동일 복장 NPC 3~4명이 필드에 존재(NPC 카피 구조). 외형은 플레이어/NPC를 구분 불가능하게 만드는 장치이므로, 복장 외형(메시·머티리얼)과 그로부터 유추되는 직업명은 모든 관찰자에게 정상 브로드캐스트되어야 한다. 외형을 숨기면 위장 메카닉 자체가 붕괴.

**숨겨야 하는 것(서버 전용, 절대 ClientRpc 금지):**
- 역할/세력/의도, IsTarget, Fame 수치(GDD: NPC 상호작용 가능/불가로만 유추)
- 인벤토리 아이템 목록 전체(소유 아이템 = 메타 정보)
- 무기 등급의 정확한 수치 — 단, 장착 무기 외형은 전투중 비노출 원칙(§6-B) 적용

**How to apply:** 복장 ClientRpc는 `costumeId`(외형 식별자)만 전체 브로드캐스트 OK. 단 "이 외형을 입은 대상이 플레이어다"라는 사실은 절대 노출 금지 — costumeId는 NPC도 동일하게 송출되어야 구분 불가가 유지됨. 무기는 §6-B에 따라 전투중 외형 비노출(NPC와 구별 최소화). 관련: [[betheking-identity-clientrpc-policy]], [[betheking-design-constraints]]
