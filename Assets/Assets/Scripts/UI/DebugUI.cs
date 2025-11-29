using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI Debug Panel để test các chức năng trong game (skip ngày, skip mùa, etc.)
/// </summary>
public class DebugUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DayAndNightManager dayNightManager;
    [SerializeField] private SeasonManager seasonManager;

    [Header("UI Elements")]
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private Button btnSkipDay;
    [SerializeField] private Button btnSkipSeason;
    [SerializeField] private Button btnTogglePanel;
    [SerializeField] private Text textInfo;

    [Header("Settings")]
    [Tooltip("Phím để toggle debug panel (mặc định F1)")]
    [SerializeField] private KeyCode toggleKey = KeyCode.F1;
    [Tooltip("Có tự động tìm references không?")]
    [SerializeField] private bool autoFindReferences = true;

    private void Start()
    {
        // Tự động tìm references nếu chưa gán
        if (autoFindReferences)
        {
            if (dayNightManager == null)
                dayNightManager = FindObjectOfType<DayAndNightManager>();
            if (seasonManager == null)
                seasonManager = FindObjectOfType<SeasonManager>();
        }

        // Setup buttons
        if (btnSkipDay != null)
            btnSkipDay.onClick.AddListener(OnSkipDayClicked);
        
        if (btnSkipSeason != null)
            btnSkipSeason.onClick.AddListener(OnSkipSeasonClicked);

        if (btnTogglePanel != null)
            btnTogglePanel.onClick.AddListener(TogglePanel);

        // Ẩn panel mặc định
        if (debugPanel != null)
            debugPanel.SetActive(false);

        UpdateInfoText();
    }

    private void Update()
    {
        // Toggle panel bằng phím
        if (Input.GetKeyDown(toggleKey))
        {
            TogglePanel();
        }
    }

    private void TogglePanel()
    {
        if (debugPanel != null)
        {
            bool isActive = debugPanel.activeSelf;
            debugPanel.SetActive(!isActive);
        }
    }

    private void OnSkipDayClicked()
    {
        if (dayNightManager != null)
        {
            dayNightManager.SkipOneDay();
            Debug.Log("[DebugUI] Đã skip 1 ngày");
            UpdateInfoText();
        }
        else
        {
            Debug.LogWarning("[DebugUI] DayAndNightManager không tìm thấy!");
        }
    }

    private void OnSkipSeasonClicked()
    {
        if (seasonManager != null)
        {
            seasonManager.ForceChangeToNextSeason();
            Debug.Log("[DebugUI] Đã skip sang mùa tiếp theo");
            UpdateInfoText();
        }
        else
        {
            Debug.LogWarning("[DebugUI] SeasonManager không tìm thấy!");
        }
    }

    private void UpdateInfoText()
    {
        if (textInfo == null) return;

        string info = "=== DEBUG INFO ===\n";
        
        if (dayNightManager != null)
        {
            float secondsOfDay = dayNightManager.GetGameSecondsOfDay();
            int hours = Mathf.FloorToInt(secondsOfDay / 3600f);
            int minutes = Mathf.FloorToInt((secondsOfDay % 3600f) / 60f);
            info += $"Thời gian: {hours:00}:{minutes:00}\n";
        }

        if (seasonManager != null)
        {
            Season currentSeason = seasonManager.GetCurrentSeason();
            string seasonName = seasonManager.GetSeasonName(currentSeason);
            int daysInSeason = seasonManager.GetDaysInCurrentSeason();
            int year = seasonManager.GetCurrentYear();
            info += $"Mùa: {seasonName}\n";
            info += $"Ngày trong mùa: {daysInSeason + 1}\n";
            info += $"Năm: {year}\n";
        }

        info += $"\nNhấn {toggleKey} để ẩn/hiện panel";

        textInfo.text = info;
    }

    /// <summary>
    /// Public method để các script khác có thể gọi skip ngày
    /// </summary>
    public void SkipDay()
    {
        OnSkipDayClicked();
    }

    /// <summary>
    /// Public method để các script khác có thể gọi skip mùa
    /// </summary>
    public void SkipSeason()
    {
        OnSkipSeasonClicked();
    }
}

