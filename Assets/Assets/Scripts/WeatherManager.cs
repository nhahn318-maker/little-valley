using System;
using UnityEngine;

public class WeatherManager : MonoBehaviour {
    public static WeatherManager Instance { get; private set; }

    // Tham chiếu đồng hồ game để tính ngày/giờ mưa
    [SerializeField] private DayAndNightManager dayNight;

    // Hệ hạt mưa để bật/tắt theo thời tiết
    [SerializeField] private ParticleSystem rainParticles;

    // Tham chiếu TileMapManager để khi mưa bắt đầu có thể “tưới toàn bản đồ”
    [SerializeField] private TileMapManager tileMapManager;

    [Header("Season Settings")]
    [Tooltip("Mùa nào có mưa. Mặc định: Xuân, Hạ, Thu có mưa; Đông không mưa")]
    [SerializeField] private bool rainInSpring = true;
    [SerializeField] private bool rainInSummer = true;
    [SerializeField] private bool rainInFall = true;
    [SerializeField] private bool rainInWinter = false;

    [SerializeField] private SeasonManager seasonManager;

    private Season _cachedSeason = Season.Spring;

    [Header("Rain Settings")]
    [SerializeField] private bool useTwoDayCycle = true;
    [Range(0, 100)][SerializeField] private int rainChancePercent = 35;
    [Range(0, 24)] public float startHour = 13f;
    [Range(0, 24)] public float endHour = 19f;
    public float maxEmission = 250f;
    public float emissionLerpSpeed = 3f;
    [SerializeField] private int worldSeed = 123456;

    private bool _isRainingNow;
    private float _targetEmission;
    private float _currentEmission;
    private int _cachedDayIndex = int.MinValue;
    private bool _shouldRainToday;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // Tự tìm tham chiếu nếu chưa kéo vào Inspector
        if (dayNight == null) dayNight = FindObjectOfType<DayAndNightManager>();
        if (rainParticles == null) rainParticles = GetComponentInChildren<ParticleSystem>();
        if (tileMapManager == null) tileMapManager = FindObjectOfType<TileMapManager>();
        if (seasonManager == null) seasonManager = FindObjectOfType<SeasonManager>();
    }

    private void Start()
    {
        // Khởi động ở trạng thái tạnh mưa
        ApplyEmission(0f, true);
        
        // Tự tìm SeasonManager nếu chưa gán
        if (seasonManager == null) seasonManager = FindObjectOfType<SeasonManager>();
        
        // Khởi tạo mùa hiện tại
        if (seasonManager != null)
            _cachedSeason = seasonManager.GetCurrentSeason();
        
        // Xác định “hôm nay có mưa không” theo chu kỳ/xác suất
        EvaluateTodayOnce();
        
        // Subscribe vào event đổi mùa
        if (seasonManager != null)
            seasonManager.OnSeasonChanged += OnSeasonChanged;
    }

    private void OnDestroy()
    {
        // Unsubscribe khi destroy
        if (seasonManager != null)
            seasonManager.OnSeasonChanged -= OnSeasonChanged;
    }

    /// <summary>
    /// Xử lý khi đổi mùa: đánh giá lại mưa
    /// </summary>
    private void OnSeasonChanged(Season newSeason)
    {
        _cachedSeason = newSeason;
        
        // Nếu mùa mới không cho phép mưa, dừng mưa ngay
        if (!IsRainAllowedInCurrentSeason())
        {
            if (_isRainingNow)
            {
                _isRainingNow = false;
                _shouldRainToday = false;
                _targetEmission = 0f;
                ApplyEmission(0f, false);
                Debug.Log($"[WeatherManager] Đã dừng mưa vì mùa {newSeason} không cho phép mưa");
            }
        }
        else
        {
            // Nếu mùa mới cho phép mưa, đánh giá lại hôm nay có mưa không
            EvaluateTodayOnce();
            Debug.Log($"[WeatherManager] Đã đánh giá lại mưa cho mùa {newSeason}. Hôm nay có mưa: {_shouldRainToday}");
        }
    }

    private void Update()
    {
        if (dayNight == null || rainParticles == null) return;

        // Kiểm tra mùa có đổi không
        if (seasonManager != null)
        {
            Season currentSeason = seasonManager.GetCurrentSeason();
            if (currentSeason != _cachedSeason)
            {
                _cachedSeason = currentSeason;
                OnSeasonChanged(currentSeason);
            }
        }

        // Kiểm tra mùa hiện tại có cho phép mưa không (nếu đổi mùa thì dừng mưa ngay)
        if (!IsRainAllowedInCurrentSeason())
        {
            if (_isRainingNow)
            {
                _isRainingNow = false;
                _shouldRainToday = false;
                _targetEmission = 0f;
                ApplyEmission(0f, false);
            }
            return;
        }

        // Khi sang ngày mới thì đánh giá lại hôm nay có mưa không
        int dayIndex = GetCurrentGameDayIndex();
        if (dayIndex != _cachedDayIndex) EvaluateTodayOnce();

        // Chỉ cho mưa trong khung giờ quy định
        float h = GetCurrentHour();
        bool withinWindow = IsWithinWindow(h, startHour, endHour);
        bool shouldRainNow = _shouldRainToday && withinWindow;
        
        // Debug log để kiểm tra
        if (Time.frameCount % 300 == 0) // Log mỗi 5 giây (60fps * 5)
        {
            Debug.Log($"[WeatherManager] Giờ: {h:F1}h, Mùa: {_cachedSeason}, Cho phép mưa: {IsRainAllowedInCurrentSeason()}, Hôm nay mưa: {_shouldRainToday}, Trong khung giờ: {withinWindow}, Nên mưa: {shouldRainNow}");
        }

        // Khi trạng thái chuyển từ tạnh → mưa: tăng emission và “tưới toàn bản đồ” một lần
        if (shouldRainNow != _isRainingNow)
        {
            _isRainingNow = shouldRainNow;
            if (_isRainingNow)
            {
                float vary = 0.75f + 0.25f * Mathf.PerlinNoise(dayIndex * 0.31f, h * 0.07f);
                _targetEmission = maxEmission * vary;

                // Gọi watering toàn map (Soil → WetSoil, Planted → watered = true)
                if (tileMapManager != null) tileMapManager.WetAllByRain();
            }
            else
            {
                _targetEmission = 0f;
            }
        }

        // Chuyển mượt cường độ mưa
        _currentEmission = Mathf.Lerp(_currentEmission, _targetEmission, Time.deltaTime * emissionLerpSpeed);
        ApplyEmission(_currentEmission, false);
    }

    private void EvaluateTodayOnce()
    {
        _cachedDayIndex = GetCurrentGameDayIndex();

        // Kiểm tra mùa hiện tại có cho phép mưa không
        bool canRainThisSeason = IsRainAllowedInCurrentSeason();
        if (!canRainThisSeason)
        {
            _shouldRainToday = false;
            return;
        }

        // Chế độ “2 ngày mưa 1 lần”: dùng index ngày chẵn/lẻ
        if (useTwoDayCycle)
        {
            _shouldRainToday = (_cachedDayIndex % 2 == 0);
        }
        else
        {
            // Chế độ xác suất: dùng seed cố định để kết quả ổn định giữa các lần chạy
            var rng = new System.Random(worldSeed ^ _cachedDayIndex);
            _shouldRainToday = rng.Next(0, 100) < rainChancePercent;
        }
    }

    /// <summary>
    /// Kiểm tra mùa hiện tại có cho phép mưa không
    /// </summary>
    private bool IsRainAllowedInCurrentSeason()
    {
        if (seasonManager == null) return true; // Nếu không có SeasonManager thì cho phép mưa mọi mùa

        Season currentSeason = seasonManager.GetCurrentSeason();
        
        switch (currentSeason)
        {
            case Season.Spring: return rainInSpring;
            case Season.Summer: return rainInSummer;
            case Season.Fall: return rainInFall;
            case Season.Winter: return rainInWinter;
            default: return true;
        }
    }

    private int GetCurrentGameDayIndex()
    {
        double abs = dayNight.GetGameSecondsAbsolute();
        return Mathf.FloorToInt((float)(abs / 86400.0));
    }

    private float GetCurrentHour()
    {
        float secOfDay = dayNight.GetGameSecondsOfDay();
        return secOfDay / 3600f;
    }

    private static bool IsWithinWindow(float hour, float start, float end)
    {
        if (Mathf.Approximately(start, end)) return false;
        if (start < end) return hour >= start && hour < end;
        return hour >= start || hour < end; // khung giờ qua nửa đêm
    }

    private void ApplyEmission(float value, bool instant)
    {
        var emission = rainParticles.emission;
        var rate = emission.rateOverTime;
        rate.constant = value;
        emission.rateOverTime = rate;

        if (instant)
        {
            if (value > 0f && !rainParticles.isPlaying) rainParticles.Play(true);
            if (value <= 0f && rainParticles.isPlaying)
                rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        else
        {
            if (value > 0f && !rainParticles.isPlaying) rainParticles.Play();
            if (value <= 0.01f && rainParticles.isPlaying)
                rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    public bool IsRaining() => _isRainingNow;
    public bool WillRainToday() => _shouldRainToday;
    public int TodayIndex() => _cachedDayIndex;
}
