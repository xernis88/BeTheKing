// 개발용 자동 Host 시작 — Play Mode 진입 시 자동으로 Host + InGame 전환
// ENABLE_DEV_AUTOSTART 심볼이 정의돼 있을 때만 동작
// 활성화: Project Settings > Player > Scripting Define Symbols에 ENABLE_DEV_AUTOSTART 추가
using System.Collections;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class DevQuickStart
{
    private const string MenuPath = "BeTheKing/Dev Auto Start";
    private const string PrefKey  = "BTK_DevAutoStart";

    static DevQuickStart()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem(MenuPath)]
    private static void ToggleAutoStart()
    {
        bool current = EditorPrefs.GetBool(PrefKey, false);
        EditorPrefs.SetBool(PrefKey, !current);
        Debug.Log($"[DevQuickStart] Auto-start {(!current ? "ON" : "OFF")}");
    }

    [MenuItem(MenuPath, true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked(MenuPath, EditorPrefs.GetBool(PrefKey, false));
        return true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        if (!EditorPrefs.GetBool(PrefKey, false)) return;

        // 1프레임 후 Host 시작 (NGO 초기화 대기)
        EditorApplication.delayCall += StartHostDelayed;
    }

    private static void StartHostDelayed()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null)
        {
            Debug.LogError("[DevQuickStart] NetworkManager.Singleton null — 씬에 NetworkManager가 있는지 확인");
            return;
        }

        if (nm.IsHost || nm.IsServer) return; // 이미 시작됨

        bool started = nm.StartHost();
        Debug.Log($"[DevQuickStart] StartHost → {started}. IsHost={nm.IsHost}");

        if (started)
            EditorApplication.delayCall += TransitionToInGame;
    }

    private static void TransitionToInGame()
    {
        var gsm = BeTheKing.Foundation.GameStateManager.Instance;
        if (gsm == null)
        {
            Debug.LogError("[DevQuickStart] GameStateManager.Instance null");
            return;
        }
        if (gsm.Current != BeTheKing.Foundation.GameState.Lobby)
        {
            Debug.Log($"[DevQuickStart] State={gsm.Current} (Lobby 아님, 전환 스킵)");
            return;
        }

        gsm.TransitionTo(BeTheKing.Foundation.GameState.Loading);
        EditorApplication.delayCall += () =>
        {
            var g = BeTheKing.Foundation.GameStateManager.Instance;
            if (g?.Current == BeTheKing.Foundation.GameState.Loading)
            {
                g.TransitionTo(BeTheKing.Foundation.GameState.InGame);
                Debug.Log("[DevQuickStart] → InGame 전환 완료");
            }
        };
    }
}
