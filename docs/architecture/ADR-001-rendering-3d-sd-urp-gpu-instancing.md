# ADR-001: 렌더링 — 3D SD 모델 + URP + GPU Instancing

**Status**: Accepted  
**Date**: 2026-05-24  
**Deciders**: 개발자

## Context

BeTheKing은 쿼터뷰 시점의 멀티플레이어 게임으로 동시에 ~100 엔티티(플레이어 20 + NPC ~80)를 렌더링해야 한다. 아트 방향과 렌더링 전략을 확정할 필요가 있다.

## Decision

**3D SD(Super Deformed/치비) 모델 + URP + GPU Instancing** 조합을 채택한다.

- 렌더 파이프라인: **URP** (Unity 6.3 LTS 기본 권장)
- 아트 스타일: **3D SD** — 과장된 비율의 치비형 캐릭터
- NPC 대량 렌더링: **GPU Instancing** 활성화 (동일 메시/머티리얼 NPC 드로우콜 병합)
- 카메라: **3D Perspective** 쿼터뷰 + Cinemachine 추적

## Alternatives Considered

| 옵션 | 이유 |
|------|------|
| 2D 스프라이트 (이소메트릭) | 애니메이션 방향별 스프라이트 관리 비용 높음, 3D 조명/그림자 어려움 |
| 3D 사실적 모델 | 폴리곤 수 증가 → 100 에이전트 렌더 비용 상승, 아트 방향과 불일치 |
| HDRP | SD 스타일에 오버스펙, 모바일 대응 어려움 |

## Consequences

**긍정:**
- SD 모델 특성상 폴리곤 수 적음 → 100 에이전트 렌더링 부담 낮음
- GPU Instancing으로 일반 NPC 드로우콜 대폭 절감
- URP Render Feature로 FOW(밤 시야) 구현 가능
- Shadow Cascades 2단계로 충분 (SD는 그림자 디테일 중요도 낮음)

**제약:**
- NPC가 GPU Instancing 효과를 받으려면 동일 Material 사용 필수 → 개별 NPC 색상 변경 시 MaterialPropertyBlock 활용
- URP 기준으로 셰이더/VFX 작성 — HDRP API와 혼용 불가

## Implementation Notes

- NPC Renderer: `MeshRenderer` + `MaterialPropertyBlock` (인스턴싱 호환)
- 그림자: `Shadow Cascades = 2`, `Shadow Distance = 30m` (쿼터뷰 범위)
- FOW: URP Custom Render Feature (`FogOfWarRenderFeature.cs`)
