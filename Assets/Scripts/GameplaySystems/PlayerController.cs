// Implements: design/gdd/02-gameplay-systems.md — PlayerController (입력 → 서버 권위 이동)
//
// 설계 결정 (사용자 확정):
//   Q1 이동 전송: 변화 시에만 ServerRpc 전송 + 서버 캐시(_lastDir) 지속 적용.
//                매 프레임 전송 대신 방향이 바뀔 때만 MoveServerRpc 호출.
//   Q2 이동 기준: 카메라 상대 이동. Awake에서 Camera를 1회 캐싱하고
//                카메라 forward/right 기준으로 입력을 월드 방향으로 변환.
//   Q3 중력:      포함. 서버에서 _verticalVelocity를 누적해 CharacterController에 적용.
//   Q4 홀드 연동: 다음 스토리로 분리. 이번엔 기본 이동/달리기/스킬키·상호작용키 감지만.
//
//   IsOwner && IsServer 패턴 금지 — 비Host 플레이어(IsOwner=true, IsServer=false)도
//   이동해야 하므로 입력 경로(IsOwner)와 적용 경로(IsServer)를 분리한다.
//
//   입력 API: 프로젝트 MVP 컨벤션에 따라 레거시 UnityEngine.Input 사용
//   (InventoryScreen.cs 등과 동일 — InputSystem 미전환).

using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.GameplaySystems
{
    /// <summary>
    /// 소유 클라이언트의 입력을 감지해 서버 권위 이동으로 변환하는 컨트롤러.
    /// <para>
    ///   - WASD: 카메라 상대 이동. 방향 변화 시에만 <c>MoveServerRpc</c>로 전송하고,
    ///           서버는 마지막 방향(<c>_lastDir</c>)을 캐시해 매 프레임 적용한다.
    ///   - Shift: 달리기. <c>SprintServerRpc</c>로 <see cref="MovementSystem"/> 토글.
    ///   - Q / E / R: 스킬 키 감지 (TODO: 스킬 시스템 연결, 다음 스토리).
    ///   - F: 상호작용 키 감지 (TODO: 프록시미티 + GeneralInteractionSystem 연결, 다음 스토리).
    ///   - 중력: 서버에서 <c>_verticalVelocity</c>를 누적해 적용.
    /// </para>
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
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

        [Tooltip("중력 가속도(m/s^2). 음수.")]
        [SerializeField] private float _gravity = -9.81f;

        // ── 캐싱 ───────────────────────────────────────────────────────────

        private CharacterController _charController;
        private Camera _camera;                 // 소유 클라이언트 전용: 카메라 상대 이동 기준

        // ── 클라이언트 입력 상태 ────────────────────────────────────────────

        private Vector3 _prevSentDir = Vector3.positiveInfinity; // 직전 전송 방향 — 변화 감지용
        private bool _prevSprinting;                             // 직전 전송 달리기 상태

        // ── 서버 적용 상태 ─────────────────────────────────────────────────

        private Vector3 _lastDir;            // 서버 캐시: 마지막 수신 수평 이동 방향(정규화)
        private float _verticalVelocity;     // 서버: 누적 수직 속도(중력)

        // ── Unity / NGO Lifecycle ──────────────────────────────────────────

        private void Awake()
        {
            // CharacterController는 모든 인스턴스에 필요(서버 적용·소유 클라 모두 동일 컴포넌트 참조).
            _charController = GetComponent<CharacterController>();
        }

        public override void OnNetworkSpawn()
        {
            // 카메라 캐싱은 소유 클라이언트에서만. Camera.main을 Update에서 참조하지 않도록 1회 캐싱.
            if (IsOwner)
            {
                _camera = Camera.main;
                if (_camera == null)
                    Debug.LogWarning("[PlayerController] Camera.main을 찾지 못했습니다. 이동 방향이 월드 기준으로 처리됩니다.");
            }

            // 소유하지 않은 인스턴스는 입력 Update가 불필요.
            // 서버는 적용 Update가 필요하므로 컴포넌트를 비활성화하지 않는다.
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
            Vector3 input = new Vector3(h, 0f, v);

            Vector3 worldDir;
            if (input.sqrMagnitude < 0.0001f)
            {
                worldDir = Vector3.zero;
            }
            else
            {
                worldDir = CameraRelative(input.normalized);
            }

            // 변화 시에만 전송 — 서버는 마지막 방향을 캐시해 지속 적용한다.
            if (!Approximately(worldDir, _prevSentDir))
            {
                _prevSentDir = worldDir;
                MoveServerRpc(worldDir);
            }
        }

        /// <summary>입력 벡터를 카메라 forward/right(수평 평면 투영) 기준 월드 방향으로 변환한다.</summary>
        private Vector3 CameraRelative(Vector3 input)
        {
            if (_camera == null)
                return input; // 카메라 없으면 월드 기준 fallback.

            Transform cam = _camera.transform;

            Vector3 forward = cam.forward;
            Vector3 right = cam.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 dir = forward * input.z + right * input.x;
            return dir.sqrMagnitude > 1f ? dir.normalized : dir;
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
            float dt = Time.deltaTime;

            // 중력 누적. 접지 시 작은 음수로 고정해 경사·계단에서 붙어 있도록 한다.
            if (_charController.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;
            else
                _verticalVelocity += _gravity * dt;

            float speed = (_movement != null && _movement.IsSprinting) ? _moveSpeed * SprintMultiplier : _moveSpeed;

            Vector3 horizontal = _lastDir * speed;
            Vector3 motion = horizontal + Vector3.up * _verticalVelocity;

            _charController.Move(motion * dt);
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
