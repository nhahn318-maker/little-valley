using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Quản lý Main Menu - xử lý các button và chuyển scene
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string loginSceneName = "LoginScene";
    
    [Header("Settings Panel")]
    [Tooltip("Button để mở/đóng settings panel")]
    [SerializeField] private Button settingsButton;
    
    [Tooltip("Panel setting (sẽ được active/inactive khi click button)")]
    [SerializeField] private GameObject settingsPanel;
    
    private void Start()
    {
        // Setup settings button nếu có
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(ToggleSettingsPanel);
        }
        
        // Ẩn settings panel ban đầu
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        // Tự động tìm SettingsPanelUI nếu chưa gán
        if (settingsPanel == null)
        {
            SettingsPanelUI settingsPanelUI = FindObjectOfType<SettingsPanelUI>();
            if (settingsPanelUI != null && settingsPanelUI.PanelRoot != null)
            {
                settingsPanel = settingsPanelUI.PanelRoot;
                Debug.Log("[MainMenuManager] Đã tự động tìm thấy settings panel từ SettingsPanelUI");
            }
        }
        
        // Tự động tìm settings button nếu chưa gán
        if (settingsButton == null)
        {
            GameObject buttonObj = GameObject.Find("Button_Setting");
            if (buttonObj != null)
            {
                settingsButton = buttonObj.GetComponent<Button>();
                if (settingsButton != null)
                {
                    settingsButton.onClick.AddListener(ToggleSettingsPanel);
                    Debug.Log("[MainMenuManager] Đã tự động tìm thấy settings button");
                }
            }
        }
    }
    
    private void OnDestroy()
    {
        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(ToggleSettingsPanel);
        }
    }
    
    /// <summary>
    /// Toggle settings panel (mở nếu đang đóng, đóng nếu đang mở)
    /// </summary>
    public void ToggleSettingsPanel()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("[MainMenuManager] Settings panel chưa được gán!");
            return;
        }
        
        bool isOpening = !settingsPanel.activeSelf;
        settingsPanel.SetActive(isOpening);
        
        Debug.Log($"[MainMenuManager] Settings panel: {(isOpening ? "Mở" : "Đóng")}");
    }
    
    /// <summary>
    /// Mở settings panel
    /// </summary>
    public void OpenSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Đóng settings panel
    /// </summary>
    public void CloseSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    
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

