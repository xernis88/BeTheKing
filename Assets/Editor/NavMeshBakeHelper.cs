// DevScene NavMesh 에디터 베이크 헬퍼
using System.Collections;
using System.Reflection;
using Unity.AI.Navigation;
using Unity.AI.Navigation.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class NavMeshBakeHelper
{
    static readonly MethodInfo s_GetBakeOps = typeof(NavMeshAssetManager)
        .GetMethod("GetBakeOperations", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    [MenuItem("BeTheKing/Bake NavMesh")]
    public static void BakeAndSave()
    {
        var surface = Object.FindAnyObjectByType<NavMeshSurface>();
        if (surface == null)
        {
            Debug.LogError("[NavMeshBakeHelper] NavMeshSurface not found.");
            return;
        }

        NavMeshAssetManager.instance.StartBakingSurfaces(new Object[] { surface });
        EditorApplication.update += WaitForBakeAndSave;
        Debug.Log("[NavMeshBakeHelper] Bake started...");
    }

    static void WaitForBakeAndSave()
    {
        if (s_GetBakeOps != null)
        {
            var ops = s_GetBakeOps.Invoke(NavMeshAssetManager.instance, null) as IList;
            if (ops != null && ops.Count > 0) return; // 아직 진행 중
        }

        EditorApplication.update -= WaitForBakeAndSave;
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[NavMeshBakeHelper] NavMesh baked and scene saved.");
    }
}
