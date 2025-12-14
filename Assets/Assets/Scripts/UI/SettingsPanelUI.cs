using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private ManualSaveButton manualSaveHandler;
    
    // Public properties để CursorHoverManager có thể truy cập
    public GameObject PanelRoot => panelRoot;
    public Button SettingsButton => settingsButton;

    [Header("Behavior")]
    [SerializeField] private bool hidePanelOnStart = true;
    
    private RectTransform settingsButtonRect;

    private void Awake()
    {
        if (panelRoot == null)
            Debug.LogWarning("[SettingsPanelUI] Panel root chưa được gán.");

        if (hidePanelOnStart && panelRoot != null)
            panelRoot.SetActive(false);

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(TogglePanel);
            settingsButtonRect = settingsButton.GetComponent<RectTransform>();
        }
        else
            Debug.LogWarning("[SettingsPanelUI] Chưa gán button Settings.");

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        if (saveButton != null)
            saveButton.onClick.AddListener(HandleSaveClicked);
        else
            Debug.LogWarning("[SettingsPanelUI] Chưa gán button Save.");

        if (manualSaveHandler == null)
            manualSaveHandler = GetComponentInChildren<ManualSaveButton>(true);
    }

    private void OnDestroy()
    {
        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(TogglePanel);
        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePanel);
        if (saveButton != null)
            saveButton.onClick.RemoveListener(HandleSaveClicked);
    }

    private void TogglePanel()
    {
        if (panelRoot == null) return;
        panelRoot.SetActive(!panelRoot.activeSelf);
    }

    private void ClosePanel()
    {
        if (panelRoot == null) return;
        panelRoot.SetActive(false);
    }

    private void HandleSaveClicked()
    {
        if (manualSaveHandler != null)
        {
            manualSaveHandler.TriggerSave();
        }
        else
        {
            Debug.LogWarning("[SettingsPanelUI] Không có ManualSaveButton để gọi save.");
        }
    }
}

