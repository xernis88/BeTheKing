// BeTheKing — 로컬 플레이어 추적 카메라
//
// 설계: 탑다운 고정각(45°) 오프셋 추적 카메라.
//       IsOwner인 PlayerObject가 스폰되면 자신에게 카메라를 부착한다.
//       카메라는 소유 클라이언트 씬에만 존재하는 Main Camera를 추적한다.

using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.GameplaySystems
{
    /// <summary>
    /// 소유 클라이언트(IsOwner)의 PlayerObject를 탑다운 뷰로 추적하는 카메라 컨트롤러.
    /// <para>
    ///   OnNetworkSpawn 시 <see cref="IsOwner"/>면 <see cref="Camera.main"/>을 이 오브젝트에 추적 연결한다.
    ///   카메라는 <see cref="_offset"/> 위치에서 <see cref="_lookAtOffset"/>을 바라본다.
    /// </para>
    /// </summary>
    public class PlayerCameraController : NetworkBehaviour
    {
        [Header("Camera Settings")]
        [Tooltip("플레이어 기준 카메라 오프셋. 탑다운 기본값: (0, 12, -8)")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 12f, -8f);

        [Tooltip("카메라가 바라볼 로컬 오프셋 (눈높이 보정). 기본: (0, 1, 0)")]
        [SerializeField] private Vector3 _lookAtOffset = new Vector3(0f, 1f, 0f);

        [Tooltip("카메라 추적 부드러움 (Lerp). 1=즉시, 0.1=부드럽게")]
        [SerializeField] private float _smoothSpeed = 0.15f;

        private Transform _cameraTransform;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner) return;

            var cam = Camera.main;
            if (cam == null)
            {
                Debug.LogWarning("[PlayerCameraController] Camera.main을 찾지 못했습니다.");
                return;
            }

            _cameraTransform = cam.transform;
            enabled = true;
            // 카메라를 즉시 목표 위치로 스냅 (초기 점프 방지)
            _cameraTransform.position = transform.position + _offset;
            _cameraTransform.LookAt(transform.position + _lookAtOffset);
        }

        private void LateUpdate()
        {
            if (!IsOwner || _cameraTransform == null) return;

            Vector3 target = transform.position + _offset;
            _cameraTransform.position = Vector3.Lerp(_cameraTransform.position, target, _smoothSpeed);
            _cameraTransform.LookAt(transform.position + _lookAtOffset);
        }

        public override void OnNetworkDespawn()
        {
            enabled = false;
        }
    }
}
