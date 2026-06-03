// Implements: C-01 — HP 사망 모델 (사용자 확정 2026-06-03)
// GDD: design/GAME_RULE.md §6 전투 시스템
//
// 설계: HP=0 즉시 사망. 서버 권위 전용.
//      스태미나는 행동 자원으로만 사용 — HealthSystem과 독립.

using BeTheKing.CoreServices;
using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.GameplaySystems
{
    /// <summary>
    /// 플레이어 HP를 서버 권위로 관리한다.
    /// HP가 0 이하가 되면 즉시 <see cref="PlayerManager.HandlePlayerDeath"/>를 호출한다.
    /// </summary>
    public class HealthSystem : NetworkBehaviour
    {
        [Header("Balance — 밸런스 시 확정")]
        [Tooltip("최대 HP. 기본 100.")]
        [SerializeField] private float _maxHp = 100f;

        private float _currentHp;
        private bool _isDead;

        public float MaxHp => _maxHp;
        public float CurrentHp => _currentHp;
        public bool IsDead => _isDead;

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            _currentHp = _maxHp;
            _isDead = false;
        }

        /// <summary>
        /// 피해를 적용한다. 서버 전용.
        /// HP가 0 이하가 되면 <see cref="PlayerManager.HandlePlayerDeath"/>를 호출한다.
        /// </summary>
        /// <param name="amount">피해량. 0보다 커야 한다.</param>
        public void TakeDamage(float amount)
        {
            if (!IsServer || _isDead || amount <= 0f) return;

            _currentHp = Mathf.Max(0f, _currentHp - amount);

            if (_currentHp <= 0f)
            {
                _isDead = true;
                PlayerManager.Instance?.HandlePlayerDeath(OwnerClientId);
            }
        }

        /// <summary>HP를 회복한다. 서버 전용. 최대 HP를 초과하지 않는다.</summary>
        public void Heal(float amount)
        {
            if (!IsServer || _isDead || amount <= 0f) return;
            _currentHp = Mathf.Min(_maxHp, _currentHp + amount);
        }
    }
}
