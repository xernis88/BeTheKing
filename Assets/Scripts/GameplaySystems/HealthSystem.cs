// Implements: C-01 — HP 사망 모델 (사용자 확정 2026-06-03)
// C-06 — _currentHp / _isDead → NetworkVariable (Host Migration 대응)
// GDD: design/GAME_RULE.md §6 전투 시스템
//
// 설계: HP=0 즉시 사망. 서버 권위 전용.
//      _currentHp / _isDead를 NetworkVariable로 관리해 Host Migration 후에도 HP 상태가 보존된다.
//      클라이언트는 읽기 전용으로 구독 가능 (HUD HP 표시 등).
//      스태미나는 행동 자원으로만 사용 — HealthSystem과 독립.

using BeTheKing.CoreServices;
using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.GameplaySystems
{
    /// <summary>
    /// 플레이어 HP를 서버 권위로 관리한다.
    /// HP가 0 이하가 되면 즉시 <see cref="PlayerManager.HandlePlayerDeath"/>를 호출한다.
    /// <para>
    /// <see cref="CurrentHp"/>와 <see cref="IsDead"/>는 NetworkVariable이므로
    /// 클라이언트에서 읽기 가능하며 Host Migration 후에도 상태가 보존된다.
    /// </para>
    /// </summary>
    public class HealthSystem : NetworkBehaviour
    {
        [Header("Balance — 밸런스 시 확정")]
        [Tooltip("최대 HP. 기본 100.")]
        [SerializeField] private float _maxHp = 100f;

        // Host Migration 대응: NetworkVariable로 관리해 새 Host도 HP 상태를 이어받는다.
        private readonly NetworkVariable<float> _currentHp = new NetworkVariable<float>(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

        private readonly NetworkVariable<bool> _isDead = new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

        public float MaxHp => _maxHp;
        public float CurrentHp => _currentHp.Value;
        public bool IsDead => _isDead.Value;

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            _currentHp.Value = _maxHp;
            _isDead.Value = false;
        }

        /// <summary>
        /// 피해를 적용한다. 서버 전용.
        /// HP가 0 이하가 되면 <see cref="PlayerManager.HandlePlayerDeath"/>를 호출한다.
        /// </summary>
        /// <param name="amount">피해량. 0보다 커야 한다.</param>
        public void TakeDamage(float amount)
        {
            if (!IsServer || _isDead.Value || amount <= 0f) return;

            _currentHp.Value = Mathf.Max(0f, _currentHp.Value - amount);

            if (_currentHp.Value <= 0f)
            {
                _isDead.Value = true;
                PlayerManager.Instance?.HandlePlayerDeath(OwnerClientId);
            }
        }

        /// <summary>HP를 회복한다. 서버 전용. 최대 HP를 초과하지 않는다.</summary>
        public void Heal(float amount)
        {
            if (!IsServer || _isDead.Value || amount <= 0f) return;
            _currentHp.Value = Mathf.Min(_maxHp, _currentHp.Value + amount);
        }
    }
}
