using UnityEngine;

/// <summary>
/// Quản lý UI đồng hồ theo mùa
/// - Mùa Xuân và Hạ: dùng chung 1 đồng hồ
/// - Mùa Thu: 1 đồng hồ riêng
/// - Mùa Đông: 1 đồng hồ riêng
/// </summary>
public class SeasonClockManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private SeasonManager seasonManager;

    [Header("Clock UIs")]
    [Tooltip("Đồng hồ dùng cho mùa Xuân và Hạ")]
    [SerializeField] private GameObject clockSpringSummer;
    
    [Tooltip("Đồng hồ dùng cho mùa Thu")]
    [SerializeField] private GameObject clockFall;
    
    [Tooltip("Đồng hồ dùng cho mùa Đông")]
    [SerializeField] private GameObject clockWinter;

    private void Awake()
    {
        // Tự tìm SeasonManager nếu chưa gán
        if (seasonManager == null)
            seasonManager = FindObjectOfType<SeasonManager>();
    }

    private void Start()
    {
        // Subscribe vào event đổi mùa
        if (seasonManager != null)
        {
            seasonManager.OnSeasonChanged += OnSeasonChanged;
            
            // Cập nhật UI ngay khi Start
            UpdateClockUI(seasonManager.GetCurrentSeason());
        }
        else
        {
            Debug.LogWarning("[SeasonClockManager] Không tìm thấy SeasonManager!");
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe khi destroy
        if (seasonManager != null)
            seasonManager.OnSeasonChanged -= OnSeasonChanged;
    }

    /// <summary>
    /// Xử lý khi đổi mùa: cập nhật UI đồng hồ
    /// </summary>
    private void OnSeasonChanged(Season newSeason)
    {
        UpdateClockUI(newSeason);
    }

    /// <summary>
    /// Cập nhật UI đồng hồ theo mùa
    /// </summary>
    private void UpdateClockUI(Season season)
    {
        // Tắt tất cả đồng hồ trước
        if (clockSpringSummer != null) clockSpringSummer.SetActive(false);
        if (clockFall != null) clockFall.SetActive(false);
        if (clockWinter != null) clockWinter.SetActive(false);

        // Bật đồng hồ phù hợp với mùa
        switch (season)
        {
            case Season.Spring:
            case Season.Summer:
                if (clockSpringSummer != null)
                {
                    clockSpringSummer.SetActive(true);
                    Debug.Log($"[SeasonClockManager] Đã bật đồng hồ Xuân/Hạ cho mùa {season}");
                }
                break;

            case Season.Fall:
                if (clockFall != null)
                {
                    clockFall.SetActive(true);
                    Debug.Log($"[SeasonClockManager] Đã bật đồng hồ Thu cho mùa {season}");
                }
                break;

            case Season.Winter:
                if (clockWinter != null)
                {
                    clockWinter.SetActive(true);
                    Debug.Log($"[SeasonClockManager] Đã bật đồng hồ Đông cho mùa {season}");
                }
                break;
        }
    }

    /// <summary>
    /// Cập nhật UI đồng hồ ngay lập tức (có thể gọi từ code khác nếu cần)
    /// </summary>
    public void RefreshClockUI()
    {
        if (seasonManager != null)
            UpdateClockUI(seasonManager.GetCurrentSeason());
    }
}

