// Implements: design/gdd/04-victory-endgame.md — ThroneZone
// Story: production/epics/epic-victory-endgame/VE-002
//
// 왕자 NPC 처치 전: 왕좌 영역 게이트 상태 (PrinceNPCAI가 침입자 공격)
// 왕자 NPC 처치 후: OpenFully() 호출 → IsFullyOpen = true → 게이트 해제

using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.GameplaySystems
{
    /// <summary>
    /// 왕좌 영역의 개방 상태를 관리한다.
    /// <para>
    ///   왕자 NPC 처치 시 <see cref="PrinceNPCAI"/>가 <see cref="OpenFully"/>를 호출한다.
    ///   <see cref="IsFullyOpen"/>이 true가 되면 클라이언트에서 시각 반응이 가능하다.
    /// </para>
    /// </summary>
    public class ThroneZone : NetworkBehaviour
    {
        /// <summary>왕자 NPC 처치 후 완전 개방 여부. 모든 클라이언트에서 읽기 가능.</summary>
        public NetworkVariable<bool> IsFullyOpen = new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

        /// <summary>왕좌 영역을 완전 개방한다. 왕자 NPC 처치 시 PrinceNPCAI에서 호출된다.</summary>
        public virtual void OpenFully()
        {
            if (!IsServer) return;
            if (IsFullyOpen.Value) return;
            IsFullyOpen.Value = true;
            Debug.Log("[ThroneZone] 왕자 NPC 처치 — 왕좌 영역 완전 개방.");
        }
    }
}
