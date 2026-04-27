using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class DayAndNightManager : MonoBehaviour {
    [Header("UI")]
    [SerializeField] private Text textTimeInGame;
    [SerializeField] private Text textSeason; // Hiển thị mùa hiện tại (optional)

    [Header("Time Scale")]
    [Tooltip("1 giây thật = dayMultiplayer giây trong game. Ví dụ 500 nghĩa là 1s thật = ~8.3 phút game.")]
    [SerializeField] private float dayMultiplayer = 500f;

    [Header("Lighting")]
    [SerializeField] private Light2D light2D;
    [SerializeField] private Gradient gradient;

    [Header("Season")]
    [SerializeField] private SeasonManager seasonManager;

    [Header("Debug - Time Offset")]
    [Tooltip("Offset thời gian để skip ngày (chỉ dùng khi test). Đơn vị: giây game")]
    private double _timeOffsetSeconds = 0;

    /// <summary>
    /// GameTime tuyệt đối (giây) tính từ thời gian bắt đầu của tài khoản hiện tại.
    /// Mỗi tài khoản có thời gian riêng, luôn bắt đầu từ mùa xuân (ngày 0).
    /// Công thức: (UnixNow - GameStartTime) * dayMultiplayer + offset
    /// </summary>
    public double GetGameSecondsAbsolute()
    {
        long unixNow = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        
        // Kiểm tra xem user đã được load chưa
        if (LoadDataManager.userInGame == null || LoadDataManager.userInGame.GameStartTime == 0)
        {
            // Nếu chưa có user data, tạm thời dùng Unix time (fallback)
            // Nhưng sẽ được cập nhật khi user data được load
            return (unixNow * (double)dayMultiplayer) + _timeOffsetSeconds;
        }
        
        // Tính thời gian game dựa trên GameStartTime của tài khoản
        long elapsedRealSeconds = unixNow - LoadDataManager.userInGame.GameStartTime;
        return (elapsedRealSeconds * (double)dayMultiplayer) + _timeOffsetSeconds;
    }

    /// <summary>
    /// Debug: Skip thêm số giây game (dùng để skip ngày khi test)
    /// </summary>
    public void SkipGameSeconds(double seconds)
    {
        _timeOffsetSeconds += seconds;
        Debug.Log($"[DayAndNightManager] Đã skip {seconds} giây game. Tổng offset: {_timeOffsetSeconds} giây");
    }

    /// <summary>
    /// Debug: Skip 1 ngày game (86400 giây)
    /// </summary>
    public void SkipOneDay()
    {
        SkipGameSeconds(86400.0);
    }

    /// <summary>
    /// Debug: Reset time offset về 0
    /// </summary>
    public void ResetTimeOffset()
    {
        _timeOffsetSeconds = 0;
        Debug.Log("[DayAndNightManager] Đã reset time offset về 0");
    }

    /// <summary>
    /// Trả về số giây trong ngày game hiện tại (0..86399)
    /// </summary>
    public float GetGameSecondsOfDay()
    {
        // Lấy clock game tuyệt đối rồi modulo 1 ngày
        double gameAbs = GetGameSecondsAbsolute();
        double secInDay = gameAbs % 86400.0;
        if (secInDay < 0) secInDay += 86400.0;
        return (float)secInDay;
    }

    private void Start()
    {
        // Tự tìm SeasonManager nếu chưa gán
        if (seasonManager == null) seasonManager = FindObjectOfType<SeasonManager>();
    }

    private void Update()
    {
        // Tính HH:mm trong 1 ngày game dựa trên đồng hồ game tuyệt đối
        float secondsOfDay = GetGameSecondsOfDay();

        int gameHours = Mathf.FloorToInt(secondsOfDay / 3600f);
        int gameMinutes = Mathf.FloorToInt((secondsOfDay % 3600f) / 60f);
        if (textTimeInGame != null)
            textTimeInGame.text = $"{gameHours:00}:{gameMinutes:00}";

        // Hiển thị mùa nếu có textSeason
        if (textSeason != null && seasonManager != null)
        {
            Season currentSeason = seasonManager.GetCurrentSeason();
            string seasonName = seasonManager.GetSeasonName(currentSeason);
            int daysInSeason = seasonManager.GetDaysInCurrentSeason();
            int year = seasonManager.GetCurrentYear();
            textSeason.text = $"Mùa {seasonName} - Ngày {daysInSeason + 1} - Năm {year}";
        }

        // Đổi màu ánh sáng theo tiến trình ngày (0..1)
        if (light2D != null && gradient != null)
            light2D.color = gradient.Evaluate(secondsOfDay / 86400f);

        // Gợi ý khung giờ:
        // 20h - 3h: tối   | 3h - 6h: rạng sáng
        // 6h  - 17h: ban ngày | 17h - 20h: hoàng hôn
    }

    public float DayMultiplayer => dayMultiplayer;
}
