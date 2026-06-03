// Implements: design/gdd/02-gameplay-systems.md — PlayerController (입력 → 서버 권위 이동)
//
// 설계 결정 (사용자 확정):
//   Q1 이동 전송: 변화 시에만 ServerRpc 전송 + 서버 캐시(_lastDir) 지속 적용.
//   Q2 이동 기준: 월드축 고정 (W=+Z, S=-Z, D=+X, A=-X). 물리/카메라 의존 없음.
//   Q3 물리:      없음. transform.position 직접 이동 — NetworkTransform이 클라에 동기화.
//   Q4 홀드 연동: 다음 스토리로 분리.
//
//   IsOwner && IsServer 패턴 금지 — 입력 경로(IsOwner)와 적용 경로(IsServer) 분리.
//   입력 API: 레거시 UnityEngine.Input 사용 (InventoryScreen.cs 등과 동일).

using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.GameplaySystems
{
    /// <summary>
    /// 소유 클라이언트의 입력을 감지해 서버 권위 이동으로 변환하는 컨트롤러.
    /// WASD → 월드축 이동. 방향 변화 시에만 MoveServerRpc 전송, 서버가 transform.position 직접 적용.
    /// </summary>
    public class PlayerController : NetworkBehaviour
    {
        // ── Inspector 참조 ──────────────────────────────────────────────────

        [Header("System References")]
        [Tooltip("달리기 상태를 관리하는 MovementSystem. 동일 PlayerObject에 부착.")]
        [SerializeField] private MovementSystem _movement;

        // ── Balance ────────────────────────────────────────────────────────

        [Header("Balance — 밸런스 시 확정")]
        [Tooltip("기본 이동 속도(m/s).")]
        [SerializeField] private float _moveSpeed = 5f;

        // ── 클라이언트 입력 상태 ────────────────────────────────────────────

        private Vector3 _prevSentDir = Vector3.positiveInfinity;
        private bool _prevSprinting;

        // ── 서버 적용 상태 ─────────────────────────────────────────────────

        private Vector3 _lastDir; // 서버 캐시: 마지막 수신 수평 이동 방향

        // ── Unity / NGO Lifecycle ──────────────────────────────────────────

        public override void OnNetworkSpawn()
        {
            enabled = IsOwner || IsServer;
        }

        private void Update()
        {
            // 입력 경로(소유 클라)와 적용 경로(서버)는 독립적으로 동작한다.
            if (IsOwner)
                HandleOwnerInput();

            if (IsServer)
                ApplyServerMovement();
        }

        // ── Owner: 입력 처리 ───────────────────────────────────────────────

        /// <summary>소유 클라이언트의 입력을 읽어 변화 시에만 서버로 전송한다.</summary>
        private void HandleOwnerInput()
        {
            // InGame 상태에서만 입력을 받는다.
            var state = Foundation.GameStateManager.Instance;
            if (state == null || state.Current != Foundation.GameState.InGame)
                return;

            HandleMovementInput();
            HandleSprintInput();
            HandleSkillInput();
            HandleInteractionInput();
        }

        /// <summary>
        /// WASD를 카메라 상대 방향으로 변환하고, 직전 전송 방향과 다를 때만 MoveServerRpc를 호출한다.
        /// </summary>
        private void HandleMovementInput()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            // 월드축 고정: W=+Z(북), S=-Z(남), D=+X(동), A=-X(서)
            Vector3 worldDir = new Vector3(h, 0f, v);
            if (worldDir.sqrMagnitude > 1f) worldDir.Normalize();

            if (!Approximately(worldDir, _prevSentDir))
            {
                _prevSentDir = worldDir;
                if (IsHost)
                    _lastDir = worldDir; // Host: RPC 없이 즉시 적용
                else
                    MoveServerRpc(worldDir);
            }
        }

        /// <summary>Shift 키 상태에 따라 달리기를 토글한다. 상태 변화 시에만 전송.</summary>
        private void HandleSprintInput()
        {
            bool sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            if (sprinting != _prevSprinting)
            {
                _prevSprinting = sprinting;
                SprintServerRpc(sprinting);
            }
        }

        /// <summary>Q / E / R 스킬 키 감지. TODO: 스킬 시스템 연결 (마우스 커서 방향 기준, 다음 스토리).</summary>
        private void HandleSkillInput()
        {
            if (Input.GetKeyDown(KeyCode.Q))
                Debug.Log("[PlayerController] Skill-Q pressed"); // TODO: 스킬 시스템 연결
            if (Input.GetKeyDown(KeyCode.E))
                Debug.Log("[PlayerController] Skill-E pressed"); // TODO: 스킬 시스템 연결
            if (Input.GetKeyDown(KeyCode.R))
                Debug.Log("[PlayerController] Skill-R pressed"); // TODO: 스킬 시스템 연결
        }

        /// <summary>F 상호작용 키 감지. TODO: 프록시미티 감지 + GeneralInteractionSystem 연결 (다음 스토리).</summary>
        private void HandleInteractionInput()
        {
            if (Input.GetKeyDown(KeyCode.F))
                Debug.Log("[PlayerController] Interaction pressed"); // TODO: GeneralInteractionSystem 연결
        }

        // ── Server: 이동 적용 ──────────────────────────────────────────────

        /// <summary>
        /// 서버에서 매 프레임 캐시된 방향(_lastDir)과 누적 중력을 CharacterController에 적용한다.
        /// </summary>
        private void ApplyServerMovement()
        {
            if (_lastDir.sqrMagnitude < 0.0001f) return;
            float speed = (_movement != null && _movement.IsSprinting) ? _moveSpeed * SprintMultiplier : _moveSpeed;
            // 물리 없는 직접 좌표 이동 — NetworkTransform이 클라에 동기화
            Vector3 next = transform.position + _lastDir * speed * Time.deltaTime;
            next.y = transform.position.y; // Y 고정 (플랫 맵)
            transform.position = next;
        }

        // 달리기 속도 배수. 밸런스 시 확정 — MovementSystem이 속도 자체는 관리하지 않으므로 여기서 적용.
        private const float SprintMultiplier = 1.6f;

        // ── RPC (NGO 2.11.2) ───────────────────────────────────────────────

        public override void OnNetworkDespawn()
        {
            // 소유 클라 비정상 종료 시 서버 인스턴스 유령 이동 방지
            _lastDir = Vector3.zero;
        }

        /// <summary>소유 클라이언트가 이동 방향이 바뀔 때 호출. 서버는 방향을 캐시해 지속 적용한다.</summary>
        [Rpc(SendTo.Server)]
        private void MoveServerRpc(Vector3 direction)
        {
            direction.y = 0f;
            // 서버 권위: 클라이언트 보고 크기를 신뢰하지 않고 단위 벡터로 클램프
            _lastDir = direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }

        /// <summary>소유 클라이언트가 Shift 상태가 바뀔 때 호출. 서버에서 MovementSystem을 토글한다.</summary>
        [Rpc(SendTo.Server)]
        private void SprintServerRpc(bool sprinting)
        {
            if (_movement == null)
                return;

            if (sprinting)
                _movement.RequestSprint();
            else
                _movement.StopSprint();
        }

        // ── Helpers ────────────────────────────────────────────────────────

        /// <summary>두 방향 벡터가 사실상 동일한지 판정 (전송 변화 감지용).</summary>
        private static bool Approximately(Vector3 a, Vector3 b)
        {
            return (a - b).sqrMagnitude < 0.0001f;
        }
    }
}
