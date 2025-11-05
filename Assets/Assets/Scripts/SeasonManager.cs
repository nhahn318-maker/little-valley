using System;
using UnityEngine;

public enum Season
{
    Spring = 0,  // Xuân
    Summer = 1,  // Hạ
    Fall = 2,    // Thu
    Winter = 3   // Đông
}

public class SeasonManager : MonoBehaviour
{
    public static SeasonManager Instance { get; private set; }

    [Header("Refs")]
    [SerializeField] private DayAndNightManager dayNight;

    [Header("Season Settings")]
    [Tooltip("Số ngày trong game cho mỗi mùa. Mặc định: 28 ngày/mùa (1 năm = 4 mùa x 28 ngày = 112 ngày)")]
    [SerializeField] private int daysPerSeason = 28;

    [Header("Debug/Test")]
    [Tooltip("Nhấn phím này để đổi mùa ngay lập tức (chỉ để test)")]
    [SerializeField] private KeyCode forceChangeSeasonKey = KeyCode.N; // N = Next Season

    [Header("Events")]
    public System.Action<Season> OnSeasonChanged;

    private Season _currentSeason = Season.Spring;
    private int _cachedDayIndex = int.MinValue;
    private bool _forceChanged = false; // Flag để bỏ qua tính lại mùa sau khi force đổi
    private bool _isForceMode = false; // Flag để bỏ qua hoàn toàn tính lại mùa từ dayIndex (chỉ dùng khi test)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Tự tìm DayAndNightManager nếu chưa gán
        if (dayNight == null) dayNight = FindObjectOfType<DayAndNightManager>();
    }

    private void Start()
    {
        // Khởi tạo mùa hiện tại từ dayIndex nếu chưa có
        if (dayNight != null && _cachedDayIndex == int.MinValue)
        {
            int dayIndex = GetCurrentGameDayIndex();
            _cachedDayIndex = dayIndex;
            _currentSeason = CalculateSeason(dayIndex);
        }
    }

    private void Update()
    {
        if (dayNight == null) return;

        // Debug: Nhấn phím để đổi mùa ngay lập tức
        if (Input.GetKeyDown(forceChangeSeasonKey))
        {
            ForceChangeToNextSeason();
            return; // Bỏ qua tính lại mùa trong frame này
        }

        // Nếu vừa force đổi mùa, bỏ qua 1 frame để tránh tính lại ngay
        if (_forceChanged)
        {
            _forceChanged = false;
            return;
        }

        // Nếu đang ở chế độ force (test), bỏ qua tính lại mùa từ dayIndex
        if (_isForceMode)
        {
            return;
        }

        int currentDayIndex = GetCurrentGameDayIndex();
        
        // Kiểm tra nếu sang ngày mới hoặc mùa mới
        if (currentDayIndex != _cachedDayIndex)
        {
            _cachedDayIndex = currentDayIndex;
            Season newSeason = CalculateSeason(currentDayIndex);
            
            if (newSeason != _currentSeason)
            {
                Season oldSeason = _currentSeason;
                _currentSeason = newSeason;
                OnSeasonChanged?.Invoke(_currentSeason);
                Debug.Log($"[SeasonManager] Mùa đã đổi từ {GetSeasonName(oldSeason)} sang {GetSeasonName(_currentSeason)}");
            }
        }
    }

    /// <summary>
    /// Tính mùa dựa trên số ngày trong game
    /// Mỗi mùa kéo dài daysPerSeason ngày, lặp lại theo chu kỳ: Spring -> Summer -> Fall -> Winter -> Spring...
    /// </summary>
    private Season CalculateSeason(int dayIndex)
    {
        int seasonIndex = (dayIndex / daysPerSeason) % 4;
        return (Season)seasonIndex;
    }

    /// <summary>
    /// Lấy số ngày trong game hiện tại (từ ngày 0)
    /// </summary>
    private int GetCurrentGameDayIndex()
    {
        if (dayNight == null) return 0;
        double abs = dayNight.GetGameSecondsAbsolute();
        return Mathf.FloorToInt((float)(abs / 86400.0));
    }

    /// <summary>
    /// Lấy mùa hiện tại
    /// </summary>
    public Season GetCurrentSeason()
    {
        // Nếu đang ở chế độ force, trả về mùa đã force
        if (_isForceMode)
        {
            return _currentSeason;
        }

        // Nếu không có dayNight, trả về mùa hiện tại đã lưu
        if (dayNight == null) return _currentSeason;
        
        // Tính mùa từ dayIndex thật
        int dayIndex = GetCurrentGameDayIndex();
        return CalculateSeason(dayIndex);
    }

    /// <summary>
    /// Lấy tên mùa bằng tiếng Việt
    /// </summary>
    public string GetSeasonName(Season season)
    {
        switch (season)
        {
            case Season.Spring: return "Xuân";
            case Season.Summer: return "Hạ";
            case Season.Fall: return "Thu";
            case Season.Winter: return "Đông";
            default: return "Không xác định";
        }
    }

    /// <summary>
    /// Lấy số ngày đã trải qua trong mùa hiện tại (0 đến daysPerSeason-1)
    /// </summary>
    public int GetDaysInCurrentSeason()
    {
        if (dayNight == null) return 0;
        int dayIndex = GetCurrentGameDayIndex();
        return dayIndex % daysPerSeason;
    }

    /// <summary>
    /// Lấy số ngày còn lại trong mùa hiện tại
    /// </summary>
    public int GetDaysRemainingInSeason()
    {
        return daysPerSeason - GetDaysInCurrentSeason();
    }

    /// <summary>
    /// Lấy số ngày trong năm hiện tại (0 đến daysPerSeason*4-1)
    /// </summary>
    public int GetDayOfYear()
    {
        if (dayNight == null) return 0;
        int dayIndex = GetCurrentGameDayIndex();
        return dayIndex % (daysPerSeason * 4);
    }

    /// <summary>
    /// Lấy năm hiện tại (bắt đầu từ 1)
    /// </summary>
    public int GetCurrentYear()
    {
        if (dayNight == null) return 1;
        int dayIndex = GetCurrentGameDayIndex();
        return (dayIndex / (daysPerSeason * 4)) + 1;
    }

    public int DaysPerSeason => daysPerSeason;

    /// <summary>
    /// Debug: Đổi sang mùa tiếp theo ngay lập tức (chỉ để test)
    /// </summary>
    public void ForceChangeToNextSeason()
    {
        Season nextSeason = (Season)(((int)_currentSeason + 1) % 4);
        ForceChangeToSeason(nextSeason);
    }

    /// <summary>
    /// Debug: Đổi sang mùa cụ thể ngay lập tức (chỉ để test)
    /// </summary>
    public void ForceChangeToSeason(Season targetSeason)
    {
        if (targetSeason == _currentSeason)
        {
            Debug.Log($"[SeasonManager] Đã đang ở mùa {GetSeasonName(targetSeason)}");
            return;
        }

        Season oldSeason = _currentSeason;
        _currentSeason = targetSeason;

        // Force cập nhật dayIndex để sync với mùa mới
        // Tính toán dayIndex để match với mùa mới (giữ nguyên năm hiện tại, chỉ đổi mùa)
        int currentDayIndex = GetCurrentGameDayIndex();
        int seasonIndex = (int)targetSeason;
        int yearIndex = currentDayIndex / (daysPerSeason * 4);
        int dayInYear = seasonIndex * daysPerSeason;
        _cachedDayIndex = yearIndex * (daysPerSeason * 4) + dayInYear;

        // Bật chế độ force để tắt tính lại mùa từ dayIndex
        _isForceMode = true;

        // Set flag để bỏ qua tính lại mùa trong frame tiếp theo
        _forceChanged = true;

        OnSeasonChanged?.Invoke(_currentSeason);
        Debug.Log($"[SeasonManager] [TEST] Đã force đổi mùa từ {GetSeasonName(oldSeason)} sang {GetSeasonName(_currentSeason)}. Chế độ force đã bật (tắt tính lại mùa tự động).");
    }

    /// <summary>
    /// Debug: Tắt chế độ force để quay lại tính mùa tự động từ dayIndex
    /// </summary>
    public void DisableForceMode()
    {
        if (_isForceMode)
        {
            _isForceMode = false;
            // Sync lại với dayIndex thật
            int currentDayIndex = GetCurrentGameDayIndex();
            _cachedDayIndex = currentDayIndex;
            _currentSeason = CalculateSeason(currentDayIndex);
            Debug.Log($"[SeasonManager] [TEST] Đã tắt chế độ force. Mùa hiện tại: {GetSeasonName(_currentSeason)}");
        }
    }

    /// <summary>
    /// Debug: Đổi sang mùa cụ thể bằng tên (chỉ để test)
    /// </summary>
    public void ForceChangeToSeasonByName(string seasonName)
    {
        Season targetSeason;
        switch (seasonName.ToLower())
        {
            case "spring":
            case "xuân":
                targetSeason = Season.Spring;
                break;
            case "summer":
            case "hạ":
                targetSeason = Season.Summer;
                break;
            case "fall":
            case "autumn":
            case "thu":
                targetSeason = Season.Fall;
                break;
            case "winter":
            case "đông":
                targetSeason = Season.Winter;
                break;
            default:
                Debug.LogWarning($"[SeasonManager] Không tìm thấy mùa: {seasonName}. Sử dụng: Spring, Summer, Fall, Winter");
                return;
        }
        ForceChangeToSeason(targetSeason);
    }
}

