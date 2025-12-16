using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý Main Menu - xử lý các button và chuyển scene
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string loginSceneName = "LoginScene";
    
    /// <summary>
    /// Chuyển sang Login Scene khi click Play button
    /// </summary>
    public void LoadLoginScene()
    {
        if (string.IsNullOrEmpty(loginSceneName))
        {
            Debug.LogError("[MainMenuManager] Login scene name is empty!");
            return;
        }
        
        Debug.Log($"[MainMenuManager] Loading scene: {loginSceneName}");
        SceneManager.LoadScene(loginSceneName);
    }
    
    /// <summary>
    /// Chuyển scene với tên tùy chỉnh (nếu cần dùng cho các button khác)
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("[MainMenuManager] Scene name is empty!");
            return;
        }
        
        Debug.Log($"[MainMenuManager] Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }
    
    /// <summary>
    /// Thoát game
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("[MainMenuManager] Quitting game...");
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

