#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

/// <summary>
/// Helper script để tự động thêm scene vào Build Settings
/// Chạy script này trong Editor để thêm NameInputScene vào Build Settings
/// </summary>
public class SceneBuildSettingsHelper
{
    [MenuItem("Tools/Add NameInputScene to Build Settings")]
    public static void AddNameInputSceneToBuildSettings()
    {
        // Tìm scene NameInputScene trong Assets
        string[] guids = AssetDatabase.FindAssets("NameInputScene t:Scene");
        
        if (guids.Length == 0)
        {
            Debug.LogError("[SceneBuildSettingsHelper] Không tìm thấy scene NameInputScene! Hãy tạo scene trước.");
            EditorUtility.DisplayDialog("Lỗi", "Không tìm thấy scene NameInputScene!\nHãy tạo scene trước.", "OK");
            return;
        }
        
        string scenePath = AssetDatabase.GUIDToAssetPath(guids[0]);
        
        // Lấy danh sách scene hiện tại trong Build Settings
        var scenes = EditorBuildSettings.scenes.ToList();
        
        // Kiểm tra xem scene đã có trong Build Settings chưa
        if (scenes.Any(s => s.path == scenePath))
        {
            Debug.Log("[SceneBuildSettingsHelper] NameInputScene đã có trong Build Settings!");
            EditorUtility.DisplayDialog("Thông báo", "NameInputScene đã có trong Build Settings!", "OK");
            return;
        }
        
        // Thêm scene vào Build Settings
        var newScene = new EditorBuildSettingsScene(scenePath, true);
        scenes.Add(newScene);
        EditorBuildSettings.scenes = scenes.ToArray();
        
        Debug.Log($"[SceneBuildSettingsHelper] Đã thêm NameInputScene vào Build Settings: {scenePath}");
        EditorUtility.DisplayDialog("Thành công", "Đã thêm NameInputScene vào Build Settings!", "OK");
    }
    
    [MenuItem("Tools/Check All Scenes in Build Settings")]
    public static void CheckAllScenesInBuildSettings()
    {
        var scenes = EditorBuildSettings.scenes;
        Debug.Log($"[SceneBuildSettingsHelper] Số scene trong Build Settings: {scenes.Length}");
        foreach (var scene in scenes)
        {
            Debug.Log($"  - {scene.path} (enabled: {scene.enabled})");
        }
    }
}
#endif

