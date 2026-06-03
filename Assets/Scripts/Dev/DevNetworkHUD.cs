// DevScene 전용 — Host/Client 연결 버튼 OnGUI
// 빌드 배포 금지: DevScene에만 사용

using Unity.Netcode;
using UnityEngine;

namespace BeTheKing.Dev
{
    public class DevNetworkHUD : MonoBehaviour
    {
        private static readonly GUIStyle _labelStyle = new();
        private static bool _styleInit;

        private void OnGUI()
        {
            if (!_styleInit)
            {
                _labelStyle.fontSize = 14;
                _labelStyle.normal.textColor = Color.white;
                _styleInit = true;
            }

            var nm = NetworkManager.Singleton;
            if (nm == null) return;

            GUILayout.BeginArea(new Rect(10, 10, 220, 160));

            if (!nm.IsClient && !nm.IsServer)
            {
                if (GUILayout.Button("▶ Start Host", GUILayout.Height(36)))
                    nm.StartHost();

                if (GUILayout.Button("▶ Start Client", GUILayout.Height(36)))
                    nm.StartClient();
            }
            else
            {
                string mode = nm.IsHost ? "HOST" : "CLIENT";
                GUILayout.Label($"[{mode}] ClientId: {nm.LocalClientId}", _labelStyle);
                GUILayout.Label($"Connected: {nm.ConnectedClients.Count}", _labelStyle);

                var gsm = BeTheKing.Foundation.GameStateManager.Instance;
                if (gsm != null)
                    GUILayout.Label($"State: {gsm.Current}", _labelStyle);

                GUILayout.Space(6);

                // Host만 게임 시작 가능 — Lobby 상태일 때만 표시
                if (nm.IsHost && gsm != null && gsm.Current == BeTheKing.Foundation.GameState.Lobby)
                {
                    if (GUILayout.Button("▶ Start Game", GUILayout.Height(36)))
                    {
                        // Lobby→Loading→InGame (직행 불가, 2단 전환 필수)
                        gsm.TransitionTo(BeTheKing.Foundation.GameState.Loading);
                        gsm.TransitionTo(BeTheKing.Foundation.GameState.InGame);
                    }
                }

                if (GUILayout.Button("■ Shutdown", GUILayout.Height(30)))
                    nm.Shutdown();
            }

            GUILayout.EndArea();
        }
    }
}
